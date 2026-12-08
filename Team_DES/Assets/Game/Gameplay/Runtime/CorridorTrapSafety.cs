using System;
using TwinEdge.Levels;
using UnityEngine;
using static TwinEdge.Levels.TrapCorridorLayoutV3;

namespace TwinEdge.Gameplay
{
    [Flags]
    public enum CorridorSafetyFailure
    {
        None = 0, Obstructed = 1, MissingSupport = 2, WarningConflict = 4, TravelTime = 8, Density = 16
    }

    /// <summary>Walkable capsule routes within one player's current 3횞3 neighborhood.</summary>
    public sealed class CorridorTrapSafety
    {
        public const double SafeSeconds = 2.5;
        readonly TrapCorridorLayoutV3 layout;
        readonly PhysicsScene physics;
        readonly Vector3[] points = new Vector3[32];
        readonly int[] indices = new int[32];
        readonly float[] distance = new float[32];
        readonly int[] paths = new int[32];
        readonly float[,] pathExit = new float[32, 9];
        readonly float[] segmentExit = new float[9];
        readonly bool[] visited = new bool[32];
        RaycastHit[] hits = new RaycastHit[8];
        Collider[] overlaps = new Collider[8];
        int row, column, count;
        float radius, halfAxis, speed;

        public bool Applicable { get; private set; }
        public int LastCandidate { get; private set; }
        public CorridorSafetyFailure Failure { get; private set; }
        CorridorSafetyFailure geometryFailures;

        public CorridorTrapSafety(TrapCorridorLayoutV3 layout)
        {
            this.layout = layout;
            physics = layout.gameObject.scene.GetPhysicsScene();
        }

        public int IndexAt(Vector3 point)
        {
            Vector3 first = layout.tiles[0].worldCenter;
            int c = Mathf.FloorToInt((point.x - first.x) / TileSize + .5f);
            int r = Mathf.FloorToInt((first.z - point.z) / TileSize + .5f);
            return (uint)r < Rows && (uint)c < Columns ? r * Columns + c : -1;
        }

        public void Sample(CorridorTrapTarget capsule, Vector3 feet, float groundSpeed, float speedScale)
        {
            int start = IndexAt(feet);
            Applicable = start >= 0 && Mathf.Abs(feet.y - layout.tiles[0].worldCenter.y) < 3 &&
                !layout.entrySafeZone.Contains(feet) && !layout.exitSafeZone.Contains(feet);
            count = 0;
            geometryFailures = CorridorSafetyFailure.None;
            if (!Applicable) return;
            speed = groundSpeed * speedScale;
            radius = capsule.Radius;
            halfAxis = capsule.HalfAxis;
            row = start / Columns;
            column = start % Columns;
            feet.y = layout.tiles[start].worldCenter.y;
            if (!HasFloor(start)) geometryFailures |= CorridorSafetyFailure.MissingSupport;
            if (HasFloor(start) && Clear(feet, feet)) Add(feet, start);
            else
            {
                geometryFailures |= CorridorSafetyFailure.Obstructed;
                return;
            }

            for (int r = Math.Max(0, row - 1); r <= Math.Min(Rows - 1, row + 1); r++)
            for (int c = Math.Max(0, column - 1); c <= Math.Min(Columns - 1, column + 1); c++)
            {
                int index = r * Columns + c;
                var tile = layout.tiles[index];
                if (!HasFloor(index))
                {
                    geometryFailures |= CorridorSafetyFailure.MissingSupport;
                    continue;
                }
                if (Clear(tile.worldCenter, tile.worldCenter)) Add(tile.worldCenter, index);
                else geometryFailures |= CorridorSafetyFailure.Obstructed;
                if (!tile.obstacle || tile.walkableAreas == null) continue;
                foreach (var area in tile.walkableAreas)
                {
                    var waypoint = new Vector3(area.center.x, tile.worldCenter.y, area.center.y);
                    if (Clear(waypoint, waypoint)) Add(waypoint, index);
                }
            }

            for (int i = 0; i < count; i++)
            {
                int nearest = -1;
                for (int j = 0; j < count; j++)
                    if (!visited[j] && float.IsFinite(distance[j]) && (nearest < 0 || distance[j] < distance[nearest]))
                        nearest = j;
                if (nearest < 0) break;
                visited[nearest] = true;
                int from = indices[nearest];
                for (int j = 1; j < count; j++)
                {
                    int to = indices[j];
                    if (visited[j] || Math.Abs(from / Columns - to / Columns) > 1 ||
                        Math.Abs(from % Columns - to % Columns) > 1) continue;
                    float length = Vector3.Distance(points[nearest], points[j]);
                    float total = distance[nearest] + length;
                    if (total >= distance[j]) continue;
                    if (!SupportedSegment(points[nearest], points[j], length, out int mask) ||
                        !Clear(points[nearest], points[j])) continue;
                    distance[j] = total;
                    for (int local = 0; local < 9; local++)
                        pathExit[j, local] = (mask & (1 << local)) != 0
                            ? distance[nearest] + segmentExit[local] : pathExit[nearest, local];
                    paths[j] = paths[nearest] | mask;
                }
            }
        }

        public int Evaluate(CorridorTrapScheduler scheduler, double now, int proposed = -1, double warningStart = 0)
        {
            Failure = geometryFailures;
            LastCandidate = 0;
            if (!Applicable) return 0;
            for (int i = 0; i < count; i++)
            {
                if (!float.IsFinite(distance[i]))
                {
                    Failure |= CorridorSafetyFailure.Obstructed;
                    continue;
                }
                double travel = distance[i] <= .01f ? 0 : speed > 0 ? distance[i] / speed : double.PositiveInfinity;
                if (travel > SafeSeconds)
                {
                    Failure |= CorridorSafetyFailure.TravelTime;
                    continue;
                }
                int index = indices[i];
                double arrival = now + travel;
                if (!Fits(index, now, arrival + SafeSeconds, scheduler, proposed, warningStart, false) ||
                    !PathFits(i, now, scheduler, proposed, warningStart))
                    continue;
                LastCandidate = index + 1;
                return LastCandidate;
            }
            return 0;
        }

#if UNITY_EDITOR
        public float RouteDistanceForReview(int tileId, Vector3 waypoint)
        {
            for (int i = 0; i < count; i++)
                if (indices[i] == tileId - 1 && points[i] == waypoint) return distance[i];
            return float.PositiveInfinity;
        }
#endif

        bool PathFits(int node, double now, CorridorTrapScheduler scheduler, int proposed, double warningStart)
        {
            for (int local = 0; local < 9; local++)
            {
                if ((paths[node] & (1 << local)) == 0) continue;
                int index = (row + local / 3 - 1) * Columns + column + local % 3 - 1;
                double exit = pathExit[node, local] <= .01f ? now : now + pathExit[node, local] / speed;
                if (!Fits(index, now, exit, scheduler, proposed, warningStart + .5, true)) return false;
            }
            return true;
        }

        bool Fits(int index, double now, double until, CorridorTrapScheduler scheduler,
            int proposed, double warningStart, bool transit)
        {
            if (!HasFloor(index))
            {
                Failure |= CorridorSafetyFailure.MissingSupport;
                return false;
            }
            var activation = scheduler.ActivationAt(index);
            // A traveler may leave a warning tile while it still physically supports the route.
            double begins = transit ? activation.ActiveStart : activation.WarningStart;
            if (activation.Revision != 0 && activation.ActiveEnd > now && begins < until ||
                index == proposed && warningStart < until)
            {
                Failure |= CorridorSafetyFailure.WarningConflict;
                return false;
            }
            return true;
        }

        bool HasFloor(int index)
        {
            var support = layout.tiles[index].floorSupport;
            return support && support.enabled && support.gameObject.activeInHierarchy;
        }

        void Add(Vector3 point, int index)
        {
            points[count] = point;
            indices[count] = index;
            distance[count] = count == 0 ? 0 : float.PositiveInfinity;
            paths[count] = Mask(index);
            for (int local = 0; local < 9; local++) pathExit[count, local] = 0;
            visited[count++] = false;
        }

        int LocalIndex(int index) => (index / Columns - row + 1) * 3 + index % Columns - column + 1;
        int Mask(int index) => 1 << LocalIndex(index);

        bool SupportedSegment(Vector3 a, Vector3 b, float length, out int mask)
        {
            mask = 0;
            int steps = Math.Max(1, Mathf.CeilToInt(length / .25f));
            for (int i = 0; i <= steps; i++)
            {
                var point = Vector3.Lerp(a, b, i / (float)steps);
                int index = IndexAt(point);
                if (index < 0 || !HasFloor(index)) return false;
                int local = LocalIndex(index);
                mask |= 1 << local;
                segmentExit[local] = Math.Min(length, length * (i + 1) / steps);
            }
            return true;
        }

        bool Clear(Vector3 from, Vector3 to)
        {
            // Slight floor clearance keeps the horizontal cast off coplanar tile seams.
            Vector3 low = from + Vector3.up * (radius + .06f);
            Vector3 high = low + Vector3.up * (halfAxis * 2);
            Vector3 delta = to - from;
            int size;
            if (delta.sqrMagnitude < .00001f)
            {
                while ((size = physics.OverlapCapsule(low, high, radius, overlaps, ~0, QueryTriggerInteraction.Ignore)) == overlaps.Length)
                    Array.Resize(ref overlaps, overlaps.Length * 2);
                for (int i = 0; i < size; i++)
                    if (IsWorld(overlaps[i])) return false;
                return true;
            }
            while ((size = physics.CapsuleCast(low, high, radius, delta.normalized, hits, delta.magnitude,
                       ~0, QueryTriggerInteraction.Ignore)) == hits.Length)
                Array.Resize(ref hits, hits.Length * 2);
            for (int i = 0; i < size; i++)
                if (IsWorld(hits[i].collider)) return false;
            return true;
        }

        static bool IsWorld(Collider collider) => collider && collider is not CharacterController &&
            !collider.GetComponentInParent<GameplayCharacter>();
    }
}
