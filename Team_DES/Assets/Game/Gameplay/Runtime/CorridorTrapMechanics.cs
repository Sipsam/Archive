using System;
using System.Collections.Generic;
using TwinEdge.Audio;
using TwinEdge.Levels;
using UnityEngine;
using UnityEngine.SceneManagement;
using static TwinEdge.Gameplay.CorridorTrapDefinition;
using static TwinEdge.Gameplay.CorridorTrapPhysics;

namespace TwinEdge.Gameplay
{
    public enum CorridorTrapEventKind { Contact, FallRecovery, Shock }
    public enum CorridorProjectileEnd { Flying, World, Player, Boundary, Expired, Cleared }

    public readonly struct CorridorTrapEvent
    {
        public readonly CorridorTrapEventKind EventKind;
        public readonly CorridorTrapActivation Activation;
        public readonly int Slot, Life;
        public readonly double Time;
        public readonly Vector3 Position;
        public readonly int ProjectileId;
        public readonly Vector3 ShockDisplacement;
        internal readonly ulong Sequence;
        internal readonly ulong PlayerObject;

        internal CorridorTrapEvent(CorridorTrapEventKind eventKind, CorridorTrapActivation activation,
            CorridorTrapTarget target, double time, Vector3 position, int projectileId = 0)
        {
            EventKind = eventKind;
            Activation = activation;
            Slot = target.Slot;
            Life = target.Life;
            Time = time;
            Position = position;
            ProjectileId = projectileId;
            ShockDisplacement = eventKind == CorridorTrapEventKind.Shock ? activation.ShockDirection * 5 : Vector3.zero;
            Sequence = 0;
            PlayerObject = target.PlayerObject;
        }

        internal CorridorTrapEvent(CorridorTrapEvent contact, ulong sequence)
        {
            this = contact;
            Sequence = sequence;
        }
    }

    public struct CorridorProjectile
    {
        public CorridorTrapActivation Activation { get; internal set; }
        public int Id { get; internal set; }
        public int Shot { get; internal set; }
        public Vector3 Origin { get; internal set; }
        public Vector3 Direction { get; internal set; }
        public float Speed => ArrowSpeed;
        public double Start { get; internal set; }
        public double End { get; internal set; }
        public Vector3 Position { get; internal set; }
        public CorridorProjectileEnd EndReason { get; internal set; }
        public Vector3? ApprovedImpact { get; internal set; }
    }

    /// <summary>Explicitly driven corridor mechanics. The caller owns the match clock and target sampling.</summary>
    public sealed class CorridorTrapMechanics : IDisposable
    {
        sealed class Slot
        {
            internal CorridorTrapActivation Activation;
            internal TrapCorridorLayoutV3.Tile Tile;
            internal CorridorTrapPhase Phase;
            internal CorridorTrapView View;
            internal int NextShot;
            internal bool Open, RendererWasEnabled, SupportWasEnabled, Retired;
            internal readonly Dictionary<(int Slot, ulong PlayerObject, int Life), double> SpecialEvents = new();
        }

        struct Arrow
        {
            internal CorridorProjectile State;
            internal Transform View;
            internal double LastTime;
        }

        readonly TrapCorridorLayoutV3 layout;
        readonly PhysicsScene physics;
        readonly bool authority;
        readonly ulong match;
        uint epoch;
        readonly bool explicitReplica;
        readonly Dictionary<int, Arrow> replicaArrows = new();
        readonly List<int> expiredReplicaArrows = new();
        readonly CorridorTrapPresentation presentation;
        readonly Slot[] occupied;
        readonly uint[] revisions;
        readonly List<Slot> active = new();
        readonly Stack<Slot> unused = new();
        readonly List<Arrow> arrows = new();
        readonly List<CorridorTrapEvent> events = new();
        readonly List<CorridorProjectile> projectileEvents = new();
        static readonly Comparison<CorridorTrapEvent> ContactOrder = CompareContacts;
        RaycastHit[] hits = new RaycastHit[16];
        Collider[] overlaps = new Collider[8];
        int nextProjectile;
        ulong contactSequence;
        double previous = double.NegativeInfinity;
        bool ticking, disposed;

#if UNITY_EDITOR || DEVELOPMENT_BUILD
        internal bool TraceAuthority { get; set; }
#endif

        public event Action<CorridorTrapEvent> Detected;
        public event Action<CorridorProjectile> ProjectileChanged;
        public event Action<CorridorTrapActivation, bool> SupportChanged;
        public int OccupiedCount => active.Count;
        public int ProjectileCount => arrows.Count + replicaArrows.Count;

        public CorridorTrapMechanics(TrapCorridorLayoutV3 layout, bool authority, ulong match, uint epoch,
            CorridorTrapPresentation presentation = null, bool explicitReplica = false)
        {
            this.layout = layout ? layout : throw new ArgumentNullException(nameof(layout));
            this.authority = authority;
            this.explicitReplica = explicitReplica;
            this.match = match;
            this.epoch = epoch;
            this.presentation = presentation;
            physics = layout.gameObject.scene.GetPhysicsScene();
            occupied = new Slot[layout.tiles.Length];
            revisions = new uint[occupied.Length];
        }

        public bool TryActivate(CorridorTrapActivation activation, double silentThrough = double.NegativeInfinity)
        {
            EnsureIdle();
            int index = activation.TileId - 1;
            if (activation.Match != match || activation.Epoch != epoch || (uint)index >= (uint)occupied.Length ||
                activation.Revision <= revisions[index]) return false;
            var tile = layout.tiles[index];
            if (activation.Zone != tile.zone || tile.id != activation.TileId ||
                (authority && activation.WarningStart < previous) ||
                (activation.Kind == CorridorTrapKind.Arrow && !tile.ArrowEligible)) return false;
            var prior = occupied[index];
            if (prior != null)
            {
                // An approved future warning may replace a finished presentation
                // while the tile's rest interval is still elapsing.
                if ((!explicitReplica && (!authority || prior.Phase != CorridorTrapPhase.Rest || prior.Open)) ||
                    activation.WarningStart < prior.Activation.RestEnd ||
                    !tile.floorSupport.enabled) return false;
                ReleaseView(prior);
                active.Remove(prior);
                unused.Push(prior);
            }
            var slot = unused.Count == 0 ? new Slot() : unused.Pop();
            slot.Activation = activation;
            slot.Tile = tile;
            slot.Phase = activation.PhaseAt(silentThrough);
            slot.NextShot = 0;
            slot.Retired = false;
            slot.SpecialEvents.Clear();
            occupied[index] = slot;
            revisions[index] = activation.Revision;
            active.Add(slot);
            return true;
        }

        public bool TryGetPhase(int tileId, out CorridorTrapPhase phase)
        {
            var slot = tileId >= 1 && tileId <= occupied.Length ? occupied[tileId - 1] : null;
            phase = slot?.Phase ?? CorridorTrapPhase.Rest;
            return slot != null;
        }

        public bool TryGetProjectile(int id, out CorridorProjectile projectile)
        {
            if (replicaArrows.TryGetValue(id, out var replica))
            {
                projectile = replica.State;
                projectile.Position = ProjectilePosition(projectile, previous);
                return true;
            }
            foreach (var arrow in arrows)
            {
                if (arrow.State.Id != id) continue;
                projectile = arrow.State;
                return true;
            }
            projectile = default;
            return false;
        }

        // Replica restoration is an explicit authoritative edge. Collapsing support
        // locally at ActiveStart gives the owner the same floor for controller motion.
        public bool ConfirmReplicaRestoration(int tileId, uint revision)
        {
            EnsureIdle();
            if (authority || tileId < 1 || tileId > occupied.Length) return false;
            var slot = occupied[tileId - 1];
            if (slot == null || slot.Activation.Revision != revision ||
                slot.Activation.Kind != CorridorTrapKind.Collapse || previous < slot.Activation.ActiveEnd) return false;
            Restore(slot);
            slot.Phase = CorridorTrapPhase.Rest;
            return true;
        }

        public void Tick(double now, IReadOnlyList<CorridorTrapTarget> targets)
        {
            EnsureIdle();
            if (!double.IsFinite(now) || authority && now < previous) throw new ArgumentOutOfRangeException(nameof(now));
            // NGO can correct the estimated server clock backwards on a replica.
            // Freeze its phase until the estimate catches up.
            now = Math.Max(previous, now);
            if (targets == null) throw new ArgumentNullException(nameof(targets));
            ticking = true;
            double from = double.IsNegativeInfinity(previous) ? now : previous;
            try
            {
                for (int i = 0; i < active.Count; i++) UpdateSlot(active[i], from, now, targets);
                presentation?.ExpireImpacts(now);
                if (explicitReplica) RenderReplicaArrows(now);
                for (int i = arrows.Count - 1; i >= 0; i--) MoveArrow(i, from, now, targets);
                for (int i = active.Count - 1; i >= 0; i--)
                {
                    var slot = active[i];
                    if ((!slot.Retired && now < slot.Activation.RestEnd) || slot.Open ||
                        explicitReplica && slot.Phase == CorridorTrapPhase.Restoring) continue;
                    occupied[slot.Activation.TileId - 1] = null;
                    active.RemoveAt(i);
                    unused.Push(slot);
                }
                previous = now;
                foreach (var edge in projectileEvents) ProjectileChanged?.Invoke(edge);
                if (events.Count > 1) events.Sort(ContactOrder);
                foreach (var contact in events) Detected?.Invoke(new CorridorTrapEvent(contact, ++contactSequence));
            }
            finally
            {
                events.Clear();
                projectileEvents.Clear();
                ticking = false;
            }
        }

        static int CompareContacts(CorridorTrapEvent a, CorridorTrapEvent b)
        {
            int time = a.Time.CompareTo(b.Time);
            if (time != 0) return time;
            int tile = a.Activation.TileId.CompareTo(b.Activation.TileId);
            if (tile != 0) return tile;
            int slot = a.Slot.CompareTo(b.Slot);
            return slot != 0 ? slot : a.ProjectileId.CompareTo(b.ProjectileId);
        }

        internal bool IsCurrentDetection(CorridorTrapEvent contact)
        {
            var activation = contact.Activation;
            int index = activation.TileId - 1;
            if (!ticking || contact.Sequence != contactSequence || activation.Match != match ||
                (uint)index >= (uint)occupied.Length || activation.Revision == 0) return false;
            if (contact.EventKind == CorridorTrapEventKind.FallRecovery)
                return occupied[index] is { Open: true } tile && tile.Activation.Epoch == activation.Epoch &&
                    tile.Activation.Revision == activation.Revision;

            // A shot can still be in flight after its launcher has left rest.
            return activation.Epoch == epoch && (contact.ProjectileId != 0 || revisions[index] == activation.Revision);
        }

        void UpdateSlot(Slot slot, double from, double now, IReadOnlyList<CorridorTrapTarget> targets)
        {
            var activation = slot.Activation;
            var tile = slot.Tile;
            var phase = slot.Retired ? CorridorTrapPhase.Rest : activation.PhaseAt(now);
            if (phase == CorridorTrapPhase.Pending) return;
            Vector3 audioPosition = activation.Kind == CorridorTrapKind.Arrow ? tile.arrowAnchor : tile.worldCenter;
#if UNITY_EDITOR || DEVELOPMENT_BUILD
            if ((explicitReplica || TraceAuthority) && slot.Phase != phase &&
                phase is CorridorTrapPhase.Warning or CorridorTrapPhase.Active)
                Debug.LogFormat(LogType.Log, LogOption.NoStacktrace, null, "{0}", $"TRAP04 VISUAL authority={authority} match={activation.Match} epoch={activation.Epoch} tile={activation.TileId} rev={activation.Revision} phase={phase} clock={now:F6} local={Time.unscaledTimeAsDouble:F6} wall={CorridorTrapController.ProbeWallClock:F6} warning={activation.WarningStart:F6} active={activation.ActiveStart:F6}");
#endif
            if (slot.Phase == CorridorTrapPhase.Pending && phase == CorridorTrapPhase.Warning && now - activation.WarningStart < .45)
                presentation?.Play(Cue(activation.Kind, false), audioPosition);
            if (slot.Phase < CorridorTrapPhase.Active && phase == CorridorTrapPhase.Active &&
                activation.Kind != CorridorTrapKind.Arrow && now - activation.ActiveStart < .45)
                presentation?.Play(Cue(activation.Kind, true), audioPosition);

            if (activation.Kind == CorridorTrapKind.Collapse && !explicitReplica)
            {
                if (phase == CorridorTrapPhase.Active && !slot.Open)
                {
                    slot.RendererWasEnabled = tile.floorRenderer.enabled;
                    slot.SupportWasEnabled = tile.floorSupport.enabled;
                    tile.floorRenderer.enabled = false;
                    tile.floorSupport.enabled = false;
                    slot.Open = true;
                    if (authority) SupportChanged?.Invoke(activation, true);
                }
                if (slot.Open)
                {
                    if (authority) DetectFalls(slot, now, targets);
                    if (phase == CorridorTrapPhase.Rest)
                    {
                        bool occupiedPit = false;
                        foreach (var target in targets)
                        {
                            if (!InPit(target, tile) && !SweptCapsuleBox(target, tile.floorBounds)) continue;
                            occupiedPit = true;
                            break;
                        }
                        if (authority && !occupiedPit)
                        {
                            Restore(slot);
                            SupportChanged?.Invoke(activation, false);
                        }
                        else phase = CorridorTrapPhase.Restoring;
                    }
                }
            }
            else if (activation.Kind == CorridorTrapKind.Collapse && phase == CorridorTrapPhase.Rest &&
                     !tile.floorSupport.enabled)
            {
                phase = CorridorTrapPhase.Restoring;
            }
            else if (activation.Kind == CorridorTrapKind.Arrow && !explicitReplica && !slot.Retired)
            {
                // A replica animates the same seeded shots. It never approves impacts.
                while (slot.NextShot < ArrowCount && activation.ActiveStart + slot.NextShot * ArrowInterval <= now)
                    Launch(slot, slot.NextShot++, now);
            }
            else if (authority && !slot.Retired && (phase == CorridorTrapPhase.Active ||
                     activation.Kind == CorridorTrapKind.Blade && from < activation.ActiveEnd && now >= activation.ActiveStart))
            {
                DetectAttacks(slot, from, now, targets);
            }

            slot.Phase = phase;
            if (presentation == null) return;
            if (!slot.Retired && (phase == CorridorTrapPhase.Warning || phase == CorridorTrapPhase.Active || phase == CorridorTrapPhase.Restoring))
            {
                if (slot.View == null || !slot.View.Root)
                {
                    ReleaseView(slot);
                    slot.View = presentation.Rent(activation.Kind);
                }
                slot.View?.Show(activation, tile, phase, now, layout.interior.max.y);
            }
            else ReleaseView(slot);
        }

        void DetectAttacks(Slot slot, double from, double now, IReadOnlyList<CorridorTrapTarget> targets)
        {
            var activation = slot.Activation;
            bool blade = activation.Kind == CorridorTrapKind.Blade;
            double start = blade ? Math.Max(from, activation.ActiveStart) : now;
            double end = blade ? Math.Min(now, activation.ActiveEnd) : now;
            float startFraction = Fraction(from, now, start);
            float endFraction = Fraction(from, now, end);
            var volume = TileVolume(slot.Tile, activation.Kind switch
            {
                CorridorTrapKind.Spike => SpikeHeight,
                CorridorTrapKind.Flame => FlameHeight,
                CorridorTrapKind.Falling => FallingHeight,
                _ => 2f
            });
            foreach (var target in targets)
            {
                if (target.RecoveryPending) continue;
                var position = target.Center;
                double contactTime = now;
                if (blade)
                {
                    var a = target.CenterAt(startFraction);
                    var b = target.CenterAt(endFraction);
                    if (!BladeSweep(slot.Tile.worldCenter, target, a, b, BladeAngle(activation, start),
                            BladeAngle(activation, end), out float hit)) continue;
                    position = Vector3.LerpUnclamped(a, b, hit);
                    contactTime = start + (end - start) * hit;
                }
                else if (CapsuleBoxDistance(position, target.HalfAxis, volume) > target.Radius) continue;

                var eventKind = CorridorTrapEventKind.Contact;
                if (activation.Kind == CorridorTrapKind.Shock)
                {
                    var key = (target.Slot, target.PlayerObject, target.Life);
                    if (slot.SpecialEvents.TryGetValue(key, out double last) && now - last < ShockRepeat) continue;
                    slot.SpecialEvents[key] = now;
                    eventKind = CorridorTrapEventKind.Shock;
                }
                else if (!blade)
                {
                    position.y = Mathf.Clamp(volume.center.y, position.y - target.HalfAxis, position.y + target.HalfAxis);
                    position = volume.ClosestPoint(position);
                }
                events.Add(new CorridorTrapEvent(eventKind, activation, target, contactTime, position));
            }
        }

        Bounds PitVolume(TrapCorridorLayoutV3.Tile tile)
        {
            float top = tile.floorBounds.min.y - .02f;
            float bottom = layout.pit.min.y - .5f;
            return new Bounds(new Vector3(tile.worldCenter.x, (top + bottom) * .5f, tile.worldCenter.z),
                new Vector3(tile.floorBounds.size.x, top - bottom, tile.floorBounds.size.z));
        }

        bool InPit(CorridorTrapTarget target, TrapCorridorLayoutV3.Tile tile)
        {
            var pit = PitVolume(tile);
            return CapsuleBoxDistance(target.Center, target.HalfAxis, pit) <= target.Radius;
        }

        void DetectFalls(Slot slot, double now, IReadOnlyList<CorridorTrapTarget> targets)
        {
            var pit = PitVolume(slot.Tile);
            foreach (var target in targets)
            {
                if (target.RecoveryPending || !SweptCapsuleBox(target, pit) ||
                    !slot.SpecialEvents.TryAdd((target.Slot, target.PlayerObject, target.Life), now)) continue;
                events.Add(new CorridorTrapEvent(CorridorTrapEventKind.FallRecovery, slot.Activation, target, now, target.Center));
            }
        }

        public bool IsTileRecoverySupport(Collider candidate)
        {
            if (!candidate || !candidate.enabled) return false;
            foreach (var tile in layout.tiles)
                if (candidate == tile.floorSupport) return true;
            return false;
        }

        void Launch(Slot slot, int shot, double now)
        {
            double start = slot.Activation.ActiveStart + shot * ArrowInterval;
            var state = new CorridorProjectile
            {
                Id = ++nextProjectile, Activation = slot.Activation, Shot = shot,
                Origin = slot.Activation.ArrowOrigin(slot.Tile, shot), Direction = slot.Tile.arrowAxis,
                Start = start, End = start + ArrowLifetime
            };
            state.Position = state.Origin;
            if (now - start < .2) presentation?.Play(Cue(CorridorTrapKind.Arrow, true), state.Origin);
            arrows.Add(new Arrow { State = state, View = presentation?.RentArrow(), LastTime = start });
            projectileEvents.Add(state);
        }

        void MoveArrow(int index, double from, double now, IReadOnlyList<CorridorTrapTarget> targets)
        {
            var arrow = arrows[index];
            var state = arrow.State;
            double endTime = Math.Min(now, state.Start + ArrowLifetime);
            Vector3 delta = state.Direction * (ArrowSpeed * (float)(endTime - arrow.LastTime));
            float length = delta.magnitude;
            CorridorProjectileEnd reason = CorridorProjectileEnd.Flying;
            float first = BoundaryFraction(state.Position, delta);
            if (first < 1) reason = CorridorProjectileEnd.Boundary;
            if (authority)
            {
                float wall = WorldHit(state, length, arrow.LastTime == state.Start);
                if (wall <= first)
                {
                    first = wall;
                    reason = CorridorProjectileEnd.World;
                }
                int slot = int.MaxValue;
                float startFraction = Fraction(from, now, arrow.LastTime);
                float endFraction = Fraction(from, now, endTime);
                CorridorTrapTarget victim = default;
                foreach (var target in targets)
                {
                    if (target.RecoveryPending) continue;
                    Vector3 start = target.CenterAt(startFraction);
                    Vector3 end = target.CenterAt(endFraction);
                    float hit = CapsuleEntry(state.Position - start, delta - (end - start),
                        target.HalfAxis, target.Radius + ArrowRadius);
                    if (!float.IsFinite(hit) || !(hit < first || hit == first &&
                        (reason == CorridorProjectileEnd.Flying || reason == CorridorProjectileEnd.Player && target.Slot < slot))) continue;
                    first = hit;
                    reason = CorridorProjectileEnd.Player;
                    slot = target.Slot;
                    victim = target;
                }
                if (reason == CorridorProjectileEnd.Player)
                    events.Add(new CorridorTrapEvent(CorridorTrapEventKind.Contact, state.Activation, victim,
                        arrow.LastTime + (endTime - arrow.LastTime) * first, state.Position + delta * first, state.Id));
            }
            state.Position += delta * first;
            if (reason == CorridorProjectileEnd.Flying && endTime >= state.Start + ArrowLifetime)
                reason = CorridorProjectileEnd.Expired;
            if (reason != CorridorProjectileEnd.Flying)
            {
                state.EndReason = reason;
                state.End = arrow.LastTime + (endTime - arrow.LastTime) * first;
                if (reason is CorridorProjectileEnd.Player or CorridorProjectileEnd.World)
                {
                    state.ApprovedImpact = state.Position;
                    presentation?.Impact(state.Position, now);
                }
                projectileEvents.Add(state);
                presentation?.ReturnArrow(arrow.View);
                arrows.RemoveAt(index);
                return;
            }
            if (arrow.View) arrow.View.SetPositionAndRotation(state.Position, Quaternion.LookRotation(state.Direction));
            arrow.State = state;
            arrow.LastTime = endTime;
            arrows[index] = arrow;
        }

        float BoundaryFraction(Vector3 start, Vector3 delta)
        {
            var limits = layout.interior;
            limits.Encapsulate(layout.entrySafeZone);
            limits.Encapsulate(layout.exitSafeZone);
            limits.Expand(.1f);
            if (!limits.Contains(start)) return 0;
            if (limits.Contains(start + delta)) return 1;
            int axis = delta.x != 0 ? 0 : 2;
            float boundary = delta[axis] > 0 ? limits.max[axis] : limits.min[axis];
            return Mathf.Clamp01((boundary - start[axis]) / delta[axis]);
        }

        float WorldHit(CorridorProjectile state, float length, bool atOrigin)
        {
            if (atOrigin)
            {
                int count;
                while ((count = physics.OverlapSphere(state.Position, ArrowRadius, overlaps, ~0, QueryTriggerInteraction.Ignore)) == overlaps.Length)
                    Array.Resize(ref overlaps, overlaps.Length * 2);
                for (int i = 0; i < count; i++)
                    if (IsWorld(overlaps[i])) return 0;
            }
            if (length <= 0) return float.PositiveInfinity;
            int hitCount;
            while ((hitCount = physics.SphereCast(state.Position, ArrowRadius, state.Direction, hits, length,
                       ~0, QueryTriggerInteraction.Ignore)) == hits.Length)
                Array.Resize(ref hits, hits.Length * 2);
            float first = float.PositiveInfinity;
            for (int i = 0; i < hitCount; i++)
                if (IsWorld(hits[i].collider)) first = Mathf.Min(first, hits[i].distance / length);
            return first;
        }

        static bool IsWorld(Collider collider) => collider && collider is not CharacterController &&
            !collider.GetComponentInParent<GameplayCharacter>();
        static float Fraction(double from, double to, double sample) =>
            to > from ? Mathf.Clamp01((float)((sample - from) / (to - from))) : 1;

        internal void ApplyProjectile(CorridorProjectile state, double now, bool snapshot)
        {
            EnsureIdle();
            if (!explicitReplica || state.Activation.Epoch != epoch || state.Activation.Match != match) return;
            if (state.EndReason != CorridorProjectileEnd.Flying)
            {
                if (replicaArrows.Remove(state.Id, out var ended)) presentation?.ReturnArrow(ended.View);
                if (state.ApprovedImpact.HasValue && now - state.End < .2)
                    presentation?.Impact(state.ApprovedImpact.Value, now);
                return;
            }
            if (now >= state.End || replicaArrows.ContainsKey(state.Id)) return;
            var view = presentation?.RentArrow();
            if (view) view.SetPositionAndRotation(ProjectilePosition(state, now), Quaternion.LookRotation(state.Direction));
            replicaArrows.Add(state.Id, new Arrow { State = state, View = view });
            if (!snapshot && now - state.Start < .2)
                presentation?.Play(Cue(CorridorTrapKind.Arrow, true), state.Origin);
        }

        static Vector3 ProjectilePosition(CorridorProjectile state, double now) =>
            state.Origin + state.Direction * (ArrowSpeed * (float)Math.Max(0, now - state.Start));

        void RenderReplicaArrows(double now)
        {
            foreach (var item in replicaArrows)
            {
                var arrow = item.Value;
                if (now >= arrow.State.End)
                {
                    presentation?.ReturnArrow(arrow.View);
                    expiredReplicaArrows.Add(item.Key);
                }
                else if (arrow.View) arrow.View.position = ProjectilePosition(arrow.State, now);
            }
            foreach (int id in expiredReplicaArrows) replicaArrows.Remove(id);
            expiredReplicaArrows.Clear();
        }

        // Retain physically open supports until the server can restore them safely.
        internal void StopAttacks(double now)
        {
            EnsureIdle();
            for (int i = active.Count - 1; i >= 0; i--)
            {
                var slot = active[i];
                slot.Retired = true;
                ReleaseView(slot);
                if (slot.Open) continue;
                occupied[slot.Activation.TileId - 1] = null;
                active.RemoveAt(i);
                unused.Push(slot);
            }
            ClearArrows(now);
        }

        internal void BeginEpoch(uint value)
        {
            EnsureIdle();
            epoch = value;
            Array.Clear(revisions, 0, revisions.Length);
        }

        void ClearArrows(double now)
        {
            foreach (var arrow in arrows)
            {
                presentation?.ReturnArrow(arrow.View);
                var state = arrow.State;
                state.EndReason = CorridorProjectileEnd.Cleared;
                state.End = now;
                ProjectileChanged?.Invoke(state);
            }
            arrows.Clear();
            foreach (var arrow in replicaArrows.Values) presentation?.ReturnArrow(arrow.View);
            replicaArrows.Clear();
            presentation?.ClearImpacts();
        }

        void ReleaseView(Slot slot)
        {
            if (slot.View == null) return;
            var view = slot.View;
            slot.View = null;
            presentation.Return(slot.Activation.Kind, view);
        }

        static void Restore(Slot slot)
        {
            if (!slot.Open) return;
            if (slot.Tile.floorSupport) slot.Tile.floorSupport.enabled = slot.SupportWasEnabled;
            if (slot.Tile.floorRenderer) slot.Tile.floorRenderer.enabled = slot.RendererWasEnabled;
            slot.Open = false;
        }

        void EnsureIdle()
        {
            if (disposed) throw new ObjectDisposedException(nameof(CorridorTrapMechanics));
            if (ticking) throw new InvalidOperationException("Change corridor activations between ticks.");
        }

        // Dispose after the caller evacuates occupants or begins unloading the scene.
        public void Dispose()
        {
            if (disposed) return;
            EnsureIdle();
            disposed = true;
            foreach (var slot in active)
            {
                Restore(slot);
                ReleaseView(slot);
            }
            ClearArrows(double.IsFinite(previous) ? previous : 0);
            active.Clear();
            Array.Clear(occupied, 0, occupied.Length);
        }
    }
}
