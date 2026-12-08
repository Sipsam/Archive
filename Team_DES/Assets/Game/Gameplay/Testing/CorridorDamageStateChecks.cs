#if UNITY_EDITOR
using System;
using UnityEngine;

namespace TwinEdge.Gameplay
{
    public static class CorridorDamageStateChecks
    {
        public static void Run()
        {
            (CorridorTrapKind trap, int slow, int reset)[] timings =
            {
                (CorridorTrapKind.Spike, 2, 5), (CorridorTrapKind.Flame, 4, 10),
                (CorridorTrapKind.Arrow, 3, 8), (CorridorTrapKind.Falling, 5, 15),
                (CorridorTrapKind.Blade, 3, 10)
            };
            foreach (var (trap, slow, reset) in timings)
            {
                const double start = 100;
                CorridorStrikeState state = default;
                Require(state.TryStrike(trap, start) && state.Strikes == 1, "first");
                Require(state.SlowUntil == start + slow && state.ResetAt == start + reset, "trap deadlines");
                Require(state.SpeedScale(start) == .85f && state.SpeedScale(state.SlowUntil) == 1 &&
                    state.Strikes == 1, "slow-only expiry");
                Require(!state.TryStrike(trap, state.ImmuneUntil - .001), "inside immunity");
                Require(!state.TryStrike(CorridorTrapKind.Shock, state.ImmuneUntil) &&
                    !state.TryStrike(CorridorTrapKind.Collapse, state.ImmuneUntil) && state.Strikes == 1, "exceptions");
                double second = state.ImmuneUntil;
                Require(state.TryStrike(CorridorTrapKind.Falling, second) && state.Strikes == 2 &&
                    state.SpeedScale(second) == .70f && state.SlowUntil == second + 5 &&
                    state.ResetAt == second + 15, "immunity boundary and second deadlines");
                var survived = state;
                Require(state.TryStrike(trap, state.ImmuneUntil) && state.Strikes == 3 &&
                    !state.TryStrike(trap, state.ResetAt + 1), "third remains terminal");
                Require(survived.TryStrike(trap, survived.ResetAt) && survived.Strikes == 1, "exact reset boundary");
                survived.Clear();
                Require(survived.Strikes == 0 && survived.SlowUntil == 0 && survived.ResetAt == 0 &&
                    survived.ImmuneUntil == 0, "full boundary reset");
            }
            Debug.Log("TRAP05 PASS deterministic strike state and all deadlines");
        }

        static void Require(bool pass, string message)
        {
            if (!pass) throw new InvalidOperationException("TRAP05 " + message);
        }
    }
}
#endif
