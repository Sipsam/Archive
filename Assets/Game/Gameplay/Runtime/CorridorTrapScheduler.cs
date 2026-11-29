using System;
using TwinEdge.Levels;

namespace TwinEdge.Gameplay
{
    /// <summary>Server admission policy. All times use the same server clock as the mechanics.</summary>
    public sealed class CorridorTrapScheduler
    {
        public const double RampSeconds = 2.5;
        public const double ScheduleLead = 1.50;
        const double MinimumWarningLeadAfterDue = .50;
        public const int ZoneSize = 50;
        static readonly double[] Targets = { 10, 12.5, 17.5, 20 };

        readonly TrapCorridorLayoutV3.Tile[] tiles;
        readonly TileSchedule[] schedules;
        readonly double[] feedback = new double[4];
        readonly int[] forecast = new int[4];
        readonly uint seed;
        readonly ulong match;
        readonly uint epoch;
        readonly double start;
        double previous;
        uint epochSeed;

        struct TileSchedule
        {
            internal CorridorTrapActivation Activation;
            internal double Due;
            internal uint Random;
        }

        public ulong ScheduleHash { get; private set; } = 14695981039346656037UL;
        public int Inspected { get; private set; }
        public int Admissions { get; private set; }
        public double TotalHold { get; private set; }
        public double MaxHold { get; private set; }

        public CorridorTrapScheduler(TrapCorridorLayoutV3.Tile[] tiles, ulong match, uint epoch, uint seed, double start)
        {
            this.tiles = tiles;
            this.match = match;
            this.epoch = epoch;
            this.seed = seed;
            this.start = previous = start;
            schedules = new TileSchedule[tiles.Length];
            Reset(start);
        }

        void Reset(double now)
        {
            epochSeed = Mix(seed ^ unchecked(epoch * 0x9e3779b9u));
            for (int i = 0; i < schedules.Length; i++)
            {
                ref var slot = ref schedules[i];
                slot.Random = Mix(epochSeed ^ (uint)tiles[i].id);
                slot.Due = now + Unit(ref slot.Random) * RampSeconds;
            }
        }

        public static double Target(int zone) => Targets[zone];
        public CorridorTrapActivation ActivationAt(int index) => schedules[index].Activation;

#if UNITY_EDITOR || DEVELOPMENT_BUILD
        internal double DeveloperDensityScale { get; set; } = 1;

        internal void RecordFixtureActivation(CorridorTrapActivation activation)
        {
            ref var slot = ref schedules[activation.TileId - 1];
            slot.Activation = activation;
            // A manual activation can be followed by an immediately resumed scheduler.
            // Give it its full rest interval before considering the tile again.
            slot.Due = Math.Max(slot.Due, activation.RestEnd);
        }
#endif

        public void Tick(double now, Func<int, bool> hasSupport,
            Func<int, double, int> safetyCost, Func<CorridorTrapActivation, bool> admit)
        {
            if (now < previous) throw new ArgumentOutOfRangeException(nameof(now));
            double warningStart = now + ScheduleLead;
            Array.Clear(forecast, 0, forecast.Length);
            double steadyStart = Math.Max(previous, start + RampSeconds + ScheduleLead);
            double seconds = Math.Max(0, now - steadyStart);
            for (int i = 0; i < schedules.Length; i++)
            {
                var a = schedules[i].Activation;
                if (a.Revision == 0) continue;
                int zone = (int)tiles[i].zone;
                if (warningStart >= a.WarningStart && warningStart < a.ActiveEnd) forecast[zone]++;
                if (seconds > 0)
                    feedback[zone] -= Math.Max(0, Math.Min(now, a.ActiveEnd) - Math.Max(steadyStart, a.WarningStart));
            }
            for (int zone = 0; zone < Targets.Length; zone++)
            {
                double target = Targets[zone];
#if UNITY_EDITOR || DEVELOPMENT_BUILD
                target *= DeveloperDensityScale;
#endif
                feedback[zone] = Math.Clamp(feedback[zone] + target * seconds, -3, 3);
                double ramp = Math.Clamp((now - start + .25) / RampSeconds, 0, 1);
                int quota = (int)Math.Round(ramp * target + feedback[zone], MidpointRounding.AwayFromZero);
                while (forecast[zone] < quota)
                {
                    int selected = -1;
                    int bestCost = int.MaxValue;
                    int first = zone * ZoneSize;
                    for (int i = first; i < first + ZoneSize; i++)
                    {
                        Inspected++;
                        ref var candidate = ref schedules[i];
                        double candidateHold = warningStart - (candidate.Due + MinimumWarningLeadAfterDue);
                        if (candidateHold < 0 || candidate.Activation.ActiveEnd > now || !hasSupport(i)) continue;
                        int cost = candidateHold >= 3 ? 0 : safetyCost(i, warningStart);
                        if (cost > bestCost || cost == bestCost && selected >= 0 && schedules[i].Due >= schedules[selected].Due)
                            continue;
                        selected = i;
                        bestCost = cost;
                    }
                    if (selected < 0) break;

                    ref var slot = ref schedules[selected];
                    var tile = tiles[selected];
                    double roll = Unit(ref slot.Random) * 100;
                    CorridorTrapKind kind = CorridorTrapKind.Spike;
                    for (; kind < CorridorTrapKind.Blade; kind++)
                    {
                        roll -= CorridorTrapDefinition.Weight(kind, tile);
                        if (roll < 0) break;
                    }
                    var activation = new CorridorTrapActivation(kind, tile, match, epoch, slot.Activation.Revision + 1,
                        warningStart, Next(ref slot.Random));
                    double hold = warningStart - (slot.Due + MinimumWarningLeadAfterDue);
                    TotalHold += hold;
                    MaxHold = Math.Max(MaxHold, hold);
                    slot.Due = activation.RestEnd + .05 + Unit(ref slot.Random) * .60;
                    slot.Activation = activation;
                    forecast[zone]++;
                    if (!admit(activation)) throw new InvalidOperationException("A due corridor tile rejected its scheduled activation.");
                    Admissions++;
                    unchecked
                    {
                        Hash((ulong)tile.id);
                        Hash((ulong)kind);
                        Hash(activation.Seed);
                        Hash((ulong)Math.Round((warningStart - start) * 1000000));
                    }
                }
            }
            previous = now;
        }

        void Hash(ulong data)
        {
            unchecked
            {
                for (int i = 0; i < 8; i++, data >>= 8)
                    ScheduleHash = (ScheduleHash ^ (byte)data) * 1099511628211UL;
            }
        }

        static uint Mix(uint bits)
        {
            unchecked
            {
                bits = (bits ^ (bits >> 16)) * 0x7feb352du;
                bits = (bits ^ (bits >> 15)) * 0x846ca68bu;
                return bits ^ (bits >> 16);
            }
        }

        static uint Next(ref uint state) => Mix(state = unchecked(state + 0x9e3779b9u));
        static double Unit(ref uint state) => Next(ref state) / 4294967296d;
    }
}
