using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using static TwinEdge.Levels.TrapCorridorLayoutV3;

namespace TwinEdge.Levels.Editor
{
    public static class TrapCorridorReviewV3
    {
        private const string PlayerPath = "Assets/Game/Gameplay/Prefabs/V3NetworkPlayer.prefab";
        private const QueryTriggerInteraction IgnoreTriggers = QueryTriggerInteraction.Ignore;

        public static void ReviewWithGraphics()
        {
            // Visual evidence remains available if a later physics assertion fails.
            TrapCorridorScreenshotsV3.CaptureReview();
            ValidateSaved();
        }

        public static void ValidateSaved()
        {
            var level = EditorSceneManager.OpenScene(TrapCorridorGeneratorV3.ScenePath);
            var root = level.GetRootGameObjects().Single(go => go.name == TrapCorridorGeneratorV3.RootName);
            var layout = root.GetComponent<TrapCorridorLayoutV3>();
            var player = AssetDatabase.LoadAssetAtPath<GameObject>(PlayerPath);
            var collider = player.GetComponent<CharacterController>();
            var failures = new List<string>();
            Physics.SyncTransforms();

            void Check(bool passed, string label)
            {
                if (!passed) failures.Add(label);
            }

            Check(layout.tiles.Length == Rows * Columns && layout.tiles.Select(tile => tile.id).Distinct().Count() == 200,
                "200 unique tiles");
            Check(layout.interior.size == new Vector3(50, 15, 106) && layout.pit.size == new Vector3(50, 9, 100) &&
                  layout.entrySafeZone.size == new Vector3(50, 15, 3) && layout.exitSafeZone.size == layout.entrySafeZone.size,
                "authored dimensions");
            Check(layout.sewerReservation.size == new Vector3(7, 7, 106), "sewer reservation");
            string signature = string.Join("\n", layout.tiles.Select(tile => FormattableString.Invariant(
                $"{tile.id}:{tile.row}:{tile.column}:{tile.zone}:{tile.worldCenter.x:F3}/{tile.worldCenter.y:F3}/{tile.worldCenter.z:F3}:{tile.wallAdjacency}:{(tile.obstacle ? tile.obstacle.name : "-")}")));
            using var sha = SHA256.Create();
            Debug.Log("TRAP02 tile mapping SHA256: " + BitConverter.ToString(sha.ComputeHash(Encoding.UTF8.GetBytes(signature))).Replace("-", ""));
            var solid = Physics.OverlapBox(layout.sewerReservation.center, layout.sewerReservation.extents - Vector3.one * .6f,
                Quaternion.identity, ~0, IgnoreTriggers)
                .Where(hit => !hit.GetComponentInParent<SewerLayoutV3>()).ToArray();
            Check(solid.Length == 0, "sewer core solid overlap " + string.Join(", ", solid.Select(hit => hit.name)));
            Check(root.GetComponentsInChildren<Transform>(true).All(item => GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(item.gameObject) == 0),
                "missing script in generated corridor");

            var colliders = root.GetComponentsInChildren<Collider>();
            var renderers = root.GetComponentsInChildren<MeshRenderer>();
            var filters = root.GetComponentsInChildren<MeshFilter>();
            Debug.Log($"TRAP02 static geometry: objects={root.GetComponentsInChildren<Transform>(true).Length} " +
                      $"renderers={renderers.Length} colliders={colliders.Length} " +
                      $"meshes={filters.Select(filter => filter.sharedMesh).Distinct().Count()} " +
                      $"materials={renderers.SelectMany(renderer => renderer.sharedMaterials).Distinct().Count()} " +
                      $"triangles={filters.Sum(filter => (long)filter.sharedMesh.GetIndexCount(0) / 3)} " +
                      $"lights={root.GetComponentsInChildren<Light>().Length}");

            var probe = new GameObject("Validation only (unsaved)");
            probe.SetActive(false);
            var controller = probe.AddComponent<CharacterController>();
            controller.center = collider.center;
            controller.radius = collider.radius;
            controller.height = collider.height;
            controller.skinWidth = collider.skinWidth;
            controller.stepOffset = collider.stepOffset;
            controller.slopeLimit = collider.slopeLimit;
            controller.minMoveDistance = collider.minMoveDistance;
            probe.SetActive(true);

            try
            {
                void Place(Vector3 feet)
                {
                    controller.enabled = false;
                    probe.transform.position = feet + Vector3.up * .02f;
                    controller.enabled = true;
                    Physics.SyncTransforms();
                }

                bool Walk(Vector3 from, Vector3 to, float speed = 3.5f)
                {
                    Place(from);
                    return ContinueWalk(to, speed);
                }

                bool ContinueWalk(Vector3 to, float speed)
                {
                    Vector3 from = probe.transform.position;
                    from.y = to.y;
                    float length = Vector3.Distance(from, to);
                    int steps = Mathf.Max(1, Mathf.CeilToInt(length / (speed * .02f)));
                    Vector3 stride = (to - from) / steps;
                    for (int n = 0; n < steps; n++) controller.Move(stride + Vector3.down * .03f);
                    return Vector3.Distance(probe.transform.position, to) < .14f && controller.isGrounded;
                }

                bool Clearance(Vector3 point)
                {
                    Vector3 middle = point + controller.center + Vector3.up * .05f;
                    float axis = controller.height * .5f - controller.radius;
                    return !Physics.OverlapCapsule(middle + Vector3.down * axis, middle + Vector3.up * axis,
                        controller.radius, ~0, IgnoreTriggers).Any(c => c != controller);
                }

                int moves = 0;
                int diagonals = 0;
                int bypasses = 0;
                int fallChecks = 0;
                int arrows = 0;
                int cameraOrbits = 0;
                foreach (var tile in layout.tiles)
                {
                    Vector3 center = tile.worldCenter;
                    int id = tile.id;
                    Check(id == TileId(tile.row, tile.column) && layout.tiles[id - 1].floorSupport == tile.floorSupport &&
                          tile.zone == (DifficultyZone)((tile.row - 1) / 5) &&
                          center == new Vector3(148.5f + tile.column * 5, 58, 2351.5f - tile.row * 5), $"tile {id} indexing");
                    Check(tile.floorRenderer && tile.floorRenderer.GetComponent<Collider>() == null && tile.floorSupport &&
                          tile.floorSupport.bounds == tile.floorBounds && tile.floorBounds.size == new Vector3(5, .5f, 5), $"tile {id} references");
                    Check(Clearance(center) && FloorAt(center, tile.floorSupport), $"tile {id} center support");
                    if (tile.obstacle)
                    {
                        var closest = tile.ObstacleBounds.ClosestPoint(center + Vector3.up);
                        Check(Vector3.Distance(closest, center + Vector3.up) > 2.3f, $"tile {id} blade envelope");
                        var orbitOrigin = center + Vector3.up * 1.55f;
                        var orbitTarget = tile.ObstacleBounds.center;
                        orbitTarget.y = orbitOrigin.y;
                        Check(CameraOrbitClear(orbitOrigin, (orbitTarget - orbitOrigin).normalized, hit => hit == tile.obstacle),
                            $"tile {id} third-person orbit along pier");
                        cameraOrbits++;
                        Check(tile.walkableAreas.Length == 2 && tile.walkableAreas.All(area =>
                            Clearance(new Vector3(area.center.x, center.y, area.center.y))), $"tile {id} walkable rectangles");
                    }

                    if (tile.ArrowEligible)
                    {
                        arrows++;
                        Check(tile.column is 1 or Columns && tile.arrowAxis.sqrMagnitude == 1f, $"tile {id} arrow wall");
                        for (int offset = -10; offset <= 10; offset++)
                        {
                            var anchor = tile.arrowAnchor + Vector3.forward * (offset * .249f);
                            bool wall = Physics.Raycast(anchor, -tile.arrowAxis, out var wallHit, .1f, ~0, IgnoreTriggers) &&
                                        wallHit.collider.name is "West curtain" or "East curtain";
                            Check(wall && !Physics.Raycast(anchor, tile.arrowAxis, 4.96f, ~0, IgnoreTriggers),
                                $"tile {id} arrow start offset {offset}");
                        }
                    }

                    if (tile.column < Columns)
                    {
                        Check(Walk(center, center + Vector3.right * 5), $"tile {id} east walking");
                        Check(Walk(center + Vector3.right * 5, center, 8.4f), $"tile {id} west running");
                        moves += 2;
                    }
                    if (tile.row < Rows)
                    {
                        Check(Walk(center, center + Vector3.back * 5, 8.4f), $"tile {id} south running");
                        Check(Walk(center + Vector3.back * 5, center), $"tile {id} north walking");
                        moves += 2;
                    }

                    // A diagonal remains possible across each four-tile junction even when a pier
                    // occupies a corner. Check both directions where the straight segment is clear.
                    if (tile.column < Columns && tile.row < Rows)
                    {
                        Vector3 east = center + Vector3.right * 5;
                        Vector3 south = center + Vector3.back * 5;
                        bool fromUpperLeft = Walk(center, east + Vector3.back * 5);
                        bool fromUpperRight = Walk(east, south);
                        // The player can steer around a corner pier without losing diagonal connectivity.
                        var junction = (east + south) * .5f;
                        bool bypass = !fromUpperLeft && !fromUpperRight &&
                            Walk(center, junction + Vector3.left * 1.6f + Vector3.back * 1.3f) &&
                            ContinueWalk(east + Vector3.back * 5, 3.5f);
                        Check(fromUpperLeft || fromUpperRight || bypass, $"tile {id} diagonal junction");
                        if (bypass) bypasses++;
                        if (fromUpperLeft) diagonals++;
                        if (fromUpperRight) diagonals++;
                    }

                    tile.floorSupport.enabled = false;
                    try
                    {
                        Place(center);
                        float verticalSpeed = 0;
                        for (int n = 0; n < 70; n++)
                        {
                            verticalSpeed -= 20f * .02f;
                            controller.Move(Vector3.up * verticalSpeed * .02f);
                        }
                        Check(Mathf.Abs(probe.transform.position.y - layout.pit.min.y) < .12f && controller.isGrounded,
                            $"tile {id} unsupported fall to pit");
                        var neighbor = layout.tiles[tile.column < Columns ? id : id - 2];
                        Check(FloorAt(neighbor.worldCenter, neighbor.floorSupport), $"tile {id} neighboring support");
                        fallChecks++;
                    }
                    finally
                    {
                        tile.floorSupport.enabled = true;
                    }
                    Place(new Vector3(176, 90, 2299));
                }

                var obstructionCount = layout.tiles.Count(tile => tile.obstacle);
                Check(obstructionCount is >= 30 and <= 40 && arrows == 40, "obstruction and arrow counts");
                foreach (var slot in layout.respawnSlots)
                {
                    Check(Clearance(slot.position) && FloorAt(slot.position), $"{slot.name} checkpoint anchors");
                    Check(Walk(slot.position, slot.position + Vector3.back * 6f), $"{slot.name} checkpoint egress");
                }
                Check(Vector3.Distance(layout.respawnSlots[0].position, layout.respawnSlots[1].position) >
                      controller.radius * 2, "checkpoint slot separation");
                Check(Walk(layout.checkpoint.position, new Vector3(173.5f, 58, 2346.5f), 8.4f) &&
                      ContinueWalk(new Vector3(173.5f, 58, 2247.5f), 8.4f) &&
                      ContinueWalk(layout.exitBoundary.position, 8.4f), "full hall running");
                Check(Physics.Raycast(new Vector3(176, 59, 2297), Vector3.up, out var ceiling, 15, ~0, IgnoreTriggers) &&
                      ceiling.collider.name == "Ceiling slab" && Mathf.Abs(ceiling.point.y - 73f) < .01f, "ceiling underside");
                Check(Physics.Raycast(new Vector3(176, 60, 2297), Vector3.left, out var west, 26, ~0, IgnoreTriggers) &&
                      Physics.Raycast(new Vector3(176, 60, 2297), Vector3.right, out var eastWall, 26, ~0, IgnoreTriggers) &&
                      Mathf.Abs(eastWall.point.x - west.point.x - 50f) < .01f, "inner wall-to-wall distance");
                Check(Walk(layout.exitBoundary.position, layout.exitBoundary.position + Vector3.back * 6, 8.4f), "exit to merge");
                Check(Walk(layout.fork.position, layout.entryBoundary.position), "fork to entry");

                var legacySeals = level.GetRootGameObjects()
                    .SelectMany(go => go.GetComponentsInChildren<BoxCollider>())
                    .Where(box => box.name == TrapCorridorPortalAuthoringV3.SealName).ToArray();
                Check(layout.HasCastlePortals && layout.castlePortals.Distinct().Count() == 3 &&
                    layout.castlePortals.All(legacySeals.Contains),
                    "production binding references the three saved masonry portals");
                const float NorthSocket = TrapCorridorGeneratorV3.EntryZ;
                const float SouthSocket = TrapCorridorGeneratorV3.CourtyardZ;
                var door = new Vector3(50, 58, 2390.8f);
                var northTurn = new Vector3(50, 58, NorthSocket);
                var courtyard = new Vector3(50, 58, SouthSocket);
                Check(legacySeals.Length == 3 && legacySeals.All(seal => seal.enabled), "three enabled legacy seals");
                Check(!Walk(northTurn, new Vector3(105, 58, NorthSocket)), "keep wall closed in production");
                Check(!Walk(courtyard, new Vector3(140, 58, SouthSocket)), "courtyard wall closed in production");
                foreach (var seal in legacySeals) seal.enabled = false;
                Physics.SyncTransforms();
                try
                {
                    CheckPath(door, northTurn, layout.fork.position, layout.entryBoundary.position);
                    CheckPath(layout.fork.position, new Vector3(214.5f, 58, NorthSocket), new Vector3(214.5f, 58, 2353));
                    foreach (float x in new[] { 95.8f, 110f, 127f, 130f, 134f })
                    foreach (int side in new[] { -1, 1 })
                    {
                        var inside = new Vector3(x, 58, NorthSocket);
                        bool escaped = Walk(inside, inside + Vector3.forward * (side * 5f), 8.4f);
                        Check(!escaped && controller.isGrounded &&
                              Mathf.Abs(probe.transform.position.z - NorthSocket) < 3f,
                            $"east yard boundary at X={x} side={side} (ended {probe.transform.position})");
                    }
                    CheckPath(layout.exitBoundary.position, layout.merge.position, new Vector3(156, 58, 2240),
                        new Vector3(156, 58, SouthSocket), courtyard, new Vector3(50, 58, 2136), new Vector3(50, 58, 2080));
                    CheckPath(layout.merge.position, new Vector3(214.5f, 58, 2240), new Vector3(214.5f, 58, 2245));
                }
                finally
                {
                    foreach (var seal in legacySeals) seal.enabled = true;
                    Physics.SyncTransforms();
                }

                void CheckPath(params Vector3[] path)
                {
                    Place(path[0]);
                    for (int i = 1; i < path.Length; i++)
                        Check(ContinueWalk(path[i], 8.4f), $"continuous capsule {path[i - 1]} to {path[i]} (ended {probe.transform.position})");
                }
                foreach (var seal in layout.commissioningSeals)
                    Check(seal.enabled && seal.bounds.size.y >= 5f && seal.bounds.min.y == layout.interior.min.y,
                        $"closed production boundary {seal.name}");

                Place(new Vector3(176, 90, 2299));
                foreach (int z in new[] { 2251, 2297, 2347 })
                {
                    Check(CameraOrbitClear(new Vector3(151.8f, 59.55f, z), Vector3.left, hit => hit.name == "West curtain"),
                        $"west wall camera at Z={z}");
                    Check(CameraOrbitClear(new Vector3(200.2f, 59.55f, z), Vector3.right, hit => hit.name == "East curtain"),
                        $"east wall camera at Z={z}");
                    cameraOrbits += 2;
                }

                var jumpFrom = layout.tiles[46].worldCenter;
                Place(jumpFrom);
                float peak = 0f;
                float jump = Mathf.Sqrt(2 * 20f * 1.5f);
                for (int i = 0; i < 52; i++)
                {
                    controller.Move(Vector3.right * 8.4f * .02f + Vector3.up * jump * .02f);
                    jump -= 20f * .02f;
                    peak = Mathf.Max(peak, probe.transform.position.y - jumpFrom.y);
                }
                Check(peak > 1.4f && controller.isGrounded && probe.transform.position.x > jumpFrom.x + 8f, "sprint jump over seams and landing");

                Debug.Log($"TRAP02 physics: moves={moves} straight diagonals={diagonals} corner bypasses={bypasses} falls={fallChecks} " +
                          $"obstacles={obstructionCount} (wall piers={layout.tiles.Count(tile => tile.obstacle && tile.obstacle.name.EndsWith("wall pier"))}) " +
                          $"arrow slots={arrows} camera orbit samples={cameraOrbits} jump apex={peak:F3} m, capsule r={controller.radius} h={controller.height}");
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(probe);
            }

            foreach (string failure in failures) Debug.LogError("TRAP02 FAIL " + failure);
            if (failures.Count > 0) throw new InvalidOperationException($"{failures.Count} focused checks failed.");
            Debug.Log("TRAP02 PASS saved layout and CharacterController harness.");
        }

        private static bool CameraOrbitClear(Vector3 pivot, Vector3 direction, Func<Collider, bool> expected)
        {
            const float radius = .22f;
            if (!Physics.SphereCast(pivot, radius, direction, out var hit, 5, ~0, IgnoreTriggers) || !expected(hit.collider))
                return false;
            Vector3 lens = pivot + direction * Mathf.Max(.15f, hit.distance - .1f);
            return !Physics.CheckSphere(lens, radius, ~0, IgnoreTriggers);
        }

        private static bool FloorAt(Vector3 point, Collider expected = null) =>
            Physics.Raycast(point + Vector3.up * .2f, Vector3.down, out var hit, .4f, ~0, IgnoreTriggers) &&
            Mathf.Abs(hit.point.y - point.y) < .015f && (!expected || hit.collider == expected);
    }
}
