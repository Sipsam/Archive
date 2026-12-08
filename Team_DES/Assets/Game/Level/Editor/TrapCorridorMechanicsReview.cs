using System;
using System.Collections.Generic;
using System.Linq;
using TwinEdge.Audio;
using TwinEdge.Gameplay;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using static TwinEdge.Gameplay.CorridorTrapDefinition;
using static TwinEdge.Levels.TrapCorridorLayoutV3;
using Object = UnityEngine.Object;

namespace TwinEdge.Levels.Editor
{
    public static class TrapCorridorMechanicsReview
    {
        internal const string PlayerPath = "Assets/Game/Gameplay/Prefabs/V3NetworkPlayer.prefab";
        internal const string AssetsPath = "Assets/Game/Level/Data/TrapCorridorV3/TrapMechanicAssets.asset";
        internal static readonly CorridorTrapTarget[] Nobody = Array.Empty<CorridorTrapTarget>();
        internal static readonly CorridorTrapKind[] Kinds = (CorridorTrapKind[])Enum.GetValues(typeof(CorridorTrapKind));

        internal static TrapCorridorLayoutV3 OpenLayout()
        {
            var scene = EditorSceneManager.OpenScene(TrapCorridorGeneratorV3.ScenePath);
            var layout = scene.GetRootGameObjects().Select(root => root.GetComponent<TrapCorridorLayoutV3>()).Single(item => item);
            Physics.SyncTransforms();
            return layout;
        }

        internal static CharacterController Probe()
        {
            var source = AssetDatabase.LoadAssetAtPath<GameObject>(PlayerPath).GetComponent<CharacterController>();
            var obj = new GameObject("TRAP03 isolated character capsule");
            obj.SetActive(false);
            var probe = obj.AddComponent<CharacterController>();
            EditorUtility.CopySerialized(source, probe);
            obj.SetActive(true);
            Require(probe.height == 2 && Mathf.Abs(probe.radius - .45f) < .001f, "player capsule dimensions");
            return probe;
        }

        internal static void Place(CharacterController probe, Vector3 feet)
        {
            probe.enabled = false;
            probe.transform.position = feet + Vector3.up * .015f;
            probe.enabled = true;
            Physics.SyncTransforms();
        }

        internal static Vector3 Center(CharacterController probe) => probe.transform.TransformPoint(probe.center);
        internal static Tile ClearTile(TrapCorridorLayoutV3 layout) =>
            layout.tiles.First(t => !t.obstacle && t.row == 3 && t.column == 5);

        internal static void Require(bool condition, string label)
        {
            if (!condition) throw new InvalidOperationException($"TRAP03 FAIL {label}");
        }

        public static void BuildFocusedPeer()
        {
            var asset = AssetDatabase.LoadAssetAtPath<CorridorTrapAssets>(AssetsPath);
            Require(asset, "mechanics assets");
            var original = PlayerSettings.GetPreloadedAssets();
            try
            {
                PlayerSettings.SetPreloadedAssets(original.Append(asset).Distinct().ToArray());
                TwinEdge.Gameplay.Editor.GameplayFoundationSetup.BuildPlayer();
            }
            finally
            {
                PlayerSettings.SetPreloadedAssets(original);
            }
        }

        public static void ValidateSaved()
        {
            var layout = OpenLayout();
            var probe = Probe();
            try
            {
                Definitions(layout);
                FloorAttacks(layout, probe);
                Blades(layout, probe);
                Collapse(layout, probe);
                Arrows(layout, probe);
                ShockDirections(layout, probe);
                PresentationGeometry(layout);
                Reuse(layout, probe);
                Debug.Log("TRAP03 PASS saved-scene mechanic and resource checks");
            }
            finally
            {
                Object.DestroyImmediate(probe.gameObject);
            }
        }

        public static void ValidateDamage()
        {
            CorridorDamageStateChecks.Run();
            ValidateSaved();
            TrapCorridorSchedulingReview.ValidateSafety();
            DamageSafety(OpenLayout());
        }

        static void DamageSafety(TrapCorridorLayoutV3 layout)
        {
            var probe = Probe();
            try
            {
                var search = new CorridorTrapSafety(layout);
                var scheduler = new CorridorTrapScheduler(layout.tiles, 1, 1, 1, 0);
                var sites = new[] { ClearTile(layout), layout.tiles.First(tile => tile.obstacle) };
                foreach (var tile in sites)
                {
                    Place(probe, tile.worldCenter);
                    var target = new CorridorTrapTarget(0, 1, probe, Center(probe));
                    var diagonal = layout.tiles[TileId(tile.row + 1, tile.column + 1) - 1];
                    foreach (float scale in new[] { 1f, .85f, .70f })
                    {
                        search.Sample(target, probe.transform.position, 3.5f, scale);
                        float length = search.RouteDistanceForReview(diagonal.id, diagonal.worldCenter);
                        float straight = Vector3.Distance(tile.worldCenter, diagonal.worldCenter);
                        Require(float.IsFinite(length) && (tile.obstacle ? length > straight + .05f :
                            Mathf.Abs(length - straight) < .05f), "TRAP05 capsule diagonal or pier detour");
                        int failures = 0;
                        int successes = 0;
                        double firstSuccess = -1;
                        CorridorSafetyFailure reasons = 0;
                        for (int sample = 0; sample <= 30; sample++)
                        {
                            double warning = sample * .05;
                            if (search.Evaluate(scheduler, 0, tile.id - 1, warning) == 0)
                            {
                                failures++;
                                reasons |= search.Failure;
                            }
                            else
                            {
                                successes++;
                                if (firstSuccess < 0) firstSuccess = warning;
                            }
                        }
                        Require(successes > 0 && failures > 0, "TRAP05 safety timing window at actual ground speed");
                        Debug.Log($"TRAP05 SAFETY tile={tile.id} pier={tile.obstacle != null} scale={scale:F2} " +
                            $"pass={successes} fail={failures} firstLead={firstSuccess:F2} reasons={reasons} " +
                            $"diagonalDistance={length:F4} walkSeconds={length / (3.5f * scale):F4}");
                    }
                }
            }
            finally { Object.DestroyImmediate(probe.gameObject); }
        }

        static void Definitions(TrapCorridorLayoutV3 layout)
        {
            double[] warningStart = { .8, 1, .8, 1, 1, .9, .9 };
            double[] warningEnd = { .5, .7, .5, .7, .9, .6, .6 };
            double[] duration = { .8, 1.8, 1, .5, 2, .5, 1.5 };
            double[] restStart = { 2, 3, 2.5, 3, 3, 2.5, 2.5 };
            double[] restEnd = { 1, 1.5, 1.5, 2, 2.5, 1.5, 1.5 };
            Require(layout.tiles.Length == 200 && layout.tiles.Count(tile => tile.ArrowEligible) == 40 &&
                layout.tiles.All(t => t.floorSupport && t.floorRenderer && t.floorSupport.enabled &&
                                      t.floorSupport.bounds.size == new Vector3(5, .5f, 5)), "saved tile references");
            Require(layout.commissioningSeals.All(seal => seal.enabled && seal.gameObject.activeInHierarchy), "closed commissioning seals");
            var catalog = Resources.Load<AudioCueCatalog>("CoreAudioCues");
            foreach (var kind in Kinds)
            {
                int i = (int)kind;
                var d = For(kind);
                foreach (DifficultyZone zone in Enum.GetValues(typeof(DifficultyZone)))
                {
                    double progress = (int)zone / 3d;
                    Require(Math.Abs(d.WarningSeconds(zone) - (warningStart[i] + (warningEnd[i] - warningStart[i]) * progress)) < .00001 &&
                            Math.Abs(d.RestSeconds(zone) - (restStart[i] + (restEnd[i] - restStart[i]) * progress)) < .00001 &&
                            d.ActiveSeconds == duration[i], $"timing {kind}/{zone}");
                }
                foreach (bool active in new[] { false, true })
                {
                    var cueId = (AudioCueId)((int)AudioCueId.CorridorSpikeWarning + i * 2 + (active ? 1 : 0));
                    var cue = catalog.cues.Single(c => c.id == cueId);
                    Require(cue.clip && cue.spatialBlend == 1 && cue.output.name == "Gameplay SFX", $"audio {cueId}");
                }
            }
            foreach (var tile in layout.tiles)
                Require(Math.Abs(Kinds.Sum(kind => Weight(kind, tile)) - 100) < .00001, $"weight sum {tile.id}");
            var asset = AssetDatabase.LoadAssetAtPath<CorridorTrapAssets>(AssetsPath);
            Require(asset && asset.spikes && asset.fire && asset.arrow && asset.fallingRock &&
                    asset.stone && asset.iron && asset.accent, "team models and shared materials");
            Require(asset.fire.GetComponentInChildren<ParticleSystem>(true) && asset.spikes.transform.Find("SpikeLift"),
                "source fire particle and spike lift");
            Debug.Log("TRAP03 PASS L0 layout, assets, cues, approved timing and weights");
        }

        static CorridorTrapActivation Activate(CorridorTrapMechanics mechanics, CorridorTrapKind kind, Tile tile,
            double warn = 0, uint revision = 1, uint seed = 91)
        {
            var activation = new CorridorTrapActivation(kind, tile, 4, 7, revision, warn, seed);
            Require(mechanics.TryActivate(activation), $"activation {kind} tile={tile.id}");
            return activation;
        }

        static CorridorTrapTarget Sample(CharacterController probe, int life = 1) => new(1, life, probe, Center(probe));
        static void Tick(CorridorTrapMechanics mechanics, double time, CharacterController probe) =>
            mechanics.Tick(time, new[] { Sample(probe) });

        static void FloorAttacks(TrapCorridorLayoutV3 layout, CharacterController probe)
        {
            foreach (var kind in new[] { CorridorTrapKind.Spike, CorridorTrapKind.Flame, CorridorTrapKind.Falling })
            foreach (int row in new[] { 3, 18 })
            {
                var tile = layout.tiles.First(t => t.row == row && !t.obstacle && t.column is > 2 and < 9);
                using var mechanics = new CorridorTrapMechanics(layout, true, 4, 7);
                var contacts = new List<CorridorTrapEvent>();
                mechanics.Detected += contacts.Add;
                var activation = Activate(mechanics, kind, tile);
                Place(probe, tile.worldCenter);
                Tick(mechanics, activation.WarningStart, probe);
                Tick(mechanics, activation.ActiveStart - .00001, probe);
                Require(contacts.Count == 0, $"{kind} warning no contact");
                Tick(mechanics, activation.ActiveStart, probe);
                Require(contacts.Count == 1 && contacts[0].Slot == 1 && contacts[0].Life == 1 &&
                    contacts[0].Activation.Revision == 1 && contacts[0].Time == activation.ActiveStart, $"{kind} active contact identity");
                // Move a real CharacterController to sample the full 5 m footprint and
                // an adjacent clear space beyond capsule reach of the boundary.
                probe.Move(new Vector3(-2.2f, 0, 2.2f));
                Tick(mechanics, activation.ActiveStart + .02, probe);
                Require(contacts.Count == 2, $"{kind} far tile corner");
                Place(probe, tile.worldCenter);
                probe.Move(Vector3.forward * 3.25f);
                Require(probe.transform.position.z > tile.floorBounds.max.z + probe.radius, $"{kind} crossed north boundary");
                Tick(mechanics, activation.ActiveStart + .04, probe);
                Require(contacts.Count == 2, $"{kind} adjacent tile");
                Place(probe, tile.worldCenter);
                probe.Move(Vector3.up * .30f);
                Tick(mechanics, activation.ActiveStart + .06, probe);
                Require(contacts.Count == 3, $"{kind} low airborne contact");
                probe.Move(Vector3.up * 1.20f);
                Tick(mechanics, activation.ActiveStart + .08, probe);
                bool canJump = kind == CorridorTrapKind.Spike;
                Require(contacts.Count == (canJump ? 3 : 4), $"{kind} capsule at jump apex");
                probe.Move(Vector3.down);
                Tick(mechanics, activation.ActiveStart + .10, probe);
                Require(contacts.Count == (canJump ? 4 : 5), $"{kind} descending contact");
                int count = contacts.Count;
                Tick(mechanics, activation.ActiveEnd, probe);
                Require(contacts.Count == count, $"{kind} exclusive end");
                mechanics.Tick(activation.RestEnd, Nobody);
                Require(!mechanics.TryActivate(activation), $"{kind} stale revision rejected");
                Activate(mechanics, kind, tile, activation.RestEnd, 2);
                Debug.Log($"TRAP03 PASS {kind}/{tile.zone} active={activation.ActiveEnd - activation.ActiveStart:F2}s full footprint and capsule phases");
            }
        }

        static void Blades(TrapCorridorLayoutV3 layout, CharacterController probe)
        {
            var tile = ClearTile(layout);
            int signs = 0;
            foreach (double step in new[] { .02, 1d / 30, .31 })
            for (uint seed = 1; seed <= 8; seed++)
            {
                using var mechanics = new CorridorTrapMechanics(layout, true, 4, 7);
                var contacts = new List<CorridorTrapEvent>();
                mechanics.Detected += contacts.Add;
                var activation = Activate(mechanics, CorridorTrapKind.Blade, tile, seed: seed);
                signs |= activation.BladeDirection > 0 ? 1 : 2;
                Place(probe, tile.worldCenter + Vector3.right * 2.1f);
                Tick(mechanics, activation.ActiveStart - .01, probe);
                Tick(mechanics, activation.ActiveStart, probe);
                Require(contacts.Count == 0, "blade between knives");
                for (double t = step; t < .7; t += step) Tick(mechanics, activation.ActiveStart + t, probe);
                Require(contacts.Count > 0, $"blade continuous sweep dt={step:F3}");
                int count = contacts.Count;
                Place(probe, tile.worldCenter + Vector3.right * 2 + Vector3.up * 1.5f);
                Tick(mechanics, activation.ActiveStart + .8, probe);
                Tick(mechanics, activation.ActiveStart + .9, probe);
                Require(contacts.Count == count, "blade above attack height");
                Place(probe, tile.worldCenter + new Vector3(2.4f, 0, 2.4f));
                Tick(mechanics, activation.ActiveStart + 1, probe);
                Tick(mechanics, activation.ActiveStart + 1.3, probe);
                Tick(mechanics, activation.ActiveEnd, probe);
                Require(contacts.Count == count, "blade safe corner and termination");
            }
            Require(signs == 3 && BladeRadius == 2.3f && BladeSpeed == 180, "blade radius/both directions");
            Require(layout.tiles.Where(t => t.obstacle).All(t => Vector3.Distance(t.worldCenter + Vector3.up,
                t.obstacle.bounds.ClosestPoint(t.worldCenter + Vector3.up)) > BladeRadius),
                "saved structure clearance from blade tips");
            Debug.Log("TRAP03 PASS blade 20 ms/30 Hz/310 ms sweep, capsule height and safe corner, both rotations");
        }

        static void Collapse(TrapCorridorLayoutV3 layout, CharacterController probe)
        {
            var tile = ClearTile(layout);
            var peer = layout.tiles[tile.id];
            var safe = layout.tiles[tile.id - 2];
            using var mechanics = new CorridorTrapMechanics(layout, true, 4, 7);
            var contacts = new List<CorridorTrapEvent>();
            mechanics.Detected += contacts.Add;
            var activation = Activate(mechanics, CorridorTrapKind.Collapse, tile);
            var second = Activate(mechanics, CorridorTrapKind.Collapse, peer, .4);
            Place(probe, tile.worldCenter - Vector3.right * 2.7f);
            Tick(mechanics, activation.ActiveStart - .001, probe);
            Require(tile.floorSupport.enabled && tile.floorRenderer.enabled, "collapse warning retains support");
            Tick(mechanics, activation.ActiveStart, probe);
            Require(!tile.floorSupport.enabled && !tile.floorRenderer.enabled && peer.floorSupport.enabled && safe.floorSupport.enabled,
                "collapse removes one saved tile");
            var dt = .02f;
            float vertical = 0;
            for (int n = 1; n <= 90; n++)
            {
                vertical -= 20 * dt;
                probe.Move(new Vector3(n < 42 ? 4 * dt : 0, vertical * dt, 0));
                Tick(mechanics, activation.ActiveStart + n * dt, probe);
                if (probe.isGrounded) vertical = 0;
            }
            Require(probe.transform.position.y < 49.1f && contacts.Count == 1 &&
                contacts[0].EventKind == CorridorTrapEventKind.FallRecovery, "walk falls to 9 m pit and emits one recovery event");
            Require(!peer.floorSupport.enabled && !mechanics.IsTileRecoverySupport(tile.floorSupport) &&
                mechanics.IsTileRecoverySupport(safe.floorSupport), "independent collapse and recovery support classification");
            Tick(mechanics, activation.ActiveEnd, probe);
            Require(!tile.floorSupport.enabled && mechanics.TryGetPhase(tile.id, out var phase) &&
                    phase == CorridorTrapPhase.Restoring, "restoration waits for pit occupant");
            var previous = Center(probe);
            Place(probe, tile.worldCenter + Vector3.up * 1.5f);
            mechanics.Tick(activation.ActiveEnd + .02, new[] { new CorridorTrapTarget(1, 1, probe, previous) });
            Require(!tile.floorSupport.enabled, "restore waits for previous-to-current capsule crossing");
            Place(probe, safe.worldCenter);
            mechanics.Tick(activation.ActiveEnd + .04, new[] { Sample(probe, 2) });
            Require(tile.floorSupport.enabled && tile.floorRenderer.enabled && !peer.floorSupport.enabled, "restore after test recovery");
            mechanics.Tick(second.RestEnd, Nobody);
            Activate(mechanics, CorridorTrapKind.Collapse, tile, second.RestEnd, 2);
            mechanics.Tick(second.RestEnd + 1.1, Nobody);
            Require(!tile.floorSupport.enabled, "repeat collapse");
            mechanics.Dispose();
            Require(tile.floorSupport.enabled && peer.floorSupport.enabled && tile.floorRenderer.enabled, "cleanup restores all supports");
            Debug.Log("TRAP03 PASS real support removal, walking fall, recovery ordering and independent restore");
        }

        static void Arrows(TrapCorridorLayoutV3 layout, CharacterController probe)
        {
            Place(probe, ClearTile(layout).worldCenter);
            foreach (var tile in layout.tiles.Where(t => t.ArrowEligible))
            {
                using var mechanics = new CorridorTrapMechanics(layout, true, 4, 7);
                var shots = new List<CorridorProjectile>();
                mechanics.ProjectileChanged += shots.Add;
                var activation = Activate(mechanics, CorridorTrapKind.Arrow, tile);
                mechanics.Tick(activation.ActiveStart - .001, Nobody);
                Require(shots.Count == 0, $"arrow warning {tile.id}");
                mechanics.Tick(activation.ActiveStart, Nobody);
                Require(shots.Count == 1 && shots[0].Origin == tile.arrowAnchor && shots[0].Direction == tile.arrowAxis &&
                    Mathf.Abs(shots[0].Origin.y - tile.worldCenter.y - 1.15f) < .001f,
                    $"arrow center start {tile.id}, source={tile.arrowAnchor:F4}, edges={string.Join(", ", shots.Select(p => $"{p.Origin:F4}/{p.EndReason}"))}");
                mechanics.Tick(activation.ActiveStart + .24, Nobody);
                Require(shots.Count == 1 && mechanics.TryGetProjectile(shots[0].Id, out var flying) &&
                    Mathf.Abs(Vector3.Distance(flying.Position, flying.Origin) - 4.8f) < .001f, $"arrow 20 m/s {tile.id}");
                mechanics.Tick(activation.ActiveStart + .25, Nobody);
                mechanics.Tick(activation.ActiveStart + .50, Nobody);
                var launches = shots.Where(s => s.EndReason == CorridorProjectileEnd.Flying).ToArray();
                Require(launches.Length == 3 && launches.All(s => s.Start == activation.ActiveStart + s.Shot * ArrowInterval &&
                    Mathf.Abs(s.Origin.z - tile.worldCenter.z) <= 2.5f &&
                    !Physics.CheckSphere(s.Origin, ArrowRadius, ~0, QueryTriggerInteraction.Ignore)),
                    $"all origin clearances and intervals {tile.id}");
                mechanics.Tick(activation.ActiveEnd, Nobody);
                Require(launches.Any(s => mechanics.TryGetProjectile(s.Id, out var state) &&
                    Mathf.Abs(state.Position.x - tile.worldCenter.x) > 5), $"arrow crosses tile and persists {tile.id}");
                mechanics.Tick(activation.ActiveStart + ArrowLifetime + 1, Nobody);
                Require(shots.Any(p => p.EndReason == CorridorProjectileEnd.World && p.ApprovedImpact.HasValue),
                    $"arrow terminates on corridor solid {tile.id}");
            }

            var eligible = layout.tiles.First(t => t.row == 3 && t.column == 1);
            using (var mechanics = new CorridorTrapMechanics(layout, true, 4, 7))
            {
                var events = new List<CorridorTrapEvent>();
                var ends = new List<CorridorProjectile>();
                mechanics.Detected += events.Add;
                mechanics.ProjectileChanged += ends.Add;
                var activation = Activate(mechanics, CorridorTrapKind.Arrow, eligible);
                var wrongTile = layout.tiles.First(t => t.obstacle && !t.ArrowEligible);
                Require(!mechanics.TryActivate(new CorridorTrapActivation(CorridorTrapKind.Arrow, wrongTile, 4, 7, 1, 0, 0)),
                    "pillar alone rejects arrow activation");
                Place(probe, eligible.arrowAnchor + Vector3.right * 7.5f - Vector3.up * 1.15f + Vector3.forward * 1.3f);
                Tick(mechanics, activation.ActiveStart, probe);
                var old = Center(probe);
                probe.Move(Vector3.back * 2.6f);
                mechanics.Tick(activation.ActiveStart + .74, new[] { new CorridorTrapTarget(1, 1, probe, old) });
                var first = ends.Single(p => p.Shot == 0 && p.EndReason == CorridorProjectileEnd.Player);
                Require(events.Any(hit => hit.ProjectileId == first.Id && hit.Time < activation.ActiveStart + .5) &&
                        !mechanics.TryGetProjectile(first.Id, out _), "low-frame relative sweep detects and removes arrow");
            }

            var obstructed = layout.tiles.Where(t => t.ArrowEligible).SelectMany(tile => Enumerable.Range(1, 40)
                .Select(seed => (tile, activation: new CorridorTrapActivation(CorridorTrapKind.Arrow, tile, 4, 7, 1, 0, (uint)seed))))
                .First(pair => Physics.SphereCast(pair.activation.ArrowOrigin(pair.tile, 1), ArrowRadius, pair.tile.arrowAxis,
                    out var hit, 50, ~0, QueryTriggerInteraction.Ignore) &&
                    layout.tiles.Any(t => t.obstacle == hit.collider));
            using (var mechanics = new CorridorTrapMechanics(layout, true, 4, 7))
            {
                var edges = new List<CorridorProjectile>();
                mechanics.ProjectileChanged += edges.Add;
                Activate(mechanics, CorridorTrapKind.Arrow, obstructed.tile, seed: obstructed.activation.Seed);
                mechanics.Tick(3.5, Nobody);
                var hit = edges.Single(p => p.Shot == 1 && p.EndReason == CorridorProjectileEnd.World);
                Require(Vector3.Distance(hit.Position, hit.Origin) < 49, "seeded shot stops at saved pillar or pier");
                Debug.Log($"TRAP03 shaft blocker: tile={obstructed.tile.id}, shot=1, distance={Vector3.Distance(hit.Position, hit.Origin):F3}m");
            }
            ArrowZFixture(probe);
            Debug.Log("TRAP03 PASS 40 saved X anchors, ordered shots and swept Player/world impact, separate Z fixture");
        }

        static void ArrowZFixture(CharacterController probe)
        {
            var root = new GameObject("TRAP03 unsaved Z-axis wall and safety fixture");
            try
            {
                var layout = root.AddComponent<TrapCorridorLayoutV3>();
                var center = new Vector3(20, 500, 20);
                var tile = new Tile
                {
                    id = 1, worldCenter = center, arrowAnchor = center + new Vector3(0, 1.15f, -2.47f),
                    arrowAxis = Vector3.forward, arrowHalfSpan = 2.5f, wallAdjacency = ArrowWall.West
                };
                layout.tiles = new[] { tile };
                layout.interior = new Bounds(center + new Vector3(0, 4, 0), new Vector3(5, 8, 5));
                layout.entrySafeZone = new Bounds(center + new Vector3(0, 4, 4), new Vector3(5, 8, 3));
                layout.exitSafeZone = layout.interior;
                var wall = new GameObject("Z emitter wall").AddComponent<BoxCollider>();
                wall.transform.SetParent(root.transform);
                wall.transform.position = center + Vector3.back * 2.75f + Vector3.up * 2;
                wall.size = new Vector3(5, 4, .5f);
                using var mechanics = new CorridorTrapMechanics(layout, true, 4, 7);
                var shots = new List<CorridorProjectile>();
                mechanics.ProjectileChanged += shots.Add;
                var activation = Activate(mechanics, CorridorTrapKind.Arrow, tile);
                Place(probe, center + Vector3.right * 1.4f);
                Tick(mechanics, activation.ActiveStart, probe);
                Tick(mechanics, activation.ActiveStart + .25, probe);
                Require(mechanics.TryGetProjectile(shots[0].Id, out var arrow) && arrow.Position.z > center.z + 2.5f &&
                    arrow.Position.x == center.x, "Z shot enters safety space, lateral evade");
                mechanics.Tick(activation.ActiveStart + 1.2, Nobody);
                Require(shots.Where(p => p.EndReason == CorridorProjectileEnd.Flying).All(p =>
                        p.Origin.z == tile.arrowAnchor.z && Mathf.Abs(p.Origin.x - center.x) <= tile.arrowHalfSpan) &&
                    shots.Count(p => p.EndReason == CorridorProjectileEnd.Boundary) == 3, "Z lateral samples and boundary expiry");
            }
            finally
            {
                Object.DestroyImmediate(root);
            }
        }

        static void ShockDirections(TrapCorridorLayoutV3 layout, CharacterController probe)
        {
            var tile = ClearTile(layout);
            var directions = new HashSet<Vector3>();
            for (uint seed = 0; seed < 128; seed++)
                directions.Add(new CorridorTrapActivation(CorridorTrapKind.Shock, tile, 4, 7, 1, 0, seed).ShockDirection);
            Require(directions.Count == 8 && directions.All(v => v.magnitude == 1 || Mathf.Abs(v.magnitude - Mathf.Sqrt(2)) < .0001),
                "shock selects exactly eight axes");
            using var mechanics = new CorridorTrapMechanics(layout, true, 4, 7);
            var events = new List<CorridorTrapEvent>();
            mechanics.Detected += events.Add;
            var activation = Activate(mechanics, CorridorTrapKind.Shock, tile);
            Place(probe, tile.worldCenter);
            Tick(mechanics, activation.ActiveStart - .001, probe);
            Tick(mechanics, activation.ActiveStart, probe);
            Tick(mechanics, activation.ActiveStart + .349, probe);
            Require(events.Count == 1, "shock repeat gated under .35s");
            Tick(mechanics, activation.ActiveStart + .351, probe);
            Require(events.Count == 2 && events.All(e => e.EventKind == CorridorTrapEventKind.Shock &&
                e.ShockDisplacement == activation.ShockDirection * 5), "shock typed event and repeat");
            Debug.Log("TRAP03 PASS eight seeded shock directions and per-life .35s repeat");
        }

        static void PresentationGeometry(TrapCorridorLayoutV3 layout)
        {
            var asset = AssetDatabase.LoadAssetAtPath<CorridorTrapAssets>(AssetsPath);
            using var views = new CorridorTrapPresentation(layout.transform, asset, false, () => 0);
            var root = layout.transform.Find("Corridor trap presentation");
            foreach (int row in new[] { 3, 18 })
            {
                var tile = layout.tiles[TileId(row, 5) - 1];
                using var mechanics = new CorridorTrapMechanics(layout, true, 4, 7, views);
                var activation = Activate(mechanics, CorridorTrapKind.Falling, tile);
                mechanics.Tick(activation.WarningStart, Nobody);
                var falling = root.GetComponentsInChildren<Renderer>().Single(r => r.name == "Falling team rock");
                Require(Mathf.Abs(falling.bounds.max.y - layout.interior.max.y) < .001f &&
                    root.GetComponentsInChildren<BoxCollider>().All(c => !c.enabled), $"fall from ceiling without attack {tile.zone}");
                mechanics.Tick(activation.ActiveStart - .03, Nobody);
                Require(falling.bounds.min.y > tile.worldCenter.y, $"fall approach before contact {tile.zone}");
                mechanics.Tick(activation.ActiveStart, Nobody);
                Require(Mathf.Abs(falling.bounds.min.y - tile.worldCenter.y) < .001f &&
                    root.GetComponentsInChildren<BoxCollider>().Single(c => c.enabled).size == new Vector3(5, FallingHeight, 5),
                    $"fall visible impact and attack coincide {tile.zone}");
                mechanics.Tick(activation.ActiveStart + .1, Nobody);
                Require(!falling.gameObject.activeInHierarchy, $"fall rock returned after impact {tile.zone}");
            }

            using var blade = new CorridorTrapMechanics(layout, true, 4, 7, views);
            var state = Activate(blade, CorridorTrapKind.Blade, ClearTile(layout));
            blade.Tick(state.ActiveStart + .31, Nobody);
            Physics.SyncTransforms();
            var shapes = root.GetComponentsInChildren<BoxCollider>();
            var irons = root.GetComponentsInChildren<MeshRenderer>().Where(r => r.name == "Iron blade").ToArray();
            Require(shapes.Length == 2 && irons.Length == 2 && irons.All(r => shapes.Any(c =>
                (c.bounds.center - r.bounds.center).sqrMagnitude < .000001f &&
                (c.bounds.size - r.bounds.size).sqrMagnitude < .000001f)) && shapes.All(c =>
                Mathf.Abs(new Vector2(c.size.x * .5f, c.size.z).magnitude - BladeRadius) < .001f),
                "visible twin blades agree with actual trigger bounds");
            blade.Tick(state.ActiveEnd, Nobody);
            Require(shapes.All(c => !c.gameObject.activeInHierarchy), "twin blade volumes returned to pool");
            var arrowTile = layout.tiles[TileId(3, 1) - 1];
            var arrow = Activate(blade, CorridorTrapKind.Arrow, arrowTile, state.ActiveEnd);
            blade.Tick(arrow.ActiveStart + .24, Nobody);
            var projectile = root.GetComponentsInChildren<MeshRenderer>().Single(r => r.name == "Team arrow");
            Require(projectile.bounds.size.x > projectile.bounds.size.y * 4 &&
                projectile.bounds.size.x > projectile.bounds.size.z * 4, "team arrow mesh aligned to horizontal sweep");
            Debug.Log("TRAP03 PASS early/final rock impact timing, twin-blade geometry and arrow flight alignment");
        }

        static void Reuse(TrapCorridorLayoutV3 layout, CharacterController probe)
        {
            var tile = ClearTile(layout);
            var asset = AssetDatabase.LoadAssetAtPath<CorridorTrapAssets>(AssetsPath);
            using var views = new CorridorTrapPresentation(layout.transform, asset, false, () => 0);
            using var mechanics = new CorridorTrapMechanics(layout, true, 4, 7, views);
            string highWater = null;
            var root = layout.transform.Find("Corridor trap presentation");
            for (uint revision = 1; revision <= 8; revision++)
            {
                double time = revision * 10;
                foreach (var kind in Kinds)
                {
                    var selected = kind == CorridorTrapKind.Arrow ? layout.tiles[20] : layout.tiles[tile.id + (int)kind - 1];
                    Activate(mechanics, kind, selected, time, revision);
                }
                mechanics.Tick(time + .25, Nobody);
                mechanics.Tick(time + 1.15, Nobody);
                Require(root.GetComponentsInChildren<Renderer>().All(r => r.sharedMaterial) &&
                    root.GetComponentsInChildren<MeshFilter>().All(f => f.sharedMesh), "shared model/material references");
                Require(root.GetComponentsInChildren<Renderer>().Any(r => r.name == "Flame core") &&
                    root.GetComponentsInChildren<Renderer>().Any(r => r.name == "Red tile edge") &&
                    root.GetComponentsInChildren<Renderer>().All(r => r.name != "Hot ember" && r.name != "Stone dust"),
                    "zero-effects core shapes and red hazard markers");
                if (revision == 1)
                {
                    Place(probe, tile.worldCenter);
                    var targets = new[] { Sample(probe) };
                    Debug.Log($"TRAP03 active presentation: objects={root.GetComponentsInChildren<Transform>().Length} " +
                        $"renderers={root.GetComponentsInChildren<Renderer>().Length} " +
                        $"colliders={root.GetComponentsInChildren<Collider>().Length} arrows={mechanics.ProjectileCount}");
                    Measure("seven active, one capsule", i => mechanics.Tick(time + 1.16 + i * .00002, targets));
                }
                mechanics.Tick(time + 7, Nobody);
                var filters = root.GetComponentsInChildren<MeshFilter>(true);
                string footprint = $"objects={root.GetComponentsInChildren<Transform>(true).Length} " +
                    $"renderers={root.GetComponentsInChildren<Renderer>(true).Length} " +
                    $"colliders={root.GetComponentsInChildren<Collider>(true).Length} " +
                    $"meshes={filters.Select(f => f.sharedMesh).Distinct().Count()} " +
                    $"materials={root.GetComponentsInChildren<Renderer>(true).Select(r => r.sharedMaterial).Distinct().Count()}";
                highWater ??= footprint;
                Require(highWater == footprint && mechanics.OccupiedCount == 0 && mechanics.ProjectileCount == 0 &&
                    root.GetComponentsInChildren<Renderer>().Length == 0 &&
                    root.GetComponentsInChildren<Collider>().Length == 0, "bounded resources after release");
            }
            Measure("inactive", i => mechanics.Tick(90 + i * .00002, Nobody));
            Debug.Log("TRAP03 PASS eight concurrent activation rounds, pooled high-water " + highWater);
        }

        static void Measure(string label, Action<int> tick)
        {
            const int count = 512;
            for (int i = 0; i < 32; i++) tick(i);
            long before = GC.GetAllocatedBytesForCurrentThread();
            long start = System.Diagnostics.Stopwatch.GetTimestamp();
            for (int i = 32; i < 32 + count; i++) tick(i);
            long elapsed = System.Diagnostics.Stopwatch.GetTimestamp() - start;
            long allocated = GC.GetAllocatedBytesForCurrentThread() - before;
            double micros = elapsed * 1_000_000d / System.Diagnostics.Stopwatch.Frequency / count;
            Debug.Log($"TRAP03 isolated Tick observation: {label}, {count} calls, {micros:F2} us/call, {allocated} B total managed allocation");
        }
    }
}
