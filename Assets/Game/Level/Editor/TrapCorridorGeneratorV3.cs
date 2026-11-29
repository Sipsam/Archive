using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using static TwinEdge.Levels.TrapCorridorLayoutV3;

namespace TwinEdge.Levels.Editor
{
    public static class TrapCorridorGeneratorV3
    {
        internal const string ScenePath = "Assets/Game/Level/Scenes/LevelBlockoutV3.unity";
        internal const string RootName = "Trap Corridor V3 (isolated)";
        private const string AssetFolder = "Assets/Game/Level/Data/TrapCorridorV3";
        private const float West = 151, East = 201, North = 2352, South = 2246;
        internal const float Floor = 58;
        private const float Ceiling = 73, PitFloor = 49;
        private const float OpeningHalfWidth = 3;
        private const float Axis = (West + East) / 2;
        internal const float EntryZ = 2363, CourtyardZ = 2170;
        internal const float EntryGalleryStartX = 130, GalleryHalfWidth = 3;
        private const float ExitZ = 2240, GalleryX = 156;
        private static readonly string[] FinishNames = { "Ashlar", "PaleAshlar", "WeatheredAshlar", "DarkAshlar" };

        [MenuItem("Tools/Twin Edge/V3 Fortress/Regenerate Isolated Trap Corridor")]
        private static void RegenerateOpenScene()
        {
            var scene = SceneManager.GetSceneByPath(ScenePath);
            if (EditorApplication.isPlayingOrWillChangePlaymode || !scene.isLoaded)
                throw new InvalidOperationException("Open LevelBlockoutV3 in Edit mode.");
            Regenerate(scene);
        }

        public static void GenerateAndSave()
        {
            var scene = EditorSceneManager.OpenScene(ScenePath);
            Regenerate(scene);
            if (!EditorSceneManager.SaveScene(scene))
                throw new InvalidOperationException("Saving the generated layout failed.");
        }

        private static void Regenerate(Scene scene)
        {
            var existing = scene.GetRootGameObjects().SingleOrDefault(root => root.name == RootName);
            var generator = new Builder();
            var root = new GameObject(RootName);
            SceneManager.MoveGameObjectToScene(root, scene);
            Undo.IncrementCurrentGroup();
            int group = Undo.GetCurrentGroup();
            Undo.SetCurrentGroupName("Regenerate isolated trap corridor");
            try
            {
                var layout = root.AddComponent<TrapCorridorLayoutV3>();
                generator.Build(layout);
                Undo.RegisterCreatedObjectUndo(root, "Generate trap corridor");
                foreach (var section in scene.GetRootGameObjects().SelectMany(go => go.GetComponentsInChildren<FortressSectionV3>()))
                    if (section.generated) TrapCorridorPortalAuthoringV3.AddSockets(section.generated.transform, section.part, true);
                TrapCorridorPortalAuthoringV3.BindSavedSockets(layout);
                if (!layout.HasCastlePortals) throw new InvalidOperationException("Expected three Castle Return sockets.");
                if (existing) Undo.DestroyObjectImmediate(existing);
                Undo.CollapseUndoOperations(group);
                EditorSceneManager.MarkSceneDirty(scene);
            }
            catch
            {
                Undo.RevertAllDownToGroup(group);
                if (root) UnityEngine.Object.DestroyImmediate(root);
                throw;
            }
        }

        private sealed class Builder
        {
            private readonly Material wall = V3WorldMaterials.Wall;
            private readonly Material masonry = V3WorldMaterials.StairMasonry;
            private readonly Material iron = AssetDatabase.LoadAssetAtPath<Material>(
                "Assets/07_Revised_Gimmick_Models/Materials/WroughtIronGrille.mat");
            private readonly Material rock = V3WorldMaterials.UndergroundStone;
            private readonly Material floor = V3WorldMaterials.Floor;
            private readonly Material[] stone;
            private readonly Material ember;
            private readonly Mesh tileMesh;
            private readonly Mesh arch;
            private readonly Mesh foundation;

            public Builder()
            {
                Directory.CreateDirectory(AssetFolder);
                AssetDatabase.Refresh();
                float[] tints = { .78f, .98f, .87f, .65f };
                stone = FinishNames.Select((name, index) =>
                    MaterialAsset(name, new Material(floor), tints[index])).ToArray();
                var lit = new Material(Shader.Find("Universal Render Pipeline/Lit"));
                lit.globalIlluminationFlags = MaterialGlobalIlluminationFlags.BakedEmissive;
                lit.SetColor("_BaseColor", new Color(.76f, .19f, .045f));
                lit.SetColor("_EmissionColor", new Color(1f, .27f, .05f) * 1.2f);
                ember = MaterialAsset("SconceEmber", lit, 1f, material => BaseShaderGUI.SetMaterialKeywords(material));
                tileMesh = MeshAsset("BeveledTile", BeveledTile);
                arch = MeshAsset("VaultRib", VaultRib);
                foundation = MeshAsset("BatteredPlinth", BatteredPlinth);
                AssetDatabase.SaveAssets();
            }

            public void Build(TrapCorridorLayoutV3 layout)
            {
                var root = layout.transform;
                var structure = Group(root, "Masonry");
                var floorGroup = Group(root, "Independent floor tiles");
                var obstacles = Group(root, "Foundation-to-vault piers");
                var approaches = Group(root, "Sealed commissioning galleries");
                var markers = Group(root, "Future route anchors");
                var seals = new List<BoxCollider>();

                layout.interior = Volume(West, East, Floor, Ceiling, South, North);
                layout.pit = Volume(West, East, PitFloor, Floor, South + 3, North - 3);
                layout.entrySafeZone = Volume(West, East, Floor, Ceiling, North - 3, North);
                layout.exitSafeZone = Volume(West, East, Floor, Ceiling, South, South + 3);
                layout.sewerReservation = Volume(211, 218, Floor, Floor + 7, South, North);
                BuildHall(structure, layout);
                BuildTiles(floorGroup, obstacles, layout);
                BuildApproaches(approaches, seals);
                BuildLighting(Group(root, "Wall sconces"));

                layout.entryBoundary = Anchor(markers, "Hall entry", Axis, North, Vector3.back);
                layout.exitBoundary = Anchor(markers, "Hall exit", Axis, South, Vector3.back);
                layout.checkpoint = Anchor(markers, "Future return checkpoint", Axis, North - 1.5f, Vector3.back);
                layout.respawnSlots = new[]
                {
                    Anchor(markers, "Slot 0", Axis - 1.3f, North - 1.5f, Vector3.back),
                    Anchor(markers, "Slot 1", Axis + 1.3f, North - 1.5f, Vector3.back)
                };
                layout.returnInterface = Anchor(markers, "Sealed east approach from underground door", 94, EntryZ, Vector3.right);
                layout.courtyardInterface = Anchor(markers, "Sealed approach to courtyard", 130, CourtyardZ, Vector3.left);
                layout.fork = Anchor(markers, "Future common fork", Axis, EntryZ, Vector3.back);
                layout.merge = Anchor(markers, "Future common merge", Axis, ExitZ, Vector3.left);
                layout.sewerEntry = Anchor(markers, "Reserved sewer entry", 214.5f, North, Vector3.back);
                layout.sewerExit = Anchor(markers, "Reserved sewer exit", 214.5f, South, Vector3.back);
                layout.commissioningSeals = seals.ToArray();
            }

            private void BuildHall(Transform parent, TrapCorridorLayoutV3 layout)
            {
                Block(parent, "West curtain", West - 1, (PitFloor + Ceiling) / 2, (North + South) / 2,
                    2, Ceiling - PitFloor, North - South + 4, wall);
                Block(parent, "East curtain", East + 1, (PitFloor + Ceiling) / 2, (North + South) / 2,
                    2, Ceiling - PitFloor, North - South + 4, wall);
                Block(parent, "Ceiling slab", Axis, Ceiling + 1, (North + South) / 2,
                    East - West + 4, 2, North - South + 4, masonry);
                BuildEnd(parent, North + 1);
                BuildEnd(parent, South - 1);
                Block(parent, "Entrance safety slab", Axis, Floor - .5f, North - .5f, 50, 1, 5, floor);
                Block(parent, "Exit safety slab", Axis, Floor - .5f, South + .5f, 50, 1, 5, floor);
                Block(parent, "Pit lower surface", Axis, PitFloor - 1, layout.pit.center.z, 50, 2, 106, rock);
                Block(parent, "North pit retaining wall", Axis, (Floor + PitFloor) / 2, North - 2.5f,
                    50, Floor - PitFloor, 1, rock);
                Block(parent, "South pit retaining wall", Axis, (Floor + PitFloor) / 2, South + 2.5f,
                    50, Floor - PitFloor, 1, rock);

                var plinth = Group(parent, "Escarpment extension");
                MeshVisual(plinth, "Continuous battered base", foundation, rock, new Vector3(Axis, 47, 2299),
                    Quaternion.identity, new Vector3(54, 102, 110));
                for (int i = 0; i < 6; i++)
                {
                    float z = 2254 + i * 18;
                    MeshVisual(plinth, "West footing", foundation, masonry, new Vector3(149, 47, z),
                        Quaternion.identity, new Vector3(9, 80, 8));
                    MeshVisual(plinth, "East footing", foundation, masonry, new Vector3(203, 47, z),
                        Quaternion.identity, new Vector3(6, 80, 8));
                }

                for (int i = 0; i < 7; i++)
                {
                    float z = 2254 + i * 15;
                    var rib = MeshVisual(parent, "Segmented stone vault rib", arch, masonry,
                        new Vector3(Axis, Floor, z), Quaternion.identity, Vector3.one);
                    rib.AddComponent<MeshCollider>().sharedMesh = arch;
                    Block(parent, "West vault springer", West + .32f, 65.2f, z, .64f, 1.6f, 1.5f, masonry);
                    Block(parent, "East vault springer", East - .32f, 65.2f, z, .64f, 1.6f, 1.5f, masonry);
                    Block(parent, "West exterior buttress", West - 2.2f, 59.5f, z, 2.4f, 25f, 3f, wall);
                    Block(parent, "East exterior buttress", East + 2.2f, 59.5f, z, 2.4f, 25f, 3f, wall);
                }

                for (int i = 0; i < 22; i++)
                {
                    float z = 2246.5f + i * 5;
                    Block(parent, "West parapet merlon", West - 1, 75.75f, z, 1.6f, 1.5f, 2.7f, wall);
                    Block(parent, "East parapet merlon", East + 1, 75.75f, z, 1.6f, 1.5f, 2.7f, wall);
                }
            }

            private void BuildEnd(Transform parent, float z)
            {
                float flank = 25 - OpeningHalfWidth;
                Block(parent, "Portal west flank", West + flank / 2, 65.5f, z, flank, 15, 2, wall);
                Block(parent, "Portal east flank", East - flank / 2, 65.5f, z, flank, 15, 2, wall);
                Block(parent, "Portal lintel", Axis, 68, z, OpeningHalfWidth * 2, 10, 2, masonry);
            }

            private void BuildTiles(Transform parent, Transform obstacles, TrapCorridorLayoutV3 layout)
            {
                layout.tiles = new Tile[Rows * Columns];
                for (int row = 1; row <= Rows; row++)
                for (int column = 1; column <= Columns; column++)
                {
                    int id = TileId(row, column);
                    float x = West + (column - .5f) * TileSize;
                    float z = North - 3 - (row - .5f) * TileSize;
                    var tile = Group(parent, $"Tile {id:000} ({row:00},{column:00})");
                    var support = Block(tile, "Independent support", x, Floor - .25f, z,
                        TileSize, .5f, TileSize, null);
                    var finish = stone[(row * 7 + column * 13 + row * column) % stone.Length];
                    var visual = MeshVisual(tile, "Ashlar surface", tileMesh, finish, new Vector3(x, Floor, z),
                        Quaternion.identity, Vector3.one, false);
                    Collider obstacle = null;
                    var walkable = new[] { new Rect(x - 2.5f, z - 2.5f, 5, 5) };
                    // A corner footprint leaves clearance for the 2.3 m blade envelope and the central lane.
                    if (row % 5 is 2 or 4 && column >= 2 && column <= 9 && column % 2 == row % 2)
                    {
                        bool partition = row % 5 == 4 && column / 2 % 2 == 1;
                        float width = partition ? .88f : .72f;
                        float depth = partition ? .56f : .72f;
                        float left = x + 2.5f - width;
                        float back = z - 2.5f + depth;
                        obstacle = Block(obstacles, $"Tile {id:000} {(partition ? "wall pier" : "column")}",
                            left + width / 2, (PitFloor + Ceiling) / 2, back - depth / 2,
                            width, Ceiling - PitFloor, depth, partition ? wall : masonry);
                        walkable = new[] { new Rect(x - 2.5f, z - 2.5f, 5 - width, 5),
                            new Rect(left, back, width, 5 - depth) };
                    }

                    var side = column == 1 ? ArrowWall.West : column == Columns ? ArrowWall.East : ArrowWall.None;
                    Vector3 axis = side == ArrowWall.West ? Vector3.right : side == ArrowWall.East ? Vector3.left : Vector3.zero;
                    layout.tiles[id - 1] = new Tile
                    {
                        id = id, row = row, column = column,
                        zone = (DifficultyZone)((row - 1) / 5),
                        worldCenter = new Vector3(x, Floor, z),
                        floorBounds = new Bounds(new Vector3(x, Floor - .25f, z), new Vector3(5, .5f, 5)),
                        floorRenderer = visual.GetComponent<Renderer>(), floorSupport = support,
                        obstacle = obstacle, walkableAreas = walkable,
                        wallAdjacency = side, arrowAxis = axis,
                        arrowAnchor = side == ArrowWall.None ? Vector3.zero :
                            new Vector3(side == ArrowWall.West ? West + .03f : East - .03f, Floor + 1.15f, z),
                        arrowHalfSpan = side == ArrowWall.None ? 0f : TileSize / 2
                    };
                }
            }

            private void BuildApproaches(Transform parent, List<BoxCollider> seals)
            {
                // The center strips meet edge-to-edge at each bend.
                DeckX(parent, 129, 218, EntryZ, .06f);
                DeckZ(parent, Axis, North + 2, EntryZ - 3, .06f);
                DeckZ(parent, 214.5f, North, EntryZ - 3, .06f);
                DeckX(parent, 125, GalleryX - 3, CourtyardZ, .06f);
                DeckZ(parent, GalleryX, CourtyardZ - 3, ExitZ + 3, .06f);
                DeckX(parent, GalleryX + 3, 218, ExitZ, .06f);
                DeckZ(parent, Axis, ExitZ + 3, South - 2, .06f);
                DeckZ(parent, 214.5f, ExitZ + 3, South, .06f);

                // Continuous guard walls stop at the hall and reserved sewer mouths.
                RailX(parent, EntryGalleryStartX, Axis - 3, EntryZ - GalleryHalfWidth);
                RailX(parent, Axis + 3, 211.5f, EntryZ - 3);
                RailX(parent, EntryGalleryStartX, 218, EntryZ + GalleryHalfWidth);
                RailZ(parent, Axis - 3, North + 2, EntryZ - 3);
                RailZ(parent, Axis + 3, North + 2, EntryZ - 3);
                RailZ(parent, 211.5f, North, EntryZ - 3);
                RailZ(parent, 217.5f, North, EntryZ + 3);
                RailX(parent, 126, GalleryX - 3, CourtyardZ + 3);
                RailX(parent, 126, GalleryX + 3, CourtyardZ - 3);
                RailZ(parent, GalleryX - 3, 2173, ExitZ + 3);
                RailZ(parent, GalleryX + 3, 2167, ExitZ - 3);
                RailX(parent, GalleryX - 3, Axis - 3, ExitZ + 3);
                RailX(parent, Axis + 3, 211.5f, ExitZ + 3);
                RailX(parent, GalleryX + 3, 218, ExitZ - 3);
                RailZ(parent, Axis - 3, ExitZ + 3, South - 2);
                RailZ(parent, Axis + 3, ExitZ + 3, South - 2);
                RailZ(parent, 211.5f, ExitZ + 3, South);
                RailZ(parent, 217.5f, ExitZ - 3, South);

                seals.Add(Block(parent, "Closed sewer entry", 214.5f, Floor + 3, North, 7, 6, 1, wall));
                seals.Add(Block(parent, "Closed sewer exit", 214.5f, Floor + 3, South, 7, 6, 1, wall));
                // Stiff piers carry the new outdoor galleries into the escarpment.
                for (int z = 2174; z <= ExitZ; z += 12)
                {
                    MeshVisual(parent, "Gallery pier", foundation, masonry, new Vector3(GalleryX, 57, z),
                        Quaternion.identity, new Vector3(5, 97, 5));
                }
                for (int x = 145; x < 218; x += 14)
                {
                    MeshVisual(parent, "North span pier", foundation, masonry, new Vector3(x, 57, EntryZ),
                        Quaternion.identity, new Vector3(5, 97, 5));
                    if (x > GalleryX)
                        MeshVisual(parent, "South span pier", foundation, masonry, new Vector3(x, 57, ExitZ),
                            Quaternion.identity, new Vector3(5, 97, 5));
                }
            }

            private void BuildLighting(Transform parent)
            {
                for (int i = 0; i < 8; i++)
                {
                    bool west = i % 2 == 0;
                    float x = west ? West + .4f : East - .4f;
                    float sign = west ? 1 : -1;
                    float z = 2251 + i * 13.5f;
                    StaticMasonry(VisualBlock(parent, "Sconce wall bracket", x, Floor + 3.9f, z, .55f, .5f, .34f, iron));
                    StaticMasonry(VisualBlock(parent, "Sconce basket", x + .42f * sign, Floor + 4.09f, z, .54f, .22f, .54f, iron));
                    var flame = VisualBlock(parent, "Sconce ember", x + .42f * sign, Floor + 4.38f, z, .23f, .53f, .23f, ember);
                    flame.transform.rotation = Quaternion.Euler(9, 14, 17 * sign);
                    StaticMasonry(flame);
                    var light = Group(parent, "Warm sconce light").gameObject.AddComponent<Light>();
                    light.transform.position = new Vector3(x + .78f * sign, Floor + 4.3f, z);
                    light.type = LightType.Point;
                    light.color = new Color(1f, .65f, .34f);
                    light.intensity = 12f;
                    light.range = 14f;
                    light.renderMode = LightRenderMode.ForcePixel;
                }
            }

            private void DeckX(Transform parent, float x0, float x1, float z, float inset) =>
                Block(parent, "Gallery deck", (x0 + x1) / 2, Floor - .5f - inset, z, x1 - x0, 1, 6, floor);

            private void DeckZ(Transform parent, float x, float z0, float z1, float inset) =>
                Block(parent, "Gallery deck", x, Floor - .5f - inset, (z0 + z1) / 2, 6, 1, z1 - z0, floor);

            private void RailX(Transform parent, float x0, float x1, float z) =>
                Block(parent, "Gallery curtain", (x0 + x1) / 2, Floor + 2.5f, z, x1 - x0, 5, .5f, wall);

            private void RailZ(Transform parent, float x, float z0, float z1) =>
                Block(parent, "Gallery curtain", x, Floor + 2.5f, (z0 + z1) / 2, .5f, 5, z1 - z0, wall);
        }

        private static Bounds Volume(float x0, float x1, float y0, float y1, float z0, float z1) =>
            new Bounds(new Vector3((x0 + x1) / 2, (y0 + y1) / 2, (z0 + z1) / 2),
                new Vector3(x1 - x0, y1 - y0, z1 - z0));

        private static Transform Group(Transform parent, string name)
        {
            var group = new GameObject(name).transform;
            group.SetParent(parent, false);
            return group;
        }

        private static Transform Anchor(Transform parent, string name, float x, float z, Vector3 forward)
        {
            var anchor = Group(parent, name);
            anchor.SetPositionAndRotation(new Vector3(x, Floor, z), Quaternion.LookRotation(forward));
            return anchor;
        }

        internal static BoxCollider Block(Transform parent, string name, float x, float y, float z,
            float width, float height, float length, Material material)
        {
            GameObject go = material ? GameObject.CreatePrimitive(PrimitiveType.Cube) : new GameObject();
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.position = new Vector3(x, y, z);
            var size = new Vector3(width, height, length);

            if (!material)
            {
                var support = go.AddComponent<BoxCollider>();
                support.size = size;
                return support;
            }

            go.transform.localScale = size;
            go.GetComponent<Renderer>().sharedMaterial = material;
            StaticMasonry(go);
            return go.GetComponent<BoxCollider>();
        }

        private static GameObject VisualBlock(Transform parent, string name, float x, float y, float z,
            float width, float height, float length, Material material)
        {
            var shape = Block(parent, name, x, y, z, width, height, length, material);
            var visual = shape.gameObject;
            UnityEngine.Object.DestroyImmediate(shape);
            GameObjectUtility.SetStaticEditorFlags(visual, 0);
            return visual;
        }

        private static GameObject MeshVisual(Transform parent, string name, Mesh mesh, Material material,
            Vector3 position, Quaternion rotation, Vector3 scale, bool batchingStatic = true)
        {
            var visual = Group(parent, name);
            visual.SetPositionAndRotation(position, rotation);
            visual.localScale = scale;
            visual.gameObject.AddComponent<MeshFilter>().sharedMesh = mesh;
            visual.gameObject.AddComponent<MeshRenderer>().sharedMaterial = material;
            if (batchingStatic) StaticMasonry(visual.gameObject);
            return visual.gameObject;
        }

        private static void StaticMasonry(GameObject go) =>
            GameObjectUtility.SetStaticEditorFlags(go, StaticEditorFlags.BatchingStatic);

        private static Material MaterialAsset(string name, Material source, float tint, Action<Material> validate = null)
        {
            string path = $"{AssetFolder}/{name}.mat";
            source.name = name;
            Color color = source.GetColor("_BaseColor") * tint;
            color.a = 1;
            source.SetColor("_BaseColor", color);
            var existing = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (existing)
            {
                existing.CopyPropertiesFromMaterial(source);
                validate?.Invoke(existing);
                EditorUtility.SetDirty(existing);
                UnityEngine.Object.DestroyImmediate(source);
                return existing;
            }
            validate?.Invoke(source);
            AssetDatabase.CreateAsset(source, path);
            return source;
        }

        private static Mesh MeshAsset(string name, Func<Mesh> build)
        {
            string path = $"{AssetFolder}/{name}.asset";
            var mesh = AssetDatabase.LoadAssetAtPath<Mesh>(path);
            if (mesh) return mesh;
            mesh = build();
            mesh.name = name;
            AssetDatabase.CreateAsset(mesh, path);
            return mesh;
        }

        private static Mesh BeveledTile()
        {
            var vertices = new List<Vector3>();
            var indices = new List<int>();
            const float full = TileSize / 2, bevel = .065f;
            var rim = new[] { new Vector3(-full, -bevel, -full), new Vector3(-full, -bevel, full),
                new Vector3(full, -bevel, full), new Vector3(full, -bevel, -full) };
            var face = rim.Select(v => new Vector3(v.x * (full - bevel) / full, 0, v.z * (full - bevel) / full)).ToArray();
            var bottom = rim.Select(v => new Vector3(v.x, -.5f, v.z)).ToArray();
            for (int i = 0; i < 4; i++)
            {
                int next = (i + 1) % 4;
                Quad(vertices, indices, face[i], rim[i], rim[next], face[next]);
                Quad(vertices, indices, rim[i], bottom[i], bottom[next], rim[next]);
            }
            Quad(vertices, indices, face[0], face[1], face[2], face[3]);
            Quad(vertices, indices, bottom[3], bottom[2], bottom[1], bottom[0]);
            return MakeMesh(vertices, indices);
        }

        private static Mesh VaultRib()
        {
            const int segments = 24;
            var vertices = new List<Vector3>();
            var indices = new List<int>();
            for (int i = 0; i < segments; i++)
            {
                float x0 = -25 + 50f * i / segments;
                float x1 = -25 + 50f * (i + 1) / segments;
                float y0 = 7.5f + 6.1f * Mathf.Sqrt(1 - x0 * x0 / 625);
                float y1 = 7.5f + 6.1f * Mathf.Sqrt(1 - x1 * x1 / 625);
                const float depth = .65f, thickness = 1.4f;
                var a = new Vector3(x0, y0, -depth);
                var b = new Vector3(x1, y1, -depth);
                var c = new Vector3(x1, y1, depth);
                var d = new Vector3(x0, y0, depth);
                var top = Vector3.up * thickness;
                Quad(vertices, indices, a, b, c, d);
                Quad(vertices, indices, a + top, b + top, b, a);
                Quad(vertices, indices, c + top, d + top, d, c);
                Quad(vertices, indices, d + top, c + top, b + top, a + top);
            }
            return MakeMesh(vertices, indices);
        }

        private static Mesh BatteredPlinth()
        {
            var vertices = new List<Vector3>();
            var indices = new List<int>();
            var top = new[] { new Vector3(-.5f, 0, -.5f), new Vector3(-.5f, 0, .5f),
                new Vector3(.5f, 0, .5f), new Vector3(.5f, 0, -.5f) };
            for (int i = 0; i < 4; i++)
            {
                var a = top[i];
                var b = top[(i + 1) % 4];
                Quad(vertices, indices, a, a * 1.2f + Vector3.down, b * 1.2f + Vector3.down, b);
            }
            Quad(vertices, indices, top[0], top[1], top[2], top[3]);
            return MakeMesh(vertices, indices);
        }

        private static void Quad(List<Vector3> vertices, List<int> indices, Vector3 a, Vector3 b, Vector3 c, Vector3 d)
        {
            int index = vertices.Count;
            vertices.AddRange(new[] { a, b, c, d });
            indices.AddRange(new[] { index, index + 1, index + 2, index, index + 2, index + 3 });
        }

        private static Mesh MakeMesh(List<Vector3> vertices, List<int> indices)
        {
            var mesh = new Mesh();
            mesh.SetVertices(vertices);
            mesh.SetTriangles(indices, 0);
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            return mesh;
        }
    }
}
