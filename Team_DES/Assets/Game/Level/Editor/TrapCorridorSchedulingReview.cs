using System;
using System.Diagnostics;
using System.Linq;
using TwinEdge.Gameplay;
using UnityEngine;
using Debug = UnityEngine.Debug;

namespace TwinEdge.Levels.Editor
{
    public static class TrapCorridorSchedulingReview
    {
        static void Require(bool pass, string message)
        {
            if (!pass) throw new InvalidOperationException("TRAP04 " + message);
        }

        public static void ValidateSaved()
        {
            var layout = TrapCorridorMechanicsReview.OpenLayout();
            const int seeds = 20, seconds = 1800, hz = 30;
            double[] area = new double[4], ramp = new double[4];
            int[] histogram = new int[201], concurrent = new int[201], perTile = new int[200];
            long[,] kinds = new long[2, 7];
            double[,] expected = new double[2, 7];
            double longest = 0, totalHold = 0, maxHold = 0;
            int admissions = 0, candidates = 0;
            long tickCpu = 0, allocated = 0;
            ulong firstHash = 0;
            Require(layout.tiles.Length == 200 && layout.tiles.Count(t => t.ArrowEligible) == 40, "layout/eligibility");
            for (uint seed = 1; seed <= seeds + 1; seed++)
            {
                bool replay = seed == seeds + 1;
                var scheduler = new CorridorTrapScheduler(layout.tiles, 1, 1, replay ? 1 : seed, 0);
                var previous = new CorridorTrapActivation[200];
                int batch = 0;
                double now = 0;
                bool Admit(CorridorTrapActivation activation)
                {
                    int index = activation.TileId - 1;
                    var prior = previous[index];
                    Require(prior.Revision == 0 || now >= prior.ActiveEnd && activation.WarningStart >= prior.RestEnd,
                        "the next warning cannot shorten the previous attack or rest");
                    Require(activation.Kind != CorridorTrapKind.Arrow || layout.tiles[index].ArrowEligible, "ineligible arrow");
                    previous[index] = activation;
                    batch++;
                    if (replay) return true;
                    if (prior.Revision != 0) longest = Math.Max(longest, activation.WarningStart - prior.WarningStart);
                    perTile[index]++;
                    int group = layout.tiles[index].ArrowEligible ? 1 : 0;
                    kinds[group, (int)activation.Kind]++;
                    for (int kind = 0; kind < 7; kind++)
                        expected[group, kind] += CorridorTrapDefinition.Weight((CorridorTrapKind)kind, layout.tiles[index]) * .01;
                    double duration = Math.Max(0, Math.Min(seconds, activation.ActiveEnd) -
                        Math.Max(3, activation.WarningStart));
                    area[(int)activation.Zone] += duration;
                    ramp[(int)activation.Zone] += Math.Max(0, Math.Min(3, activation.ActiveEnd) - activation.WarningStart);
                    return true;
                }
                Func<CorridorTrapActivation, bool> admit = Admit;
                long mem = GC.GetAllocatedBytesForCurrentThread();
                for (int tick = 0; tick < seconds * hz; tick++)
                {
                    now = tick / (double)hz;
                    batch = 0;
                    long begin = Stopwatch.GetTimestamp();
                    scheduler.Tick(now, Supported, Safe, admit);
                    tickCpu += Stopwatch.GetTimestamp() - begin;
                    if (replay) continue;
                    concurrent[batch]++;
                    if (now < 3) continue;
                    int danger = 0;
                    foreach (var a in previous)
                        if (a.Revision > 0 && a.WarningStart <= now && now < a.ActiveEnd) danger++;
                    histogram[danger]++;
                }
                allocated += GC.GetAllocatedBytesForCurrentThread() - mem;
                if (replay)
                {
                    Require(firstHash == scheduler.ScheduleHash, "seed 1 replay hash differs");
                    break;
                }
                if (seed == 1) firstHash = scheduler.ScheduleHash;
                admissions += scheduler.Admissions;
                candidates += scheduler.Inspected;
                totalHold += scheduler.TotalHold;
                maxHold = Math.Max(maxHold, scheduler.MaxHold);
                Debug.Log($"TRAP04 SEED seed={seed} schedule={scheduler.ScheduleHash:x16} admissions={scheduler.Admissions}");
            }

            double denominator = seeds * (seconds - 3) * 50d;
            double density = area.Sum() / (denominator * 4);
            for (int zone = 0; zone < 4; zone++)
            {
                double measured = area[zone] / denominator;
                Debug.Log($"TRAP04 ZONE {zone} density={measured:P4} ramp={ramp[zone] / (seeds * 3 * 50d):P4}");
                Require(Math.Abs(measured - CorridorTrapScheduler.Target(zone) / 50) <= .03, "zone density");
            }
            Require(Math.Abs(density - .30) <= .02 && perTile.Min() > 0, "whole corridor density and starvation");
            Debug.Log($"TRAP04 TOTAL seeds={seeds} duration={seconds} density={density:P4} risk_p50={Percentile(histogram, .50)} risk_p95={Percentile(histogram, .95)} risk_p99={Percentile(histogram, .99)} peak={Array.FindLastIndex(histogram, n => n > 0)}");
            Debug.Log($"TRAP04 SCHEDULER admissions={admissions} inspected={candidates} activations_per_tile={perTile.Min()}..{perTile.Max()} longest_interval={longest:F3}s hold_mean={totalHold / admissions:F3}s hold_max={maxHold:F3}s mean_cpu={tickCpu * 1e6 / Stopwatch.Frequency / ((seeds + 1) * seconds * hz):F3}us measured_loop_bytes={allocated} concurrent={string.Join(",", concurrent.TakeWhile((_, i) => i <= Array.FindLastIndex(concurrent, n => n > 0)))}");
            for (int group = 0; group < 2; group++)
            {
                long count = 0;
                for (int kind = 0; kind < 7; kind++) count += kinds[group, kind];
                for (int kind = 0; kind < 7; kind++)
                {
                    double p = expected[group, kind] / count;
                    double tolerance = Math.Max(.001, 5 * Math.Sqrt(p * (1 - p) / count));
                    double observed = (double)kinds[group, kind] / count;
                    Debug.Log($"TRAP04 WEIGHT wall={group} kind={(CorridorTrapKind)kind} count={kinds[group, kind]}/{count} observed={observed:P4} expected={p:P4} tolerance={tolerance:P4}");
                    Require(Math.Abs(observed - p) <= tolerance, $"weighted estimate wall={group} kind={kind}");
                }
            }
            VerifyLifecycle();
            VerifySafety(layout);
            VerifyReplicaClock(layout);
            Debug.Log("TRAP04 PASS accelerated saved-layout scheduler, safety and lifecycle");
        }

        static bool Supported(int _) => true;
        static int Safe(int _, double __) => 0;

        static int Percentile(int[] buckets, double p)
        {
            double threshold = buckets.Sum() * p;
            for (int i = 0; i < buckets.Length; i++)
                if ((threshold -= buckets[i]) <= 0) return i;
            return buckets.Length - 1;
        }

        static void VerifyLifecycle()
        {
            var state = new CorridorTrapLifecycle();
            Require(!state.Resolve() && state.State == CorridorLifecycle.Inactive, "initial inactive");
            Require(state.FirstDoorCrossing() && !state.FirstDoorCrossing(), "one first door crossing");
            state.Enter(0, CorridorRoute.Hall);
            state.Cancel(0);
            state.End(0, CorridorRoute.Hall);
            state.Merge(0);
            Require(state.Completed == 0, "cancelled hall route cannot complete");
            state.Enter(0, CorridorRoute.Hall);
            state.End(0, CorridorRoute.Hall);
            state.Merge(0);
            Require(!state.Resolve() && state.Completed == 1, "one slot hall completion");
            state.Enter(1, CorridorRoute.Sewer);
            state.End(1, CorridorRoute.Sewer);
            state.Merge(1);
            Require(state.Resolve() && state.State == CorridorLifecycle.Paused, "hall and isolated sewer completion");
            state.Enter(0, CorridorRoute.Hall);
            Require(state.Resolve() && state.Epoch == 2, "new epoch on Hall reentry");
            state.ApproveBridge(0);
            Require(!state.Resolve(), "one checkpoint cannot stop");
            state.ApproveBridge(1);
            state.Enter(1, CorridorRoute.Hall);
            Require(state.Resolve() && state.State == CorridorLifecycle.Stopped, "two bridge approvals beat reentry");
            state.Enter(0, CorridorRoute.Hall);
            Require(!state.Resolve() && state.Epoch == 2, "no post-stop schedule");
        }

        static void VerifyReplicaClock(TrapCorridorLayoutV3 layout)
        {
            var tile = TrapCorridorMechanicsReview.ClearTile(layout);
            var empty = TrapCorridorMechanicsReview.Nobody;
            using var replica = new CorridorTrapMechanics(layout, false, 7, 2, explicitReplica: true);
            var activation = new CorridorTrapActivation(CorridorTrapKind.Collapse, tile, 7, 2, 1, 1, 3);
            Require(replica.TryActivate(activation), "replica schedules into a pending slot");
            replica.Tick(activation.WarningStart + .05, empty);
            Require(replica.TryGetPhase(tile.id, out var phase) && phase == CorridorTrapPhase.Warning, "warning boundary");
            replica.Tick(activation.WarningStart - .1, empty);
            Require(replica.TryGetPhase(tile.id, out phase) && phase == CorridorTrapPhase.Warning, "clock rewind stays in warning");
            replica.Tick(activation.ActiveStart, empty);
            Require(tile.floorSupport.enabled, "replica waits for an approved support edge");
            try
            {
                tile.floorSupport.enabled = false;
                replica.Tick(activation.RestEnd + 1, empty);
                Require(replica.TryGetPhase(tile.id, out phase) && phase == CorridorTrapPhase.Restoring,
                    "large clock step retains the outstanding hole");
                Require(!tile.floorSupport.enabled, "local timer cannot restore");
            }
            finally { tile.floorSupport.enabled = true; }
            replica.Tick(activation.RestEnd + 2, empty);
            Require(!replica.TryGetPhase(tile.id, out _) && !replica.TryActivate(activation),
                "approved restoration releases the slot and rejects a stale revision");
            var late = new CorridorTrapActivation(CorridorTrapKind.Spike, tile, 7, 2, 2, 20, 4);
            var successor = new CorridorTrapActivation(CorridorTrapKind.Blade, tile, 7, 2, 3, late.RestEnd + .5, 5);
            Require(replica.TryActivate(late) && replica.TryActivate(successor),
                "new admission supersedes an older slot retained by a lagging display clock");
        }

        public static void ValidateSafety() => VerifySafety(TrapCorridorMechanicsReview.OpenLayout());

        static void VerifySafety(TrapCorridorLayoutV3 layout)
        {
            var probe = TrapCorridorMechanicsReview.Probe();
            try
            {
                var search = new CorridorTrapSafety(layout);
                var tile = TrapCorridorMechanicsReview.ClearTile(layout);
                TrapCorridorMechanicsReview.Place(probe, tile.worldCenter);
                var target = new CorridorTrapTarget(0, 1, probe, TrapCorridorMechanicsReview.Center(probe));
                var scheduler = new CorridorTrapScheduler(layout.tiles, 1, 1, 1, 0);
                search.Sample(target, probe.transform.position, 3.5f, 1);
                Require(search.Evaluate(scheduler, 0) == tile.id, "own tile safety");
                int alternate = search.Evaluate(scheduler, 0, tile.id - 1, .5);
                Require(alternate > 0 && alternate != tile.id, $"proposed warning keeps alternate: {search.Failure}");
                search.Sample(target, probe.transform.position, 0, .7f);
                Require(search.Evaluate(scheduler, 0, tile.id - 1, .5) == 0 &&
                    search.Failure.HasFlag(CorridorSafetyFailure.TravelTime), "speed scale/arrival failure");
                tile.floorSupport.enabled = false;
                search.Sample(target, probe.transform.position, 3.5f, .85f);
                Require(search.Evaluate(scheduler, 0) == 0 &&
                    search.Failure.HasFlag(CorridorSafetyFailure.MissingSupport), "removed support excluded");
                tile.floorSupport.enabled = true;
                search.Sample(target, layout.entrySafeZone.center, 3.5f, 1);
                Require(!search.Applicable, "safe end exclusion");
            }
            finally { UnityEngine.Object.DestroyImmediate(probe.gameObject); }
        }
    }
}
