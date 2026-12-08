using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace TwinEdge.Gameplay.Editor
{
    public static class FirstPersonBodySetup
    {
        const string PrefabPath = "Assets/Game/Gameplay/Prefabs/V3NetworkPlayer.prefab";
        const string MeshPath = "Assets/Game/Gameplay/Prefabs/FirstPersonBody.asset";

        [MenuItem("Tools/Twin Edge/Gameplay/Regenerate First-Person Body")]
        public static void Generate()
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath);
            var renderer = prefab.GetComponentInChildren<SkinnedMeshRenderer>();
            var original = renderer.sharedMesh;
            var head = renderer.bones.Single(bone => bone.name == "Head");
            var headBones = renderer.bones.Select(bone => bone && bone.IsChildOf(head)).ToArray();
            var weights = original.GetAllBoneWeights();
            var counts = original.GetBonesPerVertex();
            var isHead = new bool[original.vertexCount];
            int weightIndex = 0;
            for (int vertex = 0; vertex < isHead.Length; vertex++)
            {
                float headWeight = 0;
                for (int i = 0; i < counts[vertex]; i++)
                {
                    var weight = weights[weightIndex++];
                    if (headBones[weight.boneIndex]) headWeight += weight.weight;
                }
                isHead[vertex] = headWeight >= .5f;
            }

            var body = Object.Instantiate(original);
            body.name = "FirstPersonBody";
            int sourceTriangles = 0, bodyTriangles = 0;
            var visibleSlots = new List<int>[original.subMeshCount];
            for (int slot = 0; slot < original.subMeshCount; slot++)
            {
                var triangles = original.GetTriangles(slot);
                var visible = new List<int>(triangles.Length);
                for (int i = 0; i < triangles.Length; i += 3)
                {
                    int a = triangles[i], b = triangles[i + 1], c = triangles[i + 2];
                    if (isHead[a] || isHead[b] || isHead[c]) continue;
                    visible.Add(a);
                    visible.Add(b);
                    visible.Add(c);
                }
                visibleSlots[slot] = visible;
                sourceTriangles += triangles.Length / 3;
                bodyTriangles += visible.Count / 3;
            }
            if (bodyTriangles == 0 || bodyTriangles == sourceTriangles)
            {
                Object.DestroyImmediate(body);
                throw new System.InvalidOperationException("The character rig no longer has separable head triangles.");
            }
            int closureTriangles = CloseNeckOpening(prefab.transform, renderer, head, original, visibleSlots);
            for (int slot = 0; slot < visibleSlots.Length; slot++)
                body.SetTriangles(visibleSlots[slot], slot, false);
            var previous = AssetDatabase.LoadAssetAtPath<Mesh>(MeshPath);
            if (previous)
            {
                EditorUtility.CopySerialized(body, previous);
                EditorUtility.SetDirty(previous);
                Object.DestroyImmediate(body);
            }
            else AssetDatabase.CreateAsset(body, MeshPath);
            AssetDatabase.SaveAssets();
            Debug.Log($"FIRST_PERSON_BODY triangles={bodyTriangles}/{sourceTriangles} neckClosure={closureTriangles}");
        }

        static int CloseNeckOpening(Transform root, SkinnedMeshRenderer renderer, Transform head,
            Mesh mesh, List<int>[] slots)
        {
            // Vertex splits at UV seams and material borders share the same position.
            var toRoot = root.worldToLocalMatrix * renderer.localToWorldMatrix;
            var positions = mesh.vertices.Select(toRoot.MultiplyPoint3x4).ToArray();
            var welded = positions.Select(point => Vector3Int.RoundToInt(point * 10000)).ToArray();
            var center = root.InverseTransformPoint(head.position);
            var nearNeck = positions.Select(point => (point - center).sqrMagnitude < .14f * .14f).ToArray();
            var edges = new Dictionary<(Vector3Int, Vector3Int), (int From, int To, int Count)>();
            foreach (var triangles in slots)
            {
                for (int i = 0; i < triangles.Count; i += 3)
                {
                    for (int j = 0; j < 3; j++)
                    {
                        int from = triangles[i + j], to = triangles[i + (j + 1) % 3];
                        if (!nearNeck[from] || !nearNeck[to]) continue;
                        var a = welded[from];
                        var b = welded[to];
                        if (a == b) continue;
                        var key = (a.x, a.y, a.z).CompareTo((b.x, b.y, b.z)) < 0 ? (a, b) : (b, a);
                        edges.TryGetValue(key, out var edge);
                        edges[key] = (from, to, edge.Count + 1);
                    }
                }
            }

            var boundary = edges.Values.Where(edge => edge.Count == 1).ToDictionary(edge => welded[edge.From]);
            if (boundary.Count < 3) throw new InvalidOperationException("Expected a neck boundary on the owner body.");
            var loop = new List<int>(boundary.Count);
            var start = boundary.Keys.First();
            var next = start;
            while (boundary.Remove(next, out var edge))
            {
                loop.Add(edge.From);
                next = welded[edge.To];
            }
            if (next != start || boundary.Count != 0)
                throw new InvalidOperationException("Expected one closed neck loop on the owner body.");

            int darkSlot = Array.FindIndex(renderer.sharedMaterials,
                material => material.name.EndsWith("_Black", StringComparison.Ordinal));
            if (darkSlot < 0) throw new InvalidOperationException("Expected the character's black material.");
            // Reuse the weighted rim vertices and oppose the rim's winding.
            for (int i = 1; i < loop.Count - 1; i++)
            {
                slots[darkSlot].Add(loop[0]);
                slots[darkSlot].Add(loop[i + 1]);
                slots[darkSlot].Add(loop[i]);
            }
            return loop.Count - 2;
        }
    }
}
