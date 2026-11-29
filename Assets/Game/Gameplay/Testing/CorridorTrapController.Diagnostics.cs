#if UNITY_EDITOR || DEVELOPMENT_BUILD
using System.Diagnostics;
using UnityEngine;
using Debug = UnityEngine.Debug;
using Unity.Netcode;

namespace TwinEdge.Gameplay
{
    internal sealed partial class CorridorTrapController
    {
        double nextPressure;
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
            Trace($"TRAP04 ADMIT match={a.Match} epoch={a.Epoch} tile={a.TileId} rev={a.Revision} kind={a.Kind} seed={a.Seed} selected={selected:F6} warning={a.WarningStart:F6} active={a.ActiveStart:F6} end={a.ActiveEnd:F6}");
        }

        partial void ObserveEpoch(CorridorTrapScheduler ended) =>
            Trace($"TRAP04 EPOCH match={game.MatchIdentity} epoch={epoch} seed={seed} hash={ended.ScheduleHash:x16} admissions={ended.Admissions} candidates={ended.Inspected}");

        partial void ObserveSafetyResult(int slot, int candidate, CorridorSafetyFailure failure, double duration)
        {
            SafetySamples++;
            Trace($"TRAP04 SAFETY slot={slot} time={lastServerTick:F6} tile={candidate} reasons={(int)failure} duration={duration:F3}");
        }

        partial void ObserveServerSample(double now, int slot, Vector3 feet)
        {
            if (State == CorridorLifecycle.Running && safety[slot].Applicable)
            {
                var transform = samples[slot].Character.GetComponent<OwnerNetworkTransform>();
                var age = now - transform.CorridorLastPositionTick / (double)network.NetworkConfig.TickRate;
                Trace($"TRAP04 POSITION server slot={slot} time={now:F6} feet={feet:F4} lastPositionAge={age:F6} wall={ProbeWallClock:F6}");
            }
        }

        partial void ObserveShock(bool approved)
        {
            if (!approved) return;
            ShockApprovals++;
            Trace($"TRAP04 SHOCK approved count={ShockApprovals} epoch={epoch} wall={ProbeWallClock:F6}");
        }

        partial void ObserveSupport(int tile, bool removed)
        {
            if (removed) Removals++;
            else Restorations++;
            Trace($"TRAP04 SUPPORT match={game.MatchIdentity} epoch={epoch} tile={tile} removed={removed} time={network.ServerTime.Time:F6} wall={ProbeWallClock:F6}");
        }

        partial void ObservePressure(double now)
        {
            if (now < nextPressure) return;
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
            Trace($"TRAP04 PRESSURE epoch={epoch} state={State} risk={risk} restorePending={restoring} arrows={mechanics.ProjectileCount} tilePool={presentation.TileViewsCreated} arrowPool={presentation.ArrowViewsCreated} impactPool={presentation.ImpactViewsCreated} cueRequests={presentation.AudioRequests} cueAccepted={presentation.AudioAccepted}");
            if (network.LocalClient?.PlayerObject is { } player)
                Trace($"TRAP04 OWNER slot={player.GetComponent<GameplayCharacter>().LobbySlot} estimate={network.ServerTime.Time:F6} wall={ProbeWallClock:F6} feet={player.transform.position:F4}");
            if (mechanics.TryGetProjectile(sampleProjectile, out var sample))
                Trace($"TRAP04 FLIGHT epoch={epoch} id={sample.Id} clock={now:F6} wall={ProbeWallClock:F6} point={sample.Position:F4}");
        }

        partial void ObserveProjectile(CorridorProjectile p)
        {
            if (p.EndReason == CorridorProjectileEnd.Flying)
            {
                Launches++;
                sampleProjectile = p.Id;
            }
            else Ends++;
            Trace($"TRAP04 ARROW match={p.Activation.Match} epoch={p.Activation.Epoch} id={p.Id} tile={p.Activation.TileId} rev={p.Activation.Revision} start={p.Start:F6} end={p.End:F6} reason={p.EndReason} origin={p.Origin:F4} direction={p.Direction:F4} point={p.Position:F4} wall={ProbeWallClock:F6}");
        }

        partial void ObservePacket(bool send, bool snapshot, int bytes, int activations, int supports, int projectiles, double age)
        {
            if (snapshot) SnapshotBytes = bytes;
            Trace($"TRAP04 PACKET send={send} snapshot={snapshot} match={game.MatchIdentity} epoch={epoch} rev={batchRevision} state={State} bytes={bytes} schedules={activations} supports={supports} arrows={projectiles} estimateAge={age:F6} wall={ProbeWallClock:F6}");
        }

        partial void ObserveReceive(CorridorTrapActivation a, double time, bool snapshot)
        {
            Announced++;
            Trace($"TRAP04 RECEIVE match={a.Match} epoch={a.Epoch} tile={a.TileId} rev={a.Revision} kind={a.Kind} seed={a.Seed} estimate={time:F6} warning={a.WarningStart:F6} active={a.ActiveStart:F6} end={a.ActiveEnd:F6} snapshot={snapshot}");
        }

        partial void ObserveVisualMiss(CorridorTrapActivation a, double time) =>
            Trace($"TRAP04 MISSED epoch={a.Epoch} tile={a.TileId} rev={a.Revision} estimate={time:F6} end={a.ActiveEnd:F6}");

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
