using System;
using TwinEdge.Audio;
using TwinEdge.Levels;
using UnityEngine;

namespace TwinEdge.Gameplay
{
    public enum CorridorTrapKind { Spike, Flame, Arrow, Falling, Collapse, Shock, Blade }
    public enum CorridorTrapPhase { Pending, Warning, Active, Restoring, Rest }

    public readonly struct CorridorTrapDefinition
    {
        public const float SpikeHeight = .85f;
        public const float FlameHeight = 5f;
        public const float FallingHeight = 4f;
        public const float BladeRadius = 2.3f;
        public const float BladeSpeed = 180f;
        public const float BladeBottom = .45f;
        public const float BladeHeight = .24f;
        public const float BladeWidth = .24f;
        public const float ArrowSpeed = 20f;
        public const float ArrowRadius = .02f;
        public const float ArrowLifetime = 4f;
        public const double ArrowInterval = .25;
        public const int ArrowCount = 3;
        public const double ShockRepeat = .35;
        public const float ShockSeconds = .5f;

        static readonly CorridorTrapDefinition[] Definitions =
        {
            new(.8, .5, .8, 2, 1, 30, 25, 20, 15),
            new(1, .7, 1.8, 3, 1.5, 10, 15, 20, 25),
            new(.8, .5, 1, 2.5, 1.5, 0, 0, 0, 0),
            new(1, .7, .5, 3, 2, 10, 10, 15, 15),
            new(1, .9, 2, 3, 2.5, 5, 8, 10, 15),
            new(.9, .6, .5, 2.5, 1.5, 20, 17, 15, 10),
            new(.9, .6, 1.5, 2.5, 1.5, 25, 25, 20, 20)
        };

        readonly double earlyWarning, finalWarning, earlyRest, finalRest;
        readonly int earlyWeight, middleWeight, lateWeight, finalWeight;
        public readonly double ActiveSeconds;

        CorridorTrapDefinition(double earlyWarning, double finalWarning, double activeSeconds,
            double earlyRest, double finalRest, int earlyWeight, int middleWeight, int lateWeight, int finalWeight)
        {
            this.earlyWarning = earlyWarning;
            this.finalWarning = finalWarning;
            this.earlyRest = earlyRest;
            this.finalRest = finalRest;
            this.earlyWeight = earlyWeight;
            this.middleWeight = middleWeight;
            this.lateWeight = lateWeight;
            this.finalWeight = finalWeight;
            ActiveSeconds = activeSeconds;
        }

        public static CorridorTrapDefinition For(CorridorTrapKind kind) => Definitions[(int)kind];
        public double WarningSeconds(TrapCorridorLayoutV3.DifficultyZone zone) =>
            earlyWarning + (finalWarning - earlyWarning) * (int)zone / 3;
        public double RestSeconds(TrapCorridorLayoutV3.DifficultyZone zone) =>
            earlyRest + (finalRest - earlyRest) * (int)zone / 3;

        public static double Weight(CorridorTrapKind kind, TrapCorridorLayoutV3.Tile tile)
        {
            if (kind == CorridorTrapKind.Arrow) return tile.ArrowEligible ? 15 : 0;
            var definition = For(kind);
            int weight = tile.zone switch
            {
                TrapCorridorLayoutV3.DifficultyZone.Early => definition.earlyWeight,
                TrapCorridorLayoutV3.DifficultyZone.Middle => definition.middleWeight,
                TrapCorridorLayoutV3.DifficultyZone.Late => definition.lateWeight,
                _ => definition.finalWeight
            };
            return tile.ArrowEligible ? weight * .85 : weight;
        }

        internal static AudioCueId Cue(CorridorTrapKind kind, bool active) =>
            (AudioCueId)((int)AudioCueId.CorridorSpikeWarning + (int)kind * 2 + (active ? 1 : 0));
    }

    public readonly struct CorridorTrapActivation
    {
        public readonly CorridorTrapKind Kind;
        public readonly int TileId;
        public readonly TrapCorridorLayoutV3.DifficultyZone Zone;
        public readonly ulong Match;
        public readonly uint Epoch, Revision, Seed;
        public readonly double WarningStart, ActiveStart, ActiveEnd, RestEnd;

        public CorridorTrapActivation(CorridorTrapKind kind, TrapCorridorLayoutV3.Tile tile,
            ulong match, uint epoch, uint revision, double warningStart, uint seed)
        {
            if ((uint)kind > (uint)CorridorTrapKind.Blade || !double.IsFinite(warningStart) || revision == 0)
                throw new ArgumentOutOfRangeException(nameof(revision), "Invalid corridor activation.");
            var definition = CorridorTrapDefinition.For(kind);
            Kind = kind;
            TileId = tile.id;
            Zone = tile.zone;
            Match = match;
            Epoch = epoch;
            Revision = revision;
            Seed = seed;
            WarningStart = warningStart;
            ActiveStart = warningStart + definition.WarningSeconds(Zone);
            ActiveEnd = ActiveStart + definition.ActiveSeconds;
            RestEnd = ActiveEnd + definition.RestSeconds(Zone);
        }

        public CorridorTrapPhase PhaseAt(double time) =>
            time < WarningStart ? CorridorTrapPhase.Pending :
            time < ActiveStart ? CorridorTrapPhase.Warning :
            time < ActiveEnd ? CorridorTrapPhase.Active : CorridorTrapPhase.Rest;

        // Independent deterministic streams let a late observer derive the same geometry.
        internal uint RandomBits(uint stream)
        {
            unchecked
            {
                uint bits = Seed ^ ((uint)TileId * 0x9e3779b9u) ^ (Revision * 0x85ebca6bu) ^ (stream * 0xc2b2ae35u);
                bits = (bits ^ (bits >> 16)) * 0x7feb352du;
                bits = (bits ^ (bits >> 15)) * 0x846ca68bu;
                return bits ^ (bits >> 16);
            }
        }

        public int BladeDirection => (RandomBits(1) & 1) == 0 ? 1 : -1;
        public Vector3 ShockDirection
        {
            get
            {
                int direction = (int)(RandomBits(2) & 7);
                return new Vector3(direction is 0 or 1 or 2 ? 1 : direction is 4 or 5 or 6 ? -1 : 0,
                    0, direction is 2 or 3 or 4 ? 1 : direction is 0 or 6 or 7 ? -1 : 0);
            }
        }

        public Vector3 ArrowOrigin(TrapCorridorLayoutV3.Tile tile, int shot)
        {
            Vector3 across = Vector3.Cross(tile.arrowAxis, Vector3.up);
            float width = Mathf.Max(0, tile.arrowHalfSpan - CorridorTrapDefinition.ArrowRadius);
            float offset = shot == 0 ? 0 : Mathf.Lerp(-width, width, (RandomBits((uint)(3 + shot)) >> 8) / 16777216f);
            return tile.arrowAnchor + across * offset;
        }
    }
}
