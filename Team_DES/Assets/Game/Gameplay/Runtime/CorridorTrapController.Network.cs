using System;
using System.Collections.Generic;
using Unity.Collections;
using Unity.Netcode;
using UnityEngine;

namespace TwinEdge.Gameplay
{
    internal sealed partial class CorridorTrapController
    {
        const string StateMessage = "V3.Corridor.State";
        const string RequestMessage = "V3.Corridor.Snapshot";
        const ushort LayoutVersion = 1;
        const NetworkDelivery Delivery = NetworkDelivery.ReliableFragmentedSequenced;

        readonly List<CorridorTrapActivation> changes = new(80);
        readonly List<SupportEdge> supportChanges = new(32);
        readonly List<CorridorProjectile> projectileChanges = new(48);
        readonly Dictionary<int, CorridorProjectile> flying = new();
        readonly List<ulong> recipients = new(1);
        SupportEdge[] replicaSupport;
        uint[] scheduledRemovals;
        uint batchRevision;
        bool lifecycleChanged;

        readonly struct SupportEdge
        {
            internal readonly ushort Tile;
            internal readonly uint Epoch, Revision;
            internal readonly bool Removed;

            internal SupportEdge(ushort tile, uint epoch, uint revision, bool removed)
            {
                Tile = tile;
                Epoch = epoch;
                Revision = revision;
                Removed = removed;
            }
        }

        void RegisterMessages()
        {
            if (authority)
            {
                network.CustomMessagingManager.RegisterNamedMessageHandler(RequestMessage, ReceiveRequest);
                network.OnClientDisconnectCallback += RemoveRecipient;
            }
            else
            {
                replicaSupport = new SupportEdge[layout.tiles.Length];
                scheduledRemovals = new uint[layout.tiles.Length];
                network.CustomMessagingManager.RegisterNamedMessageHandler(StateMessage, ReceiveState);
            }
        }

        void UnregisterMessages()
        {
            if (authority) network.OnClientDisconnectCallback -= RemoveRecipient;
            network.CustomMessagingManager?.UnregisterNamedMessageHandler(authority ? RequestMessage : StateMessage);
        }

        void RemoveRecipient(ulong client) => recipients.Remove(client);

        void SendRequest()
        {
            using var writer = new FastBufferWriter(sizeof(ulong), Allocator.Temp);
            writer.WriteValueSafe(game.MatchIdentity);
            network.CustomMessagingManager.SendNamedMessage(RequestMessage, NetworkManager.ServerClientId, writer, Delivery);
        }

        void ReceiveRequest(ulong sender, FastBufferReader reader)
        {
            if (disposed || !game.IsSpawned || !network.ConnectedClients.ContainsKey(sender) ||
                !spawns.TryGetSlot(sender, out _) || reader.Length - reader.Position != sizeof(ulong)) return;
            reader.ReadValueSafe(out ulong match);
            if (match != game.MatchIdentity) return;
            double now = game.MatchServerTime;
            using var writer = CreateWriter();
            WriteHeader(writer, now, true);
            int schedules = 0, supports = 0;
            for (int i = 0; i < open.Length; i++)
            {
                if (CurrentActivation(i, now).Revision != 0) schedules++;
                if (open[i].Revision != 0) supports++;
            }
            WriteCounts(writer, schedules, supports, flying.Count);
            foreach (var a in open)
                if (a.Revision != 0) WriteSupport(writer, new SupportEdge((ushort)a.TileId, a.Epoch, a.Revision, true));
            for (int i = 0; i < open.Length; i++)
            {
                var a = CurrentActivation(i, now);
                if (a.Revision != 0) WriteActivation(writer, a);
            }
            foreach (var arrow in flying.Values) WriteProjectile(writer, arrow);
            if (!recipients.Contains(sender)) recipients.Add(sender);
            network.CustomMessagingManager.SendNamedMessage(StateMessage, sender, writer, Delivery);
            ObservePacket(true, true, writer.Length, schedules, supports, flying.Count, 0);
        }

        CorridorTrapActivation CurrentActivation(int index, double now)
        {
            if (scheduler == null) return default;
            var a = scheduler.ActivationAt(index);
            bool awaitingSupport = open[index].Epoch == epoch && open[index].Revision == a.Revision;
            return a.Revision != 0 && (a.ActiveEnd > now || awaitingSupport) ? a : default;
        }

        void PublishChanges(bool progress)
        {
            if (lifecycleChanged || progress || changes.Count + supportChanges.Count + projectileChanges.Count > 0)
            {
                batchRevision++;
                if (recipients.Count > 0)
                {
                    using var writer = CreateWriter();
                    WriteHeader(writer, lastServerTick, false);
                    WriteCounts(writer, changes.Count, supportChanges.Count, projectileChanges.Count);
                    foreach (var edge in supportChanges) WriteSupport(writer, edge);
                    foreach (var a in changes) WriteActivation(writer, a);
                    foreach (var arrow in projectileChanges) WriteProjectile(writer, arrow);
                    network.CustomMessagingManager.SendNamedMessage(StateMessage, recipients, writer, Delivery);
                    ObservePacket(true, false, writer.Length, changes.Count, supportChanges.Count, projectileChanges.Count, 0);
                }
            }
            changes.Clear();
            supportChanges.Clear();
            projectileChanges.Clear();
            lifecycleChanged = false;
        }

        static FastBufferWriter CreateWriter() => new(512, Allocator.Temp, 32768);

        void WriteHeader(FastBufferWriter writer, double now, bool snapshot)
        {
            writer.WriteValueSafe(game.MatchIdentity);
            writer.WriteValueSafe(LayoutVersion);
            writer.WriteValueSafe(epoch);
            writer.WriteValueSafe(batchRevision);
            writer.WriteValueSafe((byte)State);
            writer.WriteValueSafe(completed);
            writer.WriteValueSafe(bridge);
            writer.WriteValueSafe(routeProgress);
            writer.WriteValueSafe(snapshot);
            writer.WriteValueSafe(now);
        }

        static void WriteCounts(FastBufferWriter writer, int activations, int supports, int projectiles)
        {
            writer.WriteValueSafe((ushort)activations);
            writer.WriteValueSafe((ushort)supports);
            writer.WriteValueSafe((ushort)projectiles);
        }

        static void WriteActivation(FastBufferWriter writer, CorridorTrapActivation a)
        {
            writer.WriteValueSafe((ushort)a.TileId);
            writer.WriteValueSafe((byte)a.Kind);
            writer.WriteValueSafe(a.Revision);
            writer.WriteValueSafe(a.WarningStart);
            writer.WriteValueSafe(a.Seed);
        }

        static void WriteSupport(FastBufferWriter writer, SupportEdge edge)
        {
            writer.WriteValueSafe(edge.Tile);
            writer.WriteValueSafe(edge.Epoch);
            writer.WriteValueSafe(edge.Revision);
            writer.WriteValueSafe(edge.Removed);
        }

        static void WriteProjectile(FastBufferWriter writer, CorridorProjectile arrow)
        {
            // A projectile can outlive its source tile's warning/active window.
            WriteActivation(writer, arrow.Activation);
            writer.WriteValueSafe(arrow.Activation.Epoch);
            writer.WriteValueSafe(arrow.Id);
            writer.WriteValueSafe((byte)arrow.Shot);
            writer.WriteValueSafe(arrow.Origin);
            writer.WriteValueSafe(arrow.Direction);
            writer.WriteValueSafe(arrow.Start);
            writer.WriteValueSafe(arrow.End);
            writer.WriteValueSafe((byte)arrow.EndReason);
            if (arrow.EndReason != CorridorProjectileEnd.Flying) writer.WriteValueSafe(arrow.Position);
        }

        void ReceiveState(ulong sender, FastBufferReader reader)
        {
            if (disposed || sender != NetworkManager.ServerClientId || !game.IsSpawned) return;
            int payloadBytes = reader.Length - reader.Position;
            reader.ReadValueSafe(out ulong match);
            reader.ReadValueSafe(out ushort layoutVersion);
            reader.ReadValueSafe(out uint packetEpoch);
            reader.ReadValueSafe(out uint revision);
            reader.ReadValueSafe(out byte lifecycleValue);
            reader.ReadValueSafe(out byte completedRoutes);
            reader.ReadValueSafe(out byte bridgeProgress);
            reader.ReadValueSafe(out byte partialRoutes);
            reader.ReadValueSafe(out bool snapshot);
            reader.ReadValueSafe(out double sent);
            if (match != game.MatchIdentity || layoutVersion != LayoutVersion || packetEpoch < epoch ||
                (!initialized && !snapshot) || initialized && revision <= batchRevision) return;

            if (!snapshot && revision != batchRevision + 1)
            {
                initialized = false;
                nextRequest = 0;
                return;
            }
            reader.ReadValueSafe(out ushort activationCount);
            reader.ReadValueSafe(out ushort supportCount);
            reader.ReadValueSafe(out ushort projectileCount);
            double receiveEstimate = network.ServerTime.Time;
            AdvanceVisualClock(receiveEstimate);
            // Retire old visual objects while preserving physically open floor holes.
            if (snapshot || packetEpoch != epoch || (CorridorLifecycle)lifecycleValue != State)
            {
                mechanics.Dispose();
                mechanics = new CorridorTrapMechanics(layout, false, match, packetEpoch, presentation, true);
                Array.Clear(replicaSchedule, 0, replicaSchedule.Length);
                for (int i = 0; i < scheduledRemovals.Length; i++)
                {
                    // A cancelled schedule that never removed support on the server
                    // does not own the floor in the new lifecycle.
                    if (scheduledRemovals[i] != 0 && !replicaSupport[i].Removed) SetSupport(i, true);
                    scheduledRemovals[i] = 0;
                }
            }
            if (snapshot)
            {
                for (int i = 0; i < replicaSupport.Length; i++)
                    if (replicaSupport[i].Removed) SetSupport(i, true);
                Array.Clear(replicaSupport, 0, replicaSupport.Length);
            }

            State = (CorridorLifecycle)lifecycleValue;
            epoch = packetEpoch;
            batchRevision = revision;
            completed = completedRoutes;
            routeProgress = partialRoutes;
            bridge = bridgeProgress;

            for (int i = 0; i < supportCount; i++)
            {
                reader.ReadValueSafe(out ushort tile);
                reader.ReadValueSafe(out uint supportEpoch);
                reader.ReadValueSafe(out uint activationRevision);
                reader.ReadValueSafe(out bool removed);
                var edge = new SupportEdge(tile, supportEpoch, activationRevision, removed);
                ApplySupport(edge);
            }
            for (int i = 0; i < activationCount; i++)
            {
                var a = ReadActivation(ref reader, match, packetEpoch);
                int index = a.TileId - 1;
                if (a.Revision <= replicaSchedule[index].Revision) continue;
                // Advance the previous occupant before trying to reuse its tile.
                if (mechanics.TryGetPhase(a.TileId, out _))
                    mechanics.Tick(visualTime, Array.Empty<CorridorTrapTarget>());
                if (a.ActiveEnd <= visualTime && !(snapshot && a.Kind == CorridorTrapKind.Collapse))
                {
                    ObserveVisualMiss(a, visualTime);
                    continue;
                }
                if (mechanics.TryActivate(a, snapshot ? visualTime : double.NegativeInfinity))
                {
                    replicaSchedule[index] = a;
                    ObserveReceive(a, receiveEstimate, snapshot);
                }
            }
            RemoveScheduledReplicaSupport(receiveEstimate);
            for (int i = 0; i < projectileCount; i++)
            {
                var arrow = ReadProjectile(ref reader, match, packetEpoch);
                mechanics.ApplyProjectile(arrow, visualTime, snapshot);
                ObserveProjectile(arrow);
            }
            initialized = true;
            ObservePacket(false, snapshot, payloadBytes, activationCount, supportCount, projectileCount, receiveEstimate - sent);
        }

        CorridorTrapActivation ReadActivation(ref FastBufferReader reader, ulong match, uint packetEpoch)
        {
            reader.ReadValueSafe(out ushort tile);
            reader.ReadValueSafe(out byte kind);
            reader.ReadValueSafe(out uint revision);
            reader.ReadValueSafe(out double warning);
            reader.ReadValueSafe(out uint activationSeed);
            return new CorridorTrapActivation((CorridorTrapKind)kind, layout.tiles[tile - 1],
                match, packetEpoch, revision, warning, activationSeed);
        }

        CorridorProjectile ReadProjectile(ref FastBufferReader reader, ulong match, uint packetEpoch)
        {
            var a = ReadActivation(ref reader, match, packetEpoch);
            reader.ReadValueSafe(out uint activationEpoch);
            if (activationEpoch != packetEpoch)
                a = new CorridorTrapActivation(a.Kind, layout.tiles[a.TileId - 1], match, activationEpoch,
                    a.Revision, a.WarningStart, a.Seed);
            reader.ReadValueSafe(out int id);
            reader.ReadValueSafe(out byte shot);
            reader.ReadValueSafe(out Vector3 origin);
            reader.ReadValueSafe(out Vector3 direction);
            reader.ReadValueSafe(out double start);
            reader.ReadValueSafe(out double end);
            reader.ReadValueSafe(out byte reason);
            var projectile = new CorridorProjectile
            {
                Activation = a, Id = id, Shot = shot, Origin = origin, Direction = direction,
                Start = start, End = end, EndReason = (CorridorProjectileEnd)reason
            };
            if (projectile.EndReason == CorridorProjectileEnd.Flying) return projectile;
            reader.ReadValueSafe(out Vector3 position);
            projectile.Position = position;
            if (projectile.EndReason is CorridorProjectileEnd.Player or CorridorProjectileEnd.World)
                projectile.ApprovedImpact = position;
            return projectile;
        }

        void ApplySupport(SupportEdge edge)
        {
            ref var last = ref replicaSupport[edge.Tile - 1];
            if (edge.Epoch < last.Epoch || edge.Epoch == last.Epoch && edge.Revision < last.Revision) return;
            if (edge.Removed)
            {
                if (edge.Epoch == last.Epoch && edge.Revision == last.Revision) return;
            }
            else if (!last.Removed || edge.Epoch != last.Epoch || edge.Revision != last.Revision) return;
            last = edge;
            scheduledRemovals[edge.Tile - 1] = 0;
            SetSupport(edge.Tile - 1, !edge.Removed);
            ObserveSupport(edge.Tile, edge.Removed);
        }

        void RemoveScheduledReplicaSupport(double serverEstimate)
        {
            if (State != CorridorLifecycle.Running) return;
            for (int index = 0; index < replicaSchedule.Length; index++)
            {
                var activation = replicaSchedule[index];
                var last = replicaSupport[index];
                if (activation.Kind != CorridorTrapKind.Collapse || activation.Revision == 0 ||
                    activation.Epoch != epoch || serverEstimate < activation.ActiveStart || visualTime >= activation.ActiveEnd ||
                    scheduledRemovals[index] == activation.Revision || last.Removed ||
                    last.Epoch == activation.Epoch && last.Revision >= activation.Revision)
                    continue;
                scheduledRemovals[index] = activation.Revision;
                SetSupport(index, false);
                ObserveScheduledSupport(activation, serverEstimate);
            }
        }

        void SetSupport(int index, bool supported)
        {
            var tile = layout.tiles[index];
            if (tile.floorSupport) tile.floorSupport.enabled = supported;
            if (tile.floorRenderer) tile.floorRenderer.enabled = supported;
        }

        partial void ObservePacket(bool send, bool snapshot, int bytes, int activations, int supports, int projectiles, double age);
        partial void ObserveReceive(CorridorTrapActivation activation, double time, bool snapshot);
        partial void ObserveVisualMiss(CorridorTrapActivation activation, double time);
        partial void ObserveScheduledSupport(CorridorTrapActivation activation, double time);
    }
}
