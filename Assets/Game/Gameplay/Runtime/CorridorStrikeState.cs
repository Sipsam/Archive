using System;
using Unity.Netcode;

namespace TwinEdge.Gameplay
{
    internal enum CorridorDamageRegion : byte { Outside, Hall, Entrance, Exit }

    internal struct CorridorStrikeState : INetworkSerializable, IEquatable<CorridorStrikeState>
    {
        internal ulong Match;
        internal uint Epoch, Revision;
        internal int Life;
        internal byte Strikes;
        internal CorridorDamageRegion Region;
        internal CorridorTrapKind LastTrap;
        internal double SlowUntil, ResetAt, ImmuneUntil;

        internal readonly float SpeedScale(double now) => now < SlowUntil && now < ResetAt
            ? Strikes == 1 ? .85f : Strikes == 2 ? .70f : 1f
            : 1f;

        internal void Clear()
        {
            Strikes = 0;
            LastTrap = default;
            SlowUntil = ResetAt = ImmuneUntil = 0;
        }

        internal bool TryStrike(CorridorTrapKind trap, double now)
        {
            (int slow, int reset) = trap switch
            {
                CorridorTrapKind.Spike => (2, 5),
                CorridorTrapKind.Flame => (4, 10),
                CorridorTrapKind.Arrow => (3, 8),
                CorridorTrapKind.Falling => (5, 15),
                CorridorTrapKind.Blade => (3, 10),
                _ => (0, 0)
            };
            if (slow == 0 || now < ImmuneUntil || Strikes >= 3) return false;
            if (now >= ResetAt) Clear();
            LastTrap = trap;
            if (++Strikes < 3)
            {
                SlowUntil = now + slow;
                ResetAt = now + reset;
                ImmuneUntil = now + .35;
            }
            return true;
        }

        public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
        {
            serializer.SerializeValue(ref Match);
            serializer.SerializeValue(ref Epoch);
            serializer.SerializeValue(ref Revision);
            serializer.SerializeValue(ref Life);
            serializer.SerializeValue(ref Strikes);
            serializer.SerializeValue(ref Region);
            serializer.SerializeValue(ref LastTrap);
            serializer.SerializeValue(ref SlowUntil);
            serializer.SerializeValue(ref ResetAt);
            serializer.SerializeValue(ref ImmuneUntil);
        }

        public readonly bool Equals(CorridorStrikeState other) =>
            Match == other.Match && Epoch == other.Epoch && Revision == other.Revision && Life == other.Life &&
            Strikes == other.Strikes && Region == other.Region && LastTrap == other.LastTrap &&
            SlowUntil == other.SlowUntil && ResetAt == other.ResetAt && ImmuneUntil == other.ImmuneUntil;
    }
}
