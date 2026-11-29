using System;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace TwinEdge.Gameplay
{
    internal sealed partial class CorridorTrapController
    {
        const float GemHeight = .65f;
        const float GemClearance = .24f;
        Collider[] gemOverlaps = new Collider[8];

        internal bool OwnsGemSupport(Vector3 point) => State != CorridorLifecycle.Inactive &&
            DamageRegion(point) != CorridorDamageRegion.Outside;

        bool TryGemSupport(Vector3 feet, out Vector3 point, Collider expected = null)
        {
            point = default;
            float floor = layout.interior.min.y;
            bool safeZone = DamageRegion(new Vector3(feet.x, floor, feet.z)) is
                CorridorDamageRegion.Entrance or CorridorDamageRegion.Exit;
            if (!safeZone && !expected)
            {
                int tile = safety[0].IndexAt(feet);
                if (tile < 0) return false;
                expected = layout.tiles[tile].floorSupport;
            }
            if (expected && !expected.enabled) return false;

            var physics = layout.gameObject.scene.GetPhysicsScene();
            var origin = new Vector3(feet.x, floor + .2f, feet.z);
            if (!physics.Raycast(origin, Vector3.down, out var hit, .35f, ~0, QueryTriggerInteraction.Ignore) ||
                hit.normal.y < .7f || (expected ? hit.collider != expected :
                    !hit.collider.transform.IsChildOf(layout.transform))) return false;

            point = hit.point + Vector3.up * GemHeight;
            int count;
            while ((count = physics.OverlapSphere(point, GemClearance, gemOverlaps, ~0,
                       QueryTriggerInteraction.Ignore)) == gemOverlaps.Length)
                Array.Resize(ref gemOverlaps, count * 2);
            for (int i = 0; i < count; i++)
                if (!gemOverlaps[i].GetComponentInParent<PlayerMovement>()) return false;
            return true;
        }

        internal bool IsSupportedGemPoint(Vector3 point) =>
            TryGemSupport(point - Vector3.up * GemHeight, out var projected) && (projected - point).sqrMagnitude < .01f;

        internal Vector3 ResolveGemDrop(Vector3 feet)
        {
            if (Mathf.Abs(feet.y - layout.interior.min.y) <= .35f && TryGemSupport(feet, out var exact))
            {
                ObserveGemSupport(exact, feet, "contact");
                return exact;
            }

            Vector3 best = default;
            float bestDistance = float.PositiveInfinity;
            float floor = layout.interior.min.y;
            void Consider(Rect area, Collider support)
            {
                if (area.width < 2 * GemClearance || area.height < 2 * GemClearance) return;
                var candidate = new Vector3(
                    Mathf.Clamp(feet.x, area.xMin + GemClearance, area.xMax - GemClearance), floor,
                    Mathf.Clamp(feet.z, area.yMin + GemClearance, area.yMax - GemClearance));
                float distance = (candidate - feet).sqrMagnitude;
                if (distance >= bestDistance || !TryGemSupport(candidate, out var point, support)) return;
                best = point;
                bestDistance = distance;
            }

            // Saved order is stable. Only candidates closer than the current
            // best trigger a physics query, and open supports never qualify.
            foreach (var tile in layout.tiles)
            {
                if (!tile.floorSupport.enabled) continue;
                foreach (var area in tile.walkableAreas) Consider(area, tile.floorSupport);
            }
            var entrance = layout.entrySafeZone;
            var exit = layout.exitSafeZone;
            Consider(Rect.MinMaxRect(entrance.min.x, entrance.min.z, entrance.max.x, entrance.max.z), null);
            Consider(Rect.MinMaxRect(exit.min.x, exit.min.z, exit.max.x, exit.max.z), null);

            if (float.IsFinite(bestDistance))
            {
                ObserveGemSupport(best, feet, "nearest");
                return best;
            }
            best = layout.respawnSlots[0].position + Vector3.up * GemHeight;
            ObserveGemSupport(best, feet, "entrance");
            return best;
        }

        partial void ObserveGemSupport(Vector3 point, Vector3 feet, string reason);
    }
}
