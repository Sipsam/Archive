using System;
using System.Collections.Generic;
using TwinEdge.Levels;
using Unity.Netcode;
using Unity.Profiling;
using UnityEngine;

namespace TwinEdge.Gameplay
{
    /// <summary>One server clock and one replica per match, driven by the bootstrap.</summary>
    internal sealed partial class CorridorTrapController : IDisposable
    {
        const double MaxVisualClockCorrection = .35;

        static readonly ProfilerMarker SchedulerCpu = new("TwinEdge.Corridor.Schedule");
        static readonly ProfilerMarker SafetyCpu = new("TwinEdge.Corridor.Safety");
        static readonly ProfilerMarker MechanicsCpu = new("TwinEdge.Corridor.Mechanics");

        readonly TrapCorridorLayoutV3 layout;
        readonly SewerLayoutV3 sewer;
        readonly CorridorTrapPresentation presentation;
        readonly NetworkManager network;
        readonly GameStateManager game;
        readonly NetworkSpawnCoordinator spawns;
        readonly CorridorTrapLifecycle lifecycle = new();
        readonly List<CorridorTrapTarget> targets = new(2);
        readonly CorridorTrapSafety[] safety;
        readonly PeerSample[] samples = new PeerSample[2];
        readonly CorridorTrapActivation[] open;
        readonly CorridorTrapActivation[] replicaSchedule;
        readonly bool[] seen = new bool[2];
        readonly Func<int, bool> supportCheck;
        readonly Func<int, double, int> safetyCost;
        readonly Func<CorridorTrapActivation, bool> admit;
        readonly uint seed;
        readonly bool authority;
        readonly bool productionReturn;
        readonly bool[] crossedCastleDoor = new bool[2];
        CorridorTrapMechanics mechanics;
        CorridorTrapScheduler scheduler;
        double visualTime = double.NegativeInfinity;
        double lastServerTick = double.NegativeInfinity;
        double nextSafety;
        bool initialized;
        byte completed, bridge, routeProgress;
        uint epoch;
        bool disposed;
        double nextRequest;

        struct PeerSample
        {
            internal GameplayCharacter Character;
            internal ulong Client;
            internal int Life;
            internal uint Placement;
            internal Vector3 Feet, Center, PreviousFeet;
            internal double PreviousTime, Time;
            internal float SafetyScale;
            internal double FailedSince;
            internal bool HadCandidate, DensityFailure;
        }

        internal CorridorLifecycle State { get; private set; }
        internal uint Epoch => epoch;
        internal byte Completed => completed;
        internal byte Bridge => bridge;
        internal bool Ready => authority || initialized;
        internal TrapCorridorLayoutV3 Layout => layout;

        internal CorridorSupportState SupportAt(int tileId, double now)
        {
            int index = tileId - 1;
            var a = authority ? scheduler?.ActivationAt(index) ?? default : replicaSchedule[index];
            bool removed = authority ? open[index].Revision != 0 :
                replicaSupport[index].Removed || scheduledRemovals[index] != 0;
            if (removed)
            {
                uint supportEpoch = authority ? open[index].Epoch :
                    scheduledRemovals[index] != 0 ? epoch : replicaSupport[index].Epoch;
                return State == CorridorLifecycle.Running && supportEpoch == epoch && a.Revision != 0 && now < a.ActiveEnd
                    ? CorridorSupportState.Removed : CorridorSupportState.RestorePending;
            }
            return a.Kind == CorridorTrapKind.Collapse && a.Revision != 0 && a.PhaseAt(now) == CorridorTrapPhase.Warning
                ? CorridorSupportState.Warning : CorridorSupportState.Supported;
        }
        internal event Action<CorridorTrapEvent> Detected;
        internal Func<GameplayCharacter, float> SafetySpeedScale { get; set; }

        internal CorridorTrapController(NetworkManager network, GameStateManager game,
            TrapCorridorLayoutV3 layout, CorridorTrapAssets assets, uint? fixedSeed = null, SewerLayoutV3 sewer = null,
            bool productionReturn = false)
        {
            this.network = network;
            this.game = game;
            this.layout = layout;
            this.sewer = sewer;
            this.productionReturn = productionReturn;
            authority = network.IsServer;
            spawns = network.GetComponent<NetworkSpawnCoordinator>();
            seed = fixedSeed ?? unchecked((uint)Guid.NewGuid().GetHashCode());
            open = new CorridorTrapActivation[layout.tiles.Length];
            replicaSchedule = new CorridorTrapActivation[layout.tiles.Length];
            safety = new[] { new CorridorTrapSafety(layout), new CorridorTrapSafety(layout) };
            supportCheck = HasSupport;
            safetyCost = SafetyCost;
            admit = Admit;
            presentation = new CorridorTrapPresentation(layout.transform, assets);
            mechanics = new CorridorTrapMechanics(layout, authority, game.MatchIdentity, 0, presentation, !authority);
            if (authority)
            {
                SafetySpeedScale = character => character.CorridorSpeedScale;
#if UNITY_EDITOR || DEVELOPMENT_BUILD
                mechanics.TraceAuthority = true;
#endif
                mechanics.Detected += OnDetection;
                mechanics.ProjectileChanged += OnProjectile;
                mechanics.SupportChanged += OnSupport;
                network.NetworkTickSystem.Tick += TickServer;
            }
            RegisterMessages();
        }

        bool HasSupport(int index) => layout.tiles[index].floorSupport.enabled;

        internal bool BlocksLocalMotion(Vector3 feet)
        {
            if (Ready) return false;
            var volume = layout.interior;
            volume.Encapsulate(layout.pit);
            volume.Expand(4);
            return volume.Contains(feet);
        }

        internal void Render()
        {
            if (disposed || authority) return;
            double estimate = network.ServerTime.Time;
            AdvanceVisualClock(estimate);
            if (!initialized)
            {
                if (network.IsConnectedClient && Time.unscaledTimeAsDouble >= nextRequest)
                {
                    SendRequest();
                    nextRequest = Time.unscaledTimeAsDouble + 1;
                }
                return;
            }
            // Use NGO's buffered server estimate for physical support. The more
            // aggressive visual correction can run ahead of a delayed server frame.
            RemoveScheduledReplicaSupport(estimate);
            mechanics.Tick(visualTime, Array.Empty<CorridorTrapTarget>());
            if (State != CorridorLifecycle.Inactive) ObservePressure(visualTime);
        }

        void AdvanceVisualClock(double bufferedServerEstimate)
        {
            // NGO's local clock includes half-RTT and a buffer for future input delivery.
            // Remove the input buffer to estimate the current server clock for presentation.
            double currentEstimate = network.LocalTime.Time - network.NetworkTimeSystem.LocalBufferSec;
            double correction = Math.Clamp(currentEstimate - bufferedServerEstimate, 0, MaxVisualClockCorrection);
            visualTime = Math.Max(visualTime, bufferedServerEstimate + correction);
        }

        void TickServer()
        {
            if (disposed || !game || !game.IsSpawned || !layout) return;
            double now = game.MatchServerTime;
            if (now <= lastServerTick) return;
            lastServerTick = now;
            SamplePeers(now);
            lifecycle.Resolve();
            if (State != lifecycle.State || epoch != lifecycle.Epoch) ApplyLifecycle(now);
            ConfirmCorridorRecoveries();

            using (MechanicsCpu.Auto()) mechanics.Tick(now, targets);
            for (int slot = 0; slot < samples.Length; slot++)
                if (seen[slot]) UpdateDamageRegion(slot, samples[slot].Feet, now);
            if (supportChanges.Count != 0) GemOwnership.Current?.RecoverCorridorDropServer(this);
            if (State == CorridorLifecycle.Running)
            {
                bool assess = now >= nextSafety;
                if (assess) nextSafety = now + .20;
                for (int i = 0; i < targets.Count; i++)
                {
                    var target = targets[i];
                    ref var sample = ref samples[target.Slot];
                    if (sample.Character.RespawnCount.Value != target.Life || RecoveryPending(target.Slot, sample.Character))
                    {
                        sample.HadCandidate = false;
                        continue;
                    }
                    bool sprint = sample.Character.CorridorSprintAllowed;
                    float scale = SafetySpeedScale?.Invoke(sample.Character) ?? 1;
                    var movement = sample.Character.GetComponent<PlayerMovement>();
                    float groundSpeed = sample.Character.CorridorWalkAllowed ?
                        movement.GroundMoveSpeed(sprint) * movement.BaseGroundSpeedScale : 0;
                    float speed = groundSpeed * scale;
                    if (assess || sample.SafetyScale != speed)
                    {
                        using var measure = SafetyCpu.Auto();
                        sample.SafetyScale = speed;
                        safety[target.Slot].Sample(target, sample.Feet, groundSpeed, scale);
                    }
                    sample.HadCandidate = safety[target.Slot].Evaluate(scheduler, now) != 0;
                }
                using (SchedulerCpu.Auto())
                {
#if UNITY_EDITOR || DEVELOPMENT_BUILD
                    if (!DamageFixture && !SewerPathTestHoldsAdmissions)
#endif
                        if (!DeveloperHoldAdmissions) scheduler.Tick(now, supportCheck, safetyCost, admit);
                }
                if (assess) ObserveSafety(now);
            }

            bool progress = completed != lifecycle.Completed || bridge != lifecycle.Bridge ||
                routeProgress != lifecycle.RouteProgress;
            completed = lifecycle.Completed;
            bridge = lifecycle.Bridge;
            routeProgress = lifecycle.RouteProgress;
            PublishChanges(progress);
            if (State != CorridorLifecycle.Inactive) ObservePressure(now);
        }

        void SamplePeers(double now)
        {
            targets.Clear();
            Array.Clear(seen, 0, seen.Length);
            var castle = CastleGameplay.Current;
            bool sewerOpen = sewer && castle && castle.SewerRouteOpen &&
                game.Phase == FoundationPhase.Return && game.CanPlay;
            foreach (var peer in network.ConnectedClientsList)
            {
                if (!peer.PlayerObject || !spawns.TryGetSlot(peer.ClientId, out int slot) || (uint)slot >= 2 ||
                    !peer.PlayerObject.TryGetComponent(out GameplayCharacter character) ||
                    !character.TryGetComponent(out CharacterController capsule)) continue;
                ref var sample = ref samples[slot];
                Vector3 feet = character.transform.position;
                Vector3 center = capsule.transform.TransformPoint(capsule.center);
                int life = character.RespawnCount.Value;
                uint placement = 0;
                if (sewer)
                {
                    placement = character.IsOwner ? character.GetComponent<PlayerMovement>().OwnerPlacementRevision :
                        character.GetComponent<OwnerNetworkTransform>().ReceivedTeleportRevision;
                    var capsuleFeet = capsule.transform.TransformPoint(capsule.center - Vector3.up * (capsule.height * .5f));
                    character.SampleSewerWetServer(sewerOpen ? sewer : null, capsuleFeet);
                }
                bool continuous = sample.Character == character && sample.Client == peer.ClientId && sample.Life == life &&
                    sample.Placement == placement && (feet - sample.Feet).sqrMagnitude < 25;
                if (!continuous)
                {
                    lifecycle.Cancel(slot);
                    // Death and rejoin place the owner inside the hall's entry plane.
                    // Resume that leg only at the server-assigned entrance pose.
                    if (productionReturn && resumeAtEntrance[slot] &&
                        (feet - EntrancePose(slot).position).sqrMagnitude < .36f &&
                        lifecycle.State is CorridorLifecycle.Running or CorridorLifecycle.Paused)
                        lifecycle.Enter(slot, CorridorRoute.Hall);
                }
                else if (game.CanPlay)
                {
                    if (castle && castle.ApprovesCorridorDoorCrossing(sample.Feet, feet))
                    {
                        crossedCastleDoor[slot] = true;
                        lifecycle.FirstDoorCrossing();
                    }
                    if (lifecycle.State is CorridorLifecycle.Running or CorridorLifecycle.Paused &&
                        game.Phase == FoundationPhase.Return)
                    {
                        if (productionReturn && crossedCastleDoor[slot] && ApproachingFork(feet))
                            ApproveEntranceCheckpoint(slot, character);
                        if (sewerOpen) TrackSewer(slot, sample.Feet, feet);
                        TrackHall(slot, sample.Feet, feet);
                    }
                }
                var target = new CorridorTrapTarget(slot, life, capsule, continuous ? sample.Center : center,
                    character.NetworkObjectId, RecoveryPending(slot, character));
                sample.Character = character;
                sample.Client = peer.ClientId;
                sample.Life = life;
                sample.Placement = placement;
                sample.PreviousFeet = continuous ? sample.Feet : feet;
                sample.PreviousTime = continuous ? sample.Time : now;
                sample.Time = now;
                sample.Feet = feet;
                sample.Center = center;
                seen[slot] = true;
                targets.Add(target);
                ObserveServerSample(now, slot, feet);
            }
            for (int slot = 0; slot < seen.Length; slot++)
            {
                if (seen[slot]) continue;
                lifecycle.Cancel(slot);
                samples[slot] = default;
            }
        }

        bool ApproachingFork(Vector3 feet)
        {
            Vector3 offset = feet - layout.fork.position;
            return offset.x is >= -4 and <= 3 && Mathf.Abs(offset.z) <= 3 &&
                offset.y is >= -.3f and < 2;
        }

        void TrackHall(int slot, Vector3 before, Vector3 after)
        {
            if (Crosses(layout.entryBoundary, before, after, 3)) lifecycle.Enter(slot, CorridorRoute.Hall);
            else if (Crosses(layout.entryBoundary, after, before, 3)) lifecycle.Cancel(slot);
            if (Crosses(layout.exitBoundary, before, after, 3)) lifecycle.End(slot, CorridorRoute.Hall);
            else if (Crosses(layout.exitBoundary, after, before, 3)) lifecycle.ReenterFromExit(slot);

            // The hall and sewer approach the common gallery from different directions.
            if (Crosses(layout.merge, before, after, 3, 1)) lifecycle.Merge(slot);
        }

        void TrackSewer(int slot, Vector3 before, Vector3 after)
        {
            const float halfWidth = 3.5f;
            if (Crosses(sewer.entry, before, after, halfWidth)) lifecycle.Enter(slot, CorridorRoute.Sewer);
            else if (Crosses(sewer.entry, after, before, halfWidth)) lifecycle.Cancel(slot);
            if (Crosses(sewer.endpoint, before, after, halfWidth)) lifecycle.End(slot, CorridorRoute.Sewer);
            else if (Crosses(sewer.endpoint, after, before, halfWidth)) lifecycle.Cancel(slot);
            if (lifecycle.HasRoute(slot, CorridorRoute.Sewer) && !sewer.Contains(after) &&
                (!lifecycle.ReachedEndpoint(slot) || !InSewerMergeApproach(after)))
                lifecycle.Cancel(slot);
        }

        bool InSewerMergeApproach(Vector3 feet) => feet.x >= layout.merge.position.x - 2f &&
            feet.x < sewer.interior.max.x && feet.z >= layout.merge.position.z - 3f &&
            feet.z <= sewer.endpoint.position.z && feet.y >= sewer.interior.min.y &&
            feet.y < sewer.interior.max.y;

        internal static bool Crosses(Transform gate, Vector3 before, Vector3 after, float halfWidth, float depth = 0)
        {
            Vector3 a = gate.InverseTransformPoint(before);
            Vector3 b = gate.InverseTransformPoint(after);
            a.z -= depth;
            b.z -= depth;
            if (a.z >= 0 || b.z < 0) return false;
            var at = Vector3.Lerp(a, b, -a.z / (b.z - a.z));
            return Mathf.Abs(at.x) < halfWidth && at.y is > -.35f and < 3f;
        }

#if UNITY_EDITOR || DEVELOPMENT_BUILD
        // Kept for the TRAP-04 isolated lifecycle fixture.
        internal void SewerBoundary(GameplayCharacter character, CorridorRouteBoundary boundary)
        {
            if (!TryParticipant(character, out int slot) || game.Phase != FoundationPhase.Return ||
                lifecycle.State is CorridorLifecycle.Stopped or CorridorLifecycle.Inactive) return;
            switch (boundary)
            {
                case CorridorRouteBoundary.Enter: lifecycle.Enter(slot, CorridorRoute.Sewer); break;
                case CorridorRouteBoundary.Endpoint: lifecycle.End(slot, CorridorRoute.Sewer); break;
                case CorridorRouteBoundary.Merge: lifecycle.Merge(slot); break;
                case CorridorRouteBoundary.Cancel: lifecycle.Cancel(slot); break;
            }
        }
#endif

        internal void ApproveBridge(PlayerMovement player)
        {
            if (player && TryParticipant(player.GetComponent<GameplayCharacter>(), out int slot))
            {
                lifecycle.ApproveBridge(slot);
                resumeAtEntrance[slot] = false;
            }
        }

        bool TryParticipant(GameplayCharacter character, out int slot)
        {
            slot = -1;
            return authority && character && character.IsSpawned &&
                network.ConnectedClients.TryGetValue(character.OwnerClientId, out var peer) &&
                peer.PlayerObject == character.NetworkObject && spawns.TryGetSlot(character.OwnerClientId, out slot) &&
                (uint)slot < 2;
        }

        void ApplyLifecycle(double now)
        {
            if (scheduler != null) ObserveEpoch(scheduler);
            State = lifecycle.State;
            epoch = lifecycle.Epoch;
            if (State == CorridorLifecycle.Running)
            {
                mechanics.BeginEpoch(epoch);
                scheduler = new CorridorTrapScheduler(layout.tiles, game.MatchIdentity, epoch, seed, now)
                {
                    DeveloperDensityScale = DeveloperDensity
                };
                nextSafety = now;
            }
            else
            {
                mechanics.StopAttacks(now);
                scheduler = null;
            }
            lifecycleChanged = true;
        }

        int SafetyCost(int index, double when)
        {
            int cost = 0;
            for (int i = 0; i < seen.Length; i++)
                if (seen[i] && samples[i].HadCandidate &&
                    safety[i].Evaluate(scheduler, lastServerTick, index, when) == 0)
                    cost++;
            return cost;
        }

        bool Admit(CorridorTrapActivation activation)
        {
            if (!mechanics.TryActivate(activation)) return false;
            for (int i = 0; i < seen.Length; i++)
            {
                if (!seen[i] || !samples[i].HadCandidate || safety[i].Evaluate(scheduler, lastServerTick) != 0)
                    continue;
                samples[i].DensityFailure = true;
                samples[i].HadCandidate = false;
            }
            changes.Add(activation);
            ObserveAdmission(activation, lastServerTick);
            return true;
        }

        void OnDetection(CorridorTrapEvent contact)
        {
            using (DamageCpu.Auto()) ProcessDetection(contact);
            Detected?.Invoke(contact);
        }

        void OnSupport(CorridorTrapActivation activation, bool removed)
        {
            open[activation.TileId - 1] = removed ? activation : default;
            supportChanges.Add(new SupportEdge((ushort)activation.TileId, activation.Epoch, activation.Revision, removed));
            ObserveSupport(activation.TileId, removed);
        }

        void OnProjectile(CorridorProjectile edge)
        {
            if (edge.EndReason == CorridorProjectileEnd.Flying) flying.Add(edge.Id, edge);
            else flying.Remove(edge.Id);
            projectileChanges.Add(edge);
            ObserveProjectile(edge);
        }

        void ObserveSafety(double now)
        {
            for (int i = 0; i < seen.Length; i++)
            {
                ref var sample = ref samples[i];
                if (!seen[i] || !safety[i].Applicable ||
                    samples[i].Life != samples[i].Character.RespawnCount.Value || RecoveryPending(i, sample.Character))
                {
                    sample.FailedSince = 0;
                    sample.DensityFailure = false;
                    continue;
                }
                int candidate = safety[i].Evaluate(scheduler, now);
                var failure = safety[i].Failure;
                if (candidate == 0)
                {
                    if (sample.DensityFailure) failure |= CorridorSafetyFailure.Density;
                    if (sample.FailedSince == 0) sample.FailedSince = now;
                }
                else
                {
                    sample.FailedSince = 0;
                    sample.DensityFailure = false;
                }
                ObserveSafetyResult(i, candidate, failure, sample.FailedSince == 0 ? 0 : now - sample.FailedSince);
            }
        }

        public void Dispose()
        {
            if (disposed) return;
            disposed = true;
            if (authority && network.NetworkTickSystem != null) network.NetworkTickSystem.Tick -= TickServer;
            UnregisterMessages();
            mechanics.Detected -= OnDetection;
            mechanics.ProjectileChanged -= OnProjectile;
            mechanics.SupportChanged -= OnSupport;
            mechanics.Dispose();
            if (!authority && layout)
                for (int i = 0; i < open.Length; i++)
                    if (replicaSupport[i].Removed || scheduledRemovals[i] != 0) SetSupport(i, true);
            presentation.Dispose();
        }

        partial void ObserveAdmission(CorridorTrapActivation activation, double selected);
        partial void ObserveEpoch(CorridorTrapScheduler ended);
        partial void ObserveSafetyResult(int slot, int candidate, CorridorSafetyFailure failure, double duration);
        partial void ObserveServerSample(double now, int slot, Vector3 feet);
        partial void ObserveShock(bool approved);
        partial void ObserveSupport(int tile, bool removed);
        partial void ObservePressure(double now);
        partial void ObserveProjectile(CorridorProjectile projectile);
    }

    internal enum CorridorSupportState { Supported, Warning, Removed, RestorePending }

    internal enum CorridorRouteBoundary { Enter, Endpoint, Merge, Cancel }
}
