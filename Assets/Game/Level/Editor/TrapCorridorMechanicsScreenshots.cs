using System;
using System.IO;
using TwinEdge.Gameplay;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using static TwinEdge.Levels.Editor.TrapCorridorMechanicsReview;
using static TwinEdge.Levels.TrapCorridorLayoutV3;
using Object = UnityEngine.Object;

namespace TwinEdge.Levels.Editor
{
    public static class TrapCorridorMechanicsScreenshots
    {
        const int Width = 1800, Height = 1200;
        internal const string Evidence = "Docs/Development/TrapCorridorRenewal/V1/Mechanics";

        public static void CaptureReview() => Capture(Path.Combine(Evidence, $"d3d11-{DateTime.UtcNow:yyyyMMdd-HHmmssfff}"), "working");

        public static void CapturePublished()
        {
            string commit = LatestMapScreenshots.CommittedTree();
            Capture(Path.Combine("Screenshots/Development/TrapCorridor", commit, "Mechanics"), commit);
        }

        static void Capture(string destination, string commit)
        {
            Require(SystemInfo.graphicsDeviceType == GraphicsDeviceType.Direct3D11, "mechanic review uses D3D11");
            if (Directory.Exists(destination)) throw new IOException($"Preserve the existing capture at {destination}.");
            string staging = destination + ".staging-" + Guid.NewGuid().ToString("N");
            Directory.CreateDirectory(staging);
            var layout = OpenLayout();
            var assets = AssetDatabase.LoadAssetAtPath<CorridorTrapAssets>(AssetsPath);
            var lens = new GameObject("TRAP03 unsaved review camera").AddComponent<Camera>();
            var render = new RenderTexture(Width, Height, 24);
            var image = new Texture2D(Width, Height, TextureFormat.RGB24, false);
            var previous = RenderTexture.active;
            bool fog = RenderSettings.fog;
            float intensity = 1;
            using var presentation = new CorridorTrapPresentation(layout.transform, assets, false, () => intensity);
            try
            {
                RenderSettings.fog = false;
                lens.enabled = false;
                lens.targetTexture = render;
                lens.aspect = (float)Width / Height;
                lens.nearClipPlane = .055f;
                lens.farClipPlane = 200;
                lens.clearFlags = CameraClearFlags.SolidColor;
                lens.backgroundColor = new Color(.08f, .11f, .14f);
                lens.fieldOfView = 56;
                foreach (var kind in Kinds)
                {
                    var tile = kind switch
                    {
                        CorridorTrapKind.Arrow => layout.tiles[TileId(3, 1) - 1],
                        CorridorTrapKind.Blade => layout.tiles[TileId(4, 4) - 1],
                        _ => ClearTile(layout)
                    };
                    using var mechanics = new CorridorTrapMechanics(layout, true, 1, 2, presentation);
                    var activation = new CorridorTrapActivation(kind, tile, 1, 2, 1, 0, 123);
                    Require(mechanics.TryActivate(activation), "capture " + kind);
                    var origin = tile.worldCenter;
                    var offset = new Vector3(4.9f, 3.0f, 5.4f);
                    var look = new Vector3(0, .65f, 0);
                    if (kind is CorridorTrapKind.Arrow)
                    {
                        offset = new Vector3(6.2f, 1.95f, 4.8f);
                        look = new Vector3(1.0f, .95f, 0);
                    }
                    if (kind is CorridorTrapKind.Falling)
                    {
                        offset = new Vector3(7.0f, 2.6f, 8.5f);
                        look = new Vector3(0, 4.6f, 0);
                    }
                    if (kind is CorridorTrapKind.Collapse)
                    {
                        offset = new Vector3(3.7f, 4.4f, 4.4f);
                        look = new Vector3(0, -1.7f, 0);
                    }
                    mechanics.Tick(activation.ActiveStart * (kind == CorridorTrapKind.Spike ? .9 : .63), Nobody);
                    Shot($"{kind}_warning", origin + offset, origin + look);
                    double activeOffset = kind switch
                    {
                        CorridorTrapKind.Falling => .025,
                        CorridorTrapKind.Arrow => .32,
                        _ => .26
                    };
                    mechanics.Tick(activation.ActiveStart + activeOffset, Nobody);
                    if (kind is CorridorTrapKind.Falling) look.y = 1.2f;
                    Shot($"{kind}_{(kind == CorridorTrapKind.Arrow ? "flight" : "active")}", origin + offset, origin + look);
                    if (kind == CorridorTrapKind.Flame)
                    {
                        intensity = 0;
                        mechanics.Tick(activation.ActiveStart + .31, Nobody);
                        Shot("Flame_zero_effects", origin + new Vector3(0, 1.47f, 6.7f), origin + Vector3.up * .74f);
                        intensity = 1;
                    }
                }
                if (commit != "working") Require(LatestMapScreenshots.CommittedTree() == commit, "capture source remained clean");
                File.WriteAllText(Path.Combine(staging, "capture.txt"),
                    $"Isolated development mechanic views from {commit}, saved hall and unsaved simulation. " +
                    $"Unity {Application.unityVersion}, {SystemInfo.graphicsDeviceVersion}, {SystemInfo.graphicsDeviceName}, {Width}x{Height}.");
                Directory.Move(staging, destination);
                Debug.Log($"TRAP03 D3D11 mechanic views: {destination}");
            }
            finally
            {
                RenderSettings.fog = fog;
                RenderTexture.active = previous;
                Object.DestroyImmediate(lens.gameObject);
                Object.DestroyImmediate(render);
                Object.DestroyImmediate(image);
            }

            void Shot(string name, Vector3 position, Vector3 lookAt)
            {
                lens.transform.SetPositionAndRotation(position, Quaternion.LookRotation(lookAt - position));
                for (int i = 0; i < 4; i++) lens.Render();
                RenderTexture.active = render;
                image.ReadPixels(new Rect(0, 0, Width, Height), 0, 0, false);
                image.Apply(false);
                var (dark, light) = LuminanceRange(image.GetPixels32());
                Require(light - dark > 25, $"nonblank D3D11 capture {name}");
                File.WriteAllBytes(Path.Combine(staging, $"development_trap_{name.ToLowerInvariant()}_{commit}.png"), image.EncodeToPNG());
            }
        }

        static (int Dark, int Light) LuminanceRange(Color32[] pixels)
        {
            int min = 255 * 3, max = 0;
            for (int i = 0; i < pixels.Length; i += 97)
            {
                int sum = pixels[i].r + pixels[i].g + pixels[i].b;
                min = Mathf.Min(min, sum);
                max = Mathf.Max(max, sum);
            }
            return (min, max);
        }
    }
}
