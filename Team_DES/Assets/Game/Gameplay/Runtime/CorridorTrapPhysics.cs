using System;
using UnityEngine;

namespace TwinEdge.Gameplay
{
    public readonly struct CorridorTrapTarget
    {
        public readonly int Slot, Life;
        internal readonly ulong PlayerObject;
        internal readonly bool RecoveryPending;
        public readonly Vector3 PreviousCenter, Center;
        public readonly float Radius, HalfAxis;

        // Positions must refer to the same life and consecutive clock samples. After a
        // respawn or teleport, pass the current center as the previous center as well.
        public CorridorTrapTarget(int slot, int life, CharacterController controller, Vector3 previousCenter,
            ulong playerObject = 0, bool recoveryPending = false)
        {
            Slot = slot;
            Life = life;
            PlayerObject = playerObject;
            RecoveryPending = recoveryPending;
            Center = controller.transform.TransformPoint(controller.center);
            PreviousCenter = previousCenter;
            Vector3 scale = controller.transform.lossyScale;
            Radius = controller.radius * Mathf.Max(Mathf.Abs(scale.x), Mathf.Abs(scale.z));
            HalfAxis = Mathf.Max(0, controller.height * Mathf.Abs(scale.y) * .5f - Radius);
        }

        internal Vector3 CenterAt(float fraction) => Vector3.LerpUnclamped(PreviousCenter, Center, fraction);
    }

    internal static class CorridorTrapPhysics
    {
        internal static float CapsuleBoxDistance(Vector3 center, float halfAxis, Bounds box)
        {
            Vector3 offset = Abs(center - box.center) - box.extents;
            offset.y -= halfAxis;
            return Vector3.Max(Vector3.zero, offset).magnitude;
        }

        internal static bool SweptCapsuleBox(CorridorTrapTarget target, Bounds box)
        {
            // Extend the box by the capsule's axis segment and sweep its center.
            var swept = new Bounds(target.PreviousCenter, Vector3.zero);
            swept.Encapsulate(target.Center);
            swept.Expand(new Vector3(target.Radius * 2, (target.Radius + target.HalfAxis) * 2, target.Radius * 2));
            if (!swept.Intersects(box)) return false;
            box.Expand(Vector3.up * (target.HalfAxis * 2));
            float radiusSquared = target.Radius * target.Radius;
            Vector3 start = target.PreviousCenter;
            Vector3 end = target.Center;
            if (box.SqrDistance(start) <= radiusSquared || box.SqrDistance(end) <= radiusSquared) return true;
            Vector3 movement = end - start;
            if (Slope(start) >= 0 || Slope(end) <= 0) return false;

            // The squared distance to a box is convex. Find its minimum along
            // the path, retaining enough tolerance to keep restoration conservative.
            float low = 0, high = 1;
            for (int i = 0; i < 16; i++)
            {
                float middle = (low + high) * .5f;
                if (Slope(start + movement * middle) < 0) low = middle;
                else high = middle;
            }
            float tolerance = target.Radius + movement.magnitude / 65536;
            return box.SqrDistance(start + movement * ((low + high) * .5f)) <= tolerance * tolerance;

            float Slope(Vector3 point) => Vector3.Dot(point - box.ClosestPoint(point), movement);
        }

        internal static Bounds TileVolume(Levels.TrapCorridorLayoutV3.Tile tile, float height) =>
            new(tile.worldCenter + Vector3.up * (height * .5f),
                new Vector3(tile.floorBounds.size.x, height, tile.floorBounds.size.z));

        internal static float BladeAngle(CorridorTrapActivation activation, double time) =>
            CorridorTrapDefinition.BladeSpeed * activation.BladeDirection *
            (float)Math.Max(0, time - activation.ActiveStart);

        internal static Bounds BladeBox(int side)
        {
            float radius = CorridorTrapDefinition.BladeRadius;
            float halfWidth = CorridorTrapDefinition.BladeWidth * .5f;
            float half = Mathf.Sqrt(radius * radius - halfWidth * halfWidth) * .5f;
            return new Bounds(new Vector3(0, CorridorTrapDefinition.BladeBottom + CorridorTrapDefinition.BladeHeight * .5f, side * half),
                new Vector3(CorridorTrapDefinition.BladeWidth, CorridorTrapDefinition.BladeHeight, half * 2));
        }

        internal static bool BladeSweep(Vector3 tileCenter, CorridorTrapTarget target, Vector3 start, Vector3 end,
            float startAngle, float endAngle, out float contact)
        {
            float radius = target.Radius;
            float height = target.HalfAxis + radius;
            if (Mathf.Min(start.y, end.y) - height > tileCenter.y +
                CorridorTrapDefinition.BladeBottom + CorridorTrapDefinition.BladeHeight ||
                Mathf.Max(start.y, end.y) + height < tileCenter.y + CorridorTrapDefinition.BladeBottom)
            {
                contact = 0;
                return false;
            }

            float distance = Vector3.Distance(start, end) + Mathf.Abs(endAngle - startAngle) * Mathf.Deg2Rad *
                CorridorTrapDefinition.BladeRadius;
            return Search(0, 1, distance * .5f, out contact);

            bool Search(float from, float to, float error, out float hit)
            {
                float middle = (from + to) * .5f;
                Vector3 center = Quaternion.Euler(0, -Mathf.LerpUnclamped(startAngle, endAngle, middle), 0) *
                                 (Vector3.LerpUnclamped(start, end, middle) - tileCenter);
                float separation = Mathf.Min(CapsuleBoxDistance(center, target.HalfAxis, BladeBox(1)),
                    CapsuleBoxDistance(center, target.HalfAxis, BladeBox(-1)));
                hit = middle;
                if (separation > radius + error) return false;
                // Bound the movement of both blade tip and capsule over each interval.
                // Keep conservative contact to within 4 mm at the finest subdivision.
                if (error <= .004f) return true;
                return Search(from, middle, error * .5f, out hit) || Search(middle, to, error * .5f, out hit);
            }
        }

        // First intersection of a point sweep with a vertical capsule at the origin.
        // Subtract the target's linear displacement before calling for moving targets.
        internal static float CapsuleEntry(Vector3 start, Vector3 delta, float halfAxis, float radius)
        {
            Vector3 nearestAxis = new(0, Mathf.Clamp(start.y, -halfAxis, halfAxis), 0);
            if ((start - nearestAxis).sqrMagnitude <= radius * radius) return 0;
            float entry = float.PositiveInfinity;
            Vector2 p = new(start.x, start.z);
            Vector2 d = new(delta.x, delta.z);
            float cylinder = Entry(Vector2.Dot(d, d), Vector2.Dot(p, d), p.sqrMagnitude - radius * radius);
            float y = start.y + delta.y * cylinder;
            if (float.IsFinite(cylinder) && Mathf.Abs(y) <= halfAxis) entry = cylinder;
            for (int sign = -1; sign <= 1; sign += 2)
            {
                Vector3 offset = start - Vector3.up * (halfAxis * sign);
                entry = Mathf.Min(entry, Entry(delta.sqrMagnitude, Vector3.Dot(offset, delta),
                    offset.sqrMagnitude - radius * radius));
            }
            return entry <= 1 ? entry : float.PositiveInfinity;
        }

        static float Entry(float a, float b, float c)
        {
            float discriminant = b * b - a * c;
            if (a <= 0 || b >= 0 || discriminant < 0) return float.PositiveInfinity;
            float root = c / (-b + Mathf.Sqrt(discriminant));
            return root >= 0 ? root : float.PositiveInfinity;
        }

        static Vector3 Abs(Vector3 value) => new(Mathf.Abs(value.x), Mathf.Abs(value.y), Mathf.Abs(value.z));
    }
}
