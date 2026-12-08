using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

namespace TwinEdge.Levels.Editor
{
    public static class SewerGeneratorV3
    {
        const string RootName = "Stone Sewer V3 (isolated)";
        const string AssetFolder = "Assets/Game/Level/Data/SewerV3";
        const float Walk = 58, Bed = Walk - .26f, Surface = Bed + .21f;
        const float HalfWidth = 3.5f, HalfChannel = 2;
        const float Spring = 2.85f, Crown = 4.5f;
        const int VaultFaces = 16;

        public static void GenerateAndSave()
        {
            var scene = EditorSceneManager.OpenScene(TrapCorridorGeneratorV3.ScenePath);
            var corridor = scene.GetRootGameObjects().Select(root => root.GetComponent<TrapCorridorLayoutV3>())
                .Single(layout => layout);
            var prior = scene.GetRootGameObjects().SingleOrDefault(root => root.name == RootName);
            var root = new GameObject(RootName);
            SceneManager.MoveGameObjectToScene(root, scene);
            Build(root.AddComponent<SewerLayoutV3>(), corridor);
            if (prior) UnityEngine.Object.DestroyImmediate(prior);
            AssetDatabase.SaveAssets();
            if (!EditorSceneManager.SaveScene(scene))
                throw new InvalidOperationException("Could not save the isolated sewer.");
        }

        static void Build(SewerLayoutV3 sewer, TrapCorridorLayoutV3 corridor)
        {
            Directory.CreateDirectory(AssetFolder);
            AssetDatabase.Refresh();
            Material stone = V3WorldMaterials.UndergroundStone;
            Material arch = V3WorldMaterials.StairMasonry;
            Material dryStone = V3WorldMaterials.Floor;
            Material iron = AssetDatabase.LoadAssetAtPath<Material>(
                "Assets/07_Revised_Gimmick_Models/Materials/WroughtIronGrille.mat");
            Material ember = AssetDatabase.LoadAssetAtPath<Material>(
                "Assets/Game/Level/Data/TrapCorridorV3/SconceEmber.mat");
            Material wet = CopyMaterial("WetMasonry", stone, new Color(.23f, .27f, .22f), .55f);
            Material moss = CopyMaterial("MossPatina", stone, new Color(.19f, .28f, .085f), .25f);
            var water = AssetDatabase.LoadAssetAtPath<Material>($"{AssetFolder}/SewerWater.mat");
            var waterShader = AssetDatabase.LoadAssetAtPath<Shader>($"{AssetFolder}/ShallowSewerWater.shader");
            if (!water)
            {
                water = new Material(waterShader) { name = "SewerWater" };
                AssetDatabase.CreateAsset(water, $"{AssetFolder}/SewerWater.mat");
            }
            water.shader = waterShader;
            water.SetColor("_ColorA", new Color(.10f, .12f, .053f));
            water.SetColor("_ColorB", new Color(.24f, .27f, .115f));
            EditorUtility.SetDirty(water);

            Vector3 entry = corridor.sewerEntry.position, exit = corridor.sewerExit.position;
            float x = entry.x, middle = (entry.z + exit.z) / 2, length = entry.z - exit.z;
            if (exit.x != x || entry.y != Walk || exit.y != Walk || length != 106 ||
                corridor.sewerReservation.size.x != HalfWidth * 2)
                throw new InvalidOperationException("The sewer anchors no longer match the reserved section.");

            var root = sewer.transform;
            sewer.entry = Anchor(root, "Sewer entry", entry + Vector3.back * .65f);
            sewer.endpoint = Anchor(root, "Sewer endpoint", exit + Vector3.forward * .65f);
            sewer.panel = Anchor(root, "Glyph console", new Vector3(x - 5.5f, Walk, 2363));
            sewer.bedHeight = Bed;
            sewer.waterHeight = Surface;
            sewer.channel = Rect.MinMaxRect(x - HalfChannel, exit.z + 2, x + HalfChannel, entry.z - 2);
            sewer.interior = new Bounds(new Vector3(x, (Bed + Walk + Crown) / 2 - .04f, middle),
                new Vector3(HalfWidth * 2, Walk + Crown - Bed + .08f, length));

            Block(root, "Channel foundation and bed", new Vector3(x, Bed - .55f, middle),
                new Vector3(8.6f, 1.1f, length), wet);
            foreach (int side in new[] { -1, 1 })
            {
                Block(root, "Continuous dry walk", new Vector3(x + side * 2.75f, Bed + .13f, middle),
                    new Vector3(1.5f, .26f, length), dryStone);
                Block(root, "Retaining wall", new Vector3(x + side * 3.95f, Walk + (Spring - 1) / 2, middle),
                    new Vector3(.9f, Spring + 1, length), stone);
                Block(root, "Water stain", new Vector3(x + side * 3.495f, Walk + .27f, middle),
                    new Vector3(.022f, .64f, length - .5f), wet, false);
            }
            foreach (float z in new[] { entry.z - 1, exit.z + 1 })
                Block(root, "Dry gate sill", new Vector3(x, Bed + .13f, z), new Vector3(4, .26f, 2), dryStone);

            // A single opaque water plane keeps the rendered surface separate from the walkable bed.
            var plane = GameObject.CreatePrimitive(PrimitiveType.Quad);
            plane.name = "Polluted water surface";
            plane.transform.SetParent(root, false);
            plane.transform.SetPositionAndRotation(new Vector3(x, Surface, middle), Quaternion.Euler(90, 0, 0));
            plane.transform.localScale = new Vector3(4, length - 4, 1);
            plane.GetComponent<Renderer>().sharedMaterial = water;
            UnityEngine.Object.DestroyImmediate(plane.GetComponent<Collider>());

            var shell = VaultAsset("BarrelVault", .45f, 0);
            var rib = VaultAsset("VaultRib", .55f, .10f);
            Vault(root, shell, stone, new Vector3(x, Walk, middle), length);
            for (int bay = 0; bay < 14; bay++)
            {
                float z = entry.z - 4 - bay * 7.5f;
                Vault(root, rib, arch, new Vector3(x, Walk, z), .52f);
                int side = bay % 2 == 0 ? -1 : 1;
                Block(root, "Moss along springer", new Vector3(x + side * 3.485f, Walk + .22f, z),
                    new Vector3(.028f, .30f, 1.15f + bay % 3 * .35f), moss, false);
                if (bay % 2 == 0)
                {
                    Drain(root, x, z + 1.5f, iron, side);
                    Sconce(root, new Vector3(x - side * 3.28f, Walk + 2.48f, z), iron, ember);
                }
            }
            var plinth = AssetDatabase.LoadAssetAtPath<Mesh>("Assets/Game/Level/Data/TrapCorridorV3/BatteredPlinth.asset");
            for (int bay = 0; bay < 8; bay++)
            {
                var pier = Anchor(root, "Escarpment footing", new Vector3(x, Bed - 1, exit.z + 4 + bay * 14));
                pier.localScale = new Vector3(7, 102, 8);
                pier.gameObject.AddComponent<MeshFilter>().sharedMesh = plinth;
                pier.gameObject.AddComponent<MeshRenderer>().sharedMaterial = arch;
                GameObjectUtility.SetStaticEditorFlags(pier.gameObject, StaticEditorFlags.BatchingStatic);
            }

            sewer.gates = new[]
            {
                Gate(root, iron, x, entry.z - .32f),
                Gate(root, iron, x, exit.z + .32f)
            };
            LightAt(root, "North grate daylight", entry + new Vector3(0, 3.2f, -2),
                new Color(.61f, .73f, .79f), 1.6f, 12f);
            LightAt(root, "South grate daylight", exit + new Vector3(0, 3.2f, 2),
                new Color(.65f, .74f, .72f), 1.25f, 12f);
        }

        static BoxCollider Gate(Transform parent, Material iron, float x, float z)
        {
            var gate = Anchor(parent, "Locked sewer portcullis", new Vector3(x, Walk, z));
            var blocker = gate.gameObject.AddComponent<BoxCollider>();
            blocker.center = Vector3.up * 2.45f;
            blocker.size = new Vector3(7, 4.9f, .36f);
            for (int bar = -10; bar <= 10; bar++)
            {
                float offset = bar * .332f;
                float height = Spring + (Crown - Spring) * Mathf.Sqrt(1 - offset * offset / (HalfWidth * HalfWidth));
                Block(gate, "Vertical iron bar", gate.position + new Vector3(offset, height / 2, 0),
                    new Vector3(.115f, height, .16f), iron, false, false);
            }
            for (int bar = 0; bar < 3; bar++)
                Block(gate, "Cross strap", gate.position + Vector3.up * (.4f + bar * 1.05f),
                    new Vector3(7, .15f, .18f), iron, false, false);
            return blocker;
        }

        static void Drain(Transform root, float x, float z, Material iron, int side)
        {
            var pipe = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            pipe.name = "Iron downpipe";
            pipe.transform.SetParent(root, false);
            pipe.transform.position = new Vector3(x + side * 3.43f, Walk + 1.62f, z);
            pipe.transform.localScale = new Vector3(.37f, 1.13f, .37f);
            pipe.GetComponent<Renderer>().sharedMaterial = iron;
            UnityEngine.Object.DestroyImmediate(pipe.GetComponent<Collider>());
            GameObjectUtility.SetStaticEditorFlags(pipe, StaticEditorFlags.BatchingStatic);
            Block(root, "Recessed drain frame", new Vector3(x + side * 3.46f, Walk + .34f, z),
                new Vector3(.10f, .59f, .72f), iron, false);
            for (int i = -2; i <= 2; i++)
                Block(root, "Drain grate", new Vector3(x + side * 3.39f, Walk + .34f, z + i * .12f),
                    new Vector3(.08f, .62f, .045f), iron, false);
        }

        static void Sconce(Transform root, Vector3 position, Material iron, Material ember)
        {
            Block(root, "Sconce bracket", position - Vector3.up * .24f, new Vector3(.32f, .44f, .15f), iron, false);
            Block(root, "Torch ember", position, new Vector3(.18f, .29f, .18f), ember, false);
            LightAt(root, "Sconce glow", position + Vector3.up * .27f,
                new Color(1f, .63f, .31f), 2.2f, 8f);
        }

        static void LightAt(Transform root, string name, Vector3 position, Color color, float intensity, float range)
        {
            var light = Anchor(root, name, position).gameObject.AddComponent<Light>();
            light.type = LightType.Point;
            light.color = color;
            light.intensity = intensity;
            light.range = range;
            light.shadows = LightShadows.None;
        }

        static Material CopyMaterial(string name, Material source, Color color, float smoothness)
        {
            string path = $"{AssetFolder}/{name}.mat";
            var material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (!material)
            {
                material = new Material(source) { name = name };
                AssetDatabase.CreateAsset(material, path);
            }
            material.SetColor("_BaseColor", color);
            material.SetFloat("_Smoothness", smoothness);
            UnityEditor.BaseShaderGUI.SetMaterialKeywords(material);
            EditorUtility.SetDirty(material);
            return material;
        }

        static Transform Anchor(Transform parent, string name, Vector3 position)
        {
            var anchor = new GameObject(name).transform;
            anchor.SetParent(parent, false);
            anchor.SetPositionAndRotation(position, Quaternion.LookRotation(Vector3.back));
            return anchor;
        }

        static void Block(Transform parent, string name, Vector3 position, Vector3 size, Material material,
            bool collision = true, bool batching = true)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.SetPositionAndRotation(position, Quaternion.identity);
            go.transform.localScale = size;
            go.GetComponent<Renderer>().sharedMaterial = material;
            if (!collision) UnityEngine.Object.DestroyImmediate(go.GetComponent<Collider>());
            if (batching) GameObjectUtility.SetStaticEditorFlags(go, StaticEditorFlags.BatchingStatic);
        }

        static void Vault(Transform parent, Mesh mesh, Material material, Vector3 position, float length)
        {
            var vault = Anchor(parent, mesh.name, position);
            vault.localScale = new Vector3(1, 1, length);
            vault.gameObject.AddComponent<MeshFilter>().sharedMesh = mesh;
            vault.gameObject.AddComponent<MeshRenderer>().sharedMaterial = material;
            vault.gameObject.AddComponent<MeshCollider>().sharedMesh = mesh;
            GameObjectUtility.SetStaticEditorFlags(vault.gameObject, StaticEditorFlags.BatchingStatic);
        }

        static Mesh VaultAsset(string name, float thickness, float inset)
        {
            var vertices = new List<Vector3>();
            var indices = new List<int>();
            var uv = new List<Vector2>();
            void Quad(Vector3 a, Vector3 b, Vector3 c, Vector3 d, float u0, float u1, float depth)
            {
                int index = vertices.Count;
                vertices.AddRange(new[] { a, b, c, d });
                uv.AddRange(new[] { new Vector2(u0, 0), new Vector2(u1, 0), new Vector2(u1, depth), new Vector2(u0, depth) });
                indices.AddRange(new[] { index, index + 1, index + 2, index, index + 2, index + 3 });
            }
            Vector3 Arc(int segment, float radiusOffset, float z)
            {
                float angle = segment * Mathf.PI / VaultFaces;
                return new Vector3(Mathf.Cos(angle) * (HalfWidth + radiusOffset),
                    Spring + Mathf.Sin(angle) * (Crown - Spring + radiusOffset), z);
            }
            for (int i = 0; i < VaultFaces; i++)
            {
                var a = Arc(i, -inset, -.5f);
                var b = Arc(i + 1, -inset, -.5f);
                var c = Arc(i, thickness, -.5f);
                var d = Arc(i + 1, thickness, -.5f);
                var dz = Vector3.forward;
                float depth = inset > 0 ? .25f : 38f;
                Quad(b, a, a + dz, b + dz, i * .4f, (i + 1) * .4f, depth);
                Quad(c, d, d + dz, c + dz, i * .4f, (i + 1) * .4f, depth);
                Quad(a, b, d, c, i * .4f, (i + 1) * .4f, .25f);
                Quad(b + dz, a + dz, c + dz, d + dz, i * .4f, (i + 1) * .4f, .25f);
            }
            var generated = new Mesh { name = name };
            generated.SetVertices(vertices);
            generated.SetUVs(0, uv);
            generated.SetTriangles(indices, 0);
            generated.RecalculateNormals();
            generated.RecalculateTangents();
            string path = $"{AssetFolder}/{name}.asset";
            var saved = AssetDatabase.LoadAssetAtPath<Mesh>(path);
            if (!saved)
            {
                AssetDatabase.CreateAsset(generated, path);
                return generated;
            }
            EditorUtility.CopySerialized(generated, saved);
            UnityEngine.Object.DestroyImmediate(generated);
            return saved;
        }
    }
}
