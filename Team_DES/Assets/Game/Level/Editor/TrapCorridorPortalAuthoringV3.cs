using System;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace TwinEdge.Levels.Editor
{
    internal static class TrapCorridorPortalAuthoringV3
    {
        internal const string SealName = "Closed Return portal";
        internal const string EntryPassageName = "Return passage through east yard";

        internal static void BindSavedSockets(TrapCorridorLayoutV3 layout)
        {
            Undo.RecordObject(layout, "Bind Castle Return sockets");
            layout.castlePortals = layout.gameObject.scene.GetRootGameObjects()
                .SelectMany(root => root.GetComponentsInChildren<FortressSectionV3>(true))
                .Where(section => section.generated && section.part is FortressPartV3.CastleInterior or FortressPartV3.CastleExterior)
                .SelectMany(section => section.generated.GetComponentsInChildren<BoxCollider>(true))
                .Where(box => box.name == SealName)
                .OrderByDescending(box => box.transform.position.z)
                .ThenBy(box => box.transform.position.x)
                .ToArray();
            EditorUtility.SetDirty(layout);
        }

        // The sealed shell occupies the same volume as the original BoxCollider.
        // The only removable solid is a masonry panel spanning the prepared doorway.
        internal static void AddSockets(Transform generated, FortressPartV3 part, bool recordUndo)
        {
            if (part == FortressPartV3.CastleExterior)
            {
                Cut(generated.Find("Curtain_5"), TrapCorridorGeneratorV3.EntryZ, 6f, recordUndo);
                Cut(generated.Find("Curtain_4"), TrapCorridorGeneratorV3.CourtyardZ, 6f, recordUndo);
            }
            else if (part == FortressPartV3.CastleInterior)
            {
                var keep = generated.Find("PermanentStructure");
                var wall = keep.Cast<Transform>().Where(child => child.name == "EastOuter").OrderBy(child => child.position.z).Last();
                Cut(wall, TrapCorridorGeneratorV3.EntryZ, 4.4f, recordUndo);
                AddEntryPassage(keep, wall, recordUndo);
            }
        }

        private static void AddEntryPassage(Transform keep, Transform wall, bool recordUndo)
        {
            if (keep.Find(EntryPassageName)) return;

            var passage = new GameObject(EntryPassageName);
            passage.transform.SetParent(keep, false);
            // Start inside the keep jambs and lap the gallery walls. The saved
            // castle foundation is the walking surface between the two portals.
            float start = wall.position.x;
            float end = TrapCorridorGeneratorV3.EntryGalleryStartX + .5f;
            float floor = TrapCorridorGeneratorV3.Floor;
            foreach (int side in new[] { -1, 1 })
            {
                var curtain = TrapCorridorGeneratorV3.Block(passage.transform,
                    side < 0 ? "South passage wall" : "North passage wall",
                    (start + end) / 2, floor + 2, TrapCorridorGeneratorV3.EntryZ + side * TrapCorridorGeneratorV3.GalleryHalfWidth,
                    end - start, 6, .5f, wall.GetComponent<MeshRenderer>().sharedMaterial);
                curtain.gameObject.layer = wall.gameObject.layer;
            }
            if (recordUndo) Undo.RegisterCreatedObjectUndo(passage, "Enclose Castle Return passage");
        }

        private static void Cut(Transform wall, float worldZ, float width, bool recordUndo)
        {
            if (!wall) throw new InvalidOperationException("Expected a saved castle wall at the Return portal.");
            if (wall.Find(SealName)) return;

            var source = wall.GetComponent<BoxCollider>();
            var renderer = wall.GetComponent<MeshRenderer>();
            var forward = wall.TransformVector(Vector3.forward);
            var vertical = wall.TransformVector(Vector3.up);
            float z = (worldZ - wall.position.z) / forward.z;
            float half = width / (2f * Mathf.Abs(forward.z));
            float low = (TrapCorridorGeneratorV3.Floor - wall.position.y) / vertical.y;
            float high = low + 5f / vertical.y;
            if (!source || !renderer || source.center != Vector3.zero || source.size != Vector3.one ||
                z - half <= -.5f || z + half >= .5f || low < -.5001f || high >= .5f ||
                Mathf.Abs(vertical.x) > .001f || Mathf.Abs(vertical.z) > .001f)
                throw new InvalidOperationException($"The {wall.name} geometry cannot preserve the sealed Return socket at Z={worldZ}.");

            AddPiece("South masonry", -.5f, z - half, -.5f, .5f);
            AddPiece("North masonry", z + half, .5f, -.5f, .5f);
            AddPiece("Portal lintel", z - half, z + half, high, .5f);
            if (low > -.4999f) AddPiece("Portal plinth", z - half, z + half, -.5f, low);
            AddPiece(SealName, z - half, z + half, low, high);

            if (recordUndo) Undo.RecordObjects(new UnityEngine.Object[] { source, renderer }, "Prepare sealed Return socket");
            source.enabled = false;
            renderer.enabled = false;

            void AddPiece(string name, float z0, float z1, float y0, float y1)
            {
                var piece = GameObject.CreatePrimitive(PrimitiveType.Cube);
                piece.name = name;
                piece.layer = wall.gameObject.layer;
                piece.transform.SetParent(wall, false);
                piece.transform.localPosition = new Vector3(0, (y0 + y1) / 2, (z0 + z1) / 2);
                piece.transform.localScale = new Vector3(1, y1 - y0, z1 - z0);
                piece.GetComponent<MeshRenderer>().sharedMaterial = renderer.sharedMaterial;
                GameObjectUtility.SetStaticEditorFlags(piece, StaticEditorFlags.BatchingStatic);
                if (recordUndo) Undo.RegisterCreatedObjectUndo(piece, "Prepare sealed Return socket");
            }
        }
    }
}
