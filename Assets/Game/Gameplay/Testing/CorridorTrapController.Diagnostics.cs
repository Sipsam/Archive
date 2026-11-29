#if UNITY_EDITOR || DEVELOPMENT_BUILD
using System.Diagnostics;
using UnityEngine;
using Debug = UnityEngine.Debug;
using Unity.Netcode;

namespace TwinEdge.Gameplay
{
    internal sealed partial class CorridorTrapController
    {
        static readonly bool TraceEnabled = System.Array.Exists(System.Environment.GetCommandLineArgs(), argument =>
            argument is "-v3CorridorDamage" or "-v3CorridorScheduling" or "-v3CorridorSewer" or "-v3CorridorMechanics" or "-castleReplay" or "-fullMatchRelay");
        double nextPressure;
        long damageTicks, damageBytes;

        internal uint MatchSeed => seed;
        bool developerHoldAdmissions;
        internal bool DeveloperHoldAdmissions => developerHoldAdmissions;
        internal double DeveloperDensity => scheduler?.DeveloperDensityScale ?? 1;
        internal int DeveloperArrows => mechanics.ProjectileCount;
        internal uint DeveloperBatch => batchRevision;
        internal bool DeveloperHasSnapshot => SnapshotBytes > 0;
        internal double DeveloperPacketAgeMs { get; private set; } = double.NaN;
        internal CorridorTrapActivation DeveloperActivation(int index) =>
            authority ? scheduler?.ActivationAt(index) ?? default : replicaSchedule[index];
        internal string DeveloperSafety => authority ?
            $"?? A {Candidate(0)} ? ?? B {Candidate(1)}" : "N/A";
        string Candidate(int index) => !seen[index] || !safety[index].Applicable ? "N/A" :
            samples[index].HadCandidate ? "??" : "??";

        internal int DeveloperRisk(int[] zones)
        {
            if (zones != null) System.Array.Clear(zones, 0, zones.Length);
            int count = 0;
            for (int i = 0; i < layout.tiles.Length; i++)
            {
                if (!ObservedTileDanger(i)) continue;
                count++;
                if (zones != null) zones[(int)layout.tiles[i].zone]++;
            }
            return count;
        }

        internal bool SetDeveloperSchedule(bool hold, double density)
        {
            if (!V3DeveloperSession.CanModify(game) || scheduler == null) return false;
            developerHoldAdmissions = hold;
            scheduler.DeveloperDensityScale = System.Math.Clamp(density, .25, 2);
            return true;
        }

        internal void ClearDeveloperSchedule()
        {
            developerHoldAdmissions = false;
            if (scheduler != null) scheduler.DeveloperDensityScale = 1;
        }

        internal bool StartDeveloperHall() =>
            V3DeveloperSession.CanModify(game) && game.Phase == FoundationPhase.Return && lifecycle.FirstDoorCrossing();

        internal bool FireDeveloperTrap(CorridorTrapKind kind, int tileId)
        {
            if (!V3DeveloperSession.CanModify(game) || State != CorridorLifecycle.Running || scheduler == null ||
                (uint)(tileId - 1) >= (uint)layout.tiles.Length || !System.Enum.IsDefined(typeof(CorridorTrapKind), kind)) return false;
            int index = tileId - 1;
            var tile = layout.tiles[index];
            var prior = scheduler.ActivationAt(index);
            double warning = lastServerTick + CorridorTrapScheduler.ScheduleLead;
            if (!supportCheck(index) || prior.RestEnd > lastServerTick ||
                CorridorTrapDefinition.Weight(kind, tile) <= 0 || SafetyCost(index, warning) > 0) return false;
            var activation = new CorridorTrapActivation(kind, tile, game.MatchIdentity, epoch,
                prior.Revision + 1, warning, seed ^ (uint)tileId ^ prior.Revision);
            if (!Admit(activation)) return false;
            scheduler.RecordFixtureActivation(activation);
            return true;
        }

        partial void ObserveScheduledSupport(CorridorTrapActivation a, double time)
        {
            if (TraceEnabled) Trace($"TRAP07 SUPPORT_SCHEDULED match={a.Match} epoch={a.Epoch} tile={a.TileId} rev={a.Revision} clock={time:F6} wall={ProbeWallClock:F6}");
        }

        internal bool ObservedTileDanger(int index)
        {
            var tile = layout.tiles[index];
            return !tile.floorRenderer.enabled ||
                mechanics.TryGetPhase(tile.id, out var phase) &&
                phase is CorridorTrapPhase.Warning or CorridorTrapPhase.Active;
        }

        internal bool SewerPathTestHoldsAdmissions { get; private set; }

        internal void HoldAdmissionsForSewerPathTest()
        {
            if (V3GameplayBootstrap.SewerFixture && authority && State == CorridorLifecycle.Paused)
                SewerPathTestHoldsAdmissions = true;
        }

        partial void BeginDamageProbe()
        {
            if (!DamageFixture) return;
            damageBytes = System.GC.GetAllocatedBytesForCurrentThread();
            damageTicks = Stopwatch.GetTimestamp();
        }

        partial void ObserveDamage(CorridorTrapEvent contact, string result)
        {
            if (!DamageFixture) return;
            double cpuUs = (Stopwatch.GetTimestamp() - damageTicks) * (1e6 / Stopwatch.Frequency);
            long allocated = System.GC.GetAllocatedBytesForCurrentThread() - damageBytes;
            var character = samples[contact.Slot].Character;
            var strike = character ? character.CorridorStrike : default;
            var gem = GemOwnership.Current;
            if (TraceEnabled) Trace($"TRAP05 DAMAGE match={contact.Activation.Match} epoch={contact.Activation.Epoch} sequence={contact.Sequence} tile={contact.Activation.TileId} activation={contact.Activation.Revision} kind={contact.Activation.Kind} projectile={contact.ProjectileId} slot={contact.Slot} contactLife={contact.Life} life={strike.Life} result={result} count={strike.Strikes} state={strike.Revision} stamina={character?.StaminaFraction:F3} slow={strike.SlowUntil:F6} reset={strike.ResetAt:F6} immunity={strike.ImmuneUntil:F6} gem={gem?.State} gemRevision={gem?.Revision} contact={contact.Time:F6} approval={lastServerTick:F6} wall={ProbeWallClock:F6} cpuUs={cpuUs:F2} gcBytes={allocated}");
        }

        partial void ObserveGemSupport(Vector3 point, Vector3 feet, string reason)
        {
            if (TraceEnabled) Trace($"TRAP05 GEM reason={reason} position={point:F4} feet={feet:F4} distance={Vector3.Distance(point, feet + Vector3.up * .65f):F4}");
        }

        partial void ObserveRecovery(int slot, int life, double startedAt)
        {
            if (TraceEnabled) Trace($"TRAP05 RECOVERY slot={slot} life={life} elapsed={lastServerTick - startedAt:F6}");
        }

        internal static bool DamageFixture { get; } = System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-v3CorridorDamage") >= 0;
        internal void StartDamageFixture()
        {
            if (DamageFixture && authority && game.AcceptsGameplay && game.Phase == FoundationPhase.Return)
                lifecycle.FirstDoorCrossing();
        }

        internal CorridorTrapActivation ScheduleDamageFixture(CorridorTrapKind kind, int index, uint seed,
            double extraLead = 0)
        {
            if (!DamageFixture || !authority || State != CorridorLifecycle.Running)
                throw new System.InvalidOperationException("TRAP05 fixture has no authority");
            var prior = scheduler.ActivationAt(index);
            var activation = new CorridorTrapActivation(kind, layout.tiles[index], game.MatchIdentity, epoch,
                prior.Revision + 1, lastServerTick + CorridorTrapScheduler.ScheduleLead + extraLead, seed);
            if (!Admit(activation)) throw new System.InvalidOperationException($"TRAP05 fixture admission failed for tile {index + 1}");
            scheduler.RecordFixtureActivation(activation);
            return activation;
        }

        internal bool SampledFixturePosition(int slot, Vector3 feet) =>
            seen[slot] && (samples[slot].Feet - feet).sqrMagnitude < .16f;

        internal uint FixtureNextRevision(int index) => scheduler.ActivationAt(index).Revision + 1;
        int sampleProjectile;

        internal static double ProbeWallClock => Stopwatch.GetTimestamp() / (double)Stopwatch.Frequency;

        static void Trace(string message) =>
            Debug.LogFormat(LogType.Log, LogOption.NoStacktrace, null, "{0}", message);


        internal int Announced { get; private set; }
        internal int Launches { get; private set; }
        internal int Ends { get; private set; }
        internal int Removals { get; private set; }
        internal int Restorations { get; private set; }
        internal int ShockApprovals { get; private set; }
        internal int SafetySamples { get; private set; }
        internal int SnapshotBytes { get; private set; }

        partial void ObserveAdmission(CorridorTrapActivation a, double selected)
        {
            Announced++;
            if (TraceEnabled) Trace($"TRAP04 ADMIT match={a.Match} epoch={a.Epoch} tile={a.TileId} rev={a.Revision} kind={a.Kind} seed={a.Seed} selected={selected:F6} warning={a.WarningStart:F6} active={a.ActiveStart:F6} end={a.ActiveEnd:F6}");
        }

        partial void ObserveEpoch(CorridorTrapScheduler ended)
        {
            if (TraceEnabled) Trace($"TRAP04 EPOCH match={game.MatchIdentity} epoch={epoch} seed={seed} hash={ended.ScheduleHash:x16} admissions={ended.Admissions} candidates={ended.Inspected}");
        }

        partial void ObserveSafetyResult(int slot, int candidate, CorridorSafetyFailure failure, double duration)
        {
            SafetySamples++;
            if (TraceEnabled) Trace($"TRAP04 SAFETY slot={slot} time={lastServerTick:F6} tile={candidate} reasons={(int)failure} duration={duration:F3} speed={samples[slot].SafetyScale:F3} scale={samples[slot].Character.CorridorSpeedScale:F2}");
        }

        partial void ObserveServerSample(double now, int slot, Vector3 feet)
        {
            if (TraceEnabled && State == CorridorLifecycle.Running && safety[slot].Applicable)
            {
                var transform = samples[slot].Character.GetComponent<OwnerNetworkTransform>();
                var age = now - transform.CorridorLastPositionTick / (double)network.NetworkConfig.TickRate;
                if (TraceEnabled) Trace($"TRAP04 POSITION server slot={slot} time={now:F6} feet={feet:F4} lastPositionAge={age:F6} wall={ProbeWallClock:F6}");
            }
        }

        partial void ObserveShock(bool approved)
        {
            if (!approved) return;
            ShockApprovals++;
            if (TraceEnabled) Trace($"TRAP04 SHOCK approved count={ShockApprovals} epoch={epoch} wall={ProbeWallClock:F6}");
        }

        partial void ObserveSupport(int tile, bool removed)
        {
            if (removed) Removals++;
            else Restorations++;
            if (TraceEnabled) Trace($"TRAP04 SUPPORT match={game.MatchIdentity} epoch={epoch} tile={tile} removed={removed} time={network.ServerTime.Time:F6} wall={ProbeWallClock:F6}");
        }

        partial void ObservePressure(double now)
        {
            if (!TraceEnabled || now < nextPressure) return;
            nextPressure = now + .5;
            int risk = 0, restoring = 0;
            for (int i = 0; i < open.Length; i++)
            {
                var a = authority ? scheduler?.ActivationAt(i) ?? default : replicaSchedule[i];
                if (a.Revision != 0 && a.PhaseAt(now) is CorridorTrapPhase.Warning or CorridorTrapPhase.Active)
                    risk++;
                if (SupportAt(i + 1, now) == CorridorSupportState.RestorePending)
                    restoring++;
            }
            if (TraceEnabled) Trace($"TRAP04 PRESSURE epoch={epoch} state={State} risk={risk} restorePending={restoring} arrows={mechanics.ProjectileCount} tilePool={presentation.TileViewsCreated} arrowPool={presentation.ArrowViewsCreated} impactPool={presentation.ImpactViewsCreated} cueRequests={presentation.AudioRequests} cueAccepted={presentation.AudioAccepted}");
            if (network.LocalClient?.PlayerObject is { } player)
                if (TraceEnabled) Trace($"TRAP04 OWNER slot={player.GetComponent<GameplayCharacter>().LobbySlot} estimate={network.ServerTime.Time:F6} wall={ProbeWallClock:F6} feet={player.transform.position:F4}");
            if (mechanics.TryGetProjectile(sampleProjectile, out var sample))
                if (TraceEnabled) Trace($"TRAP04 FLIGHT epoch={epoch} id={sample.Id} clock={now:F6} wall={ProbeWallClock:F6} point={sample.Position:F4}");
        }

        partial void ObserveProjectile(CorridorProjectile p)
        {
            if (p.EndReason == CorridorProjectileEnd.Flying)
            {
                Launches++;
                sampleProjectile = p.Id;
            }
            else Ends++;
            if (TraceEnabled) Trace($"TRAP04 ARROW match={p.Activation.Match} epoch={p.Activation.Epoch} id={p.Id} tile={p.Activation.TileId} rev={p.Activation.Revision} start={p.Start:F6} end={p.End:F6} reason={p.EndReason} origin={p.Origin:F4} direction={p.Direction:F4} point={p.Position:F4} wall={ProbeWallClock:F6}");
        }

        partial void ObservePacket(bool send, bool snapshot, int bytes, int activations, int supports, int projectiles, double age)
        {
            if (snapshot) SnapshotBytes = bytes;
            if (!send) DeveloperPacketAgeMs = age * 1000;
            if (TraceEnabled) Trace($"TRAP04 PACKET send={send} snapshot={snapshot} match={game.MatchIdentity} epoch={epoch} rev={batchRevision} state={State} bytes={bytes} schedules={activations} supports={supports} arrows={projectiles} estimateAge={age:F6} wall={ProbeWallClock:F6}");
        }

        partial void ObserveReceive(CorridorTrapActivation a, double time, bool snapshot)
        {
            Announced++;
            if (TraceEnabled) Trace($"TRAP04 RECEIVE match={a.Match} epoch={a.Epoch} tile={a.TileId} rev={a.Revision} kind={a.Kind} seed={a.Seed} estimate={time:F6} warning={a.WarningStart:F6} active={a.ActiveStart:F6} end={a.ActiveEnd:F6} snapshot={snapshot}");
        }

        partial void ObserveVisualMiss(CorridorTrapActivation a, double time)
        {
            if (TraceEnabled) Trace($"TRAP04 MISSED epoch={a.Epoch} tile={a.TileId} rev={a.Revision} estimate={time:F6} end={a.ActiveEnd:F6}");
        }

        internal bool TryUpcomingShockForTest(out CorridorTrapActivation activation)
        {
            activation = default;
            if (authority || State != CorridorLifecycle.Running) return false;
            for (int i = 0; i < replicaSchedule.Length; i++)
            {
                var current = replicaSchedule[i];
                var tile = layout.tiles[i];
                if (current.Revision == 0 || current.Kind != CorridorTrapKind.Shock || tile.obstacle ||
                    !tile.floorSupport.enabled || current.ActiveStart - visualTime < .65) continue;
                activation = current;
                return true;
            }
            return false;
        }

        internal void SendRetiredMatchForTest(ulong oldMatch)
        {
            using var writer = CreateWriter();
            writer.WriteValueSafe(oldMatch);
            writer.WriteValueSafe(LayoutVersion);
            writer.WriteValueSafe(100u);
            writer.WriteValueSafe(100u);
            writer.WriteValueSafe((byte)CorridorLifecycle.Stopped);
            writer.WriteValueSafe((byte)3);
            writer.WriteValueSafe((byte)3);
            writer.WriteValueSafe((byte)0);
            writer.WriteValueSafe(false);
            writer.WriteValueSafe(game.MatchServerTime);
            WriteCounts(writer, 0, 0, 0);
            network.CustomMessagingManager.SendNamedMessage(StateMessage, recipients, writer, Delivery);
        }

        internal void ReportEpoch()
        {
            if (scheduler != null) ObserveEpoch(scheduler);
        }
    }
}
#endif
