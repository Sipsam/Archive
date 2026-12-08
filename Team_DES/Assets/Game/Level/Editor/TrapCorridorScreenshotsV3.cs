using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using UnityEditor.SceneManagement;
using UnityEngine;
using Unity.Profiling;
using UnityEngine.Profiling;
using UnityEngine.Rendering;
using Debug = UnityEngine.Debug;

namespace TwinEdge.Levels.Editor
{
    public static class TrapCorridorScreenshotsV3
    {
        const int Width = 1800, Height = 1200;

        public static void CaptureReview() => Capture(
            Path.Combine("Docs/Development/TrapCorridorRenewal/V1/Layout", $"visual-{DateTime.UtcNow:yyyyMMdd-HHmmssfff}"), "working");

        // Run after the official map script checks live main and a clean worktree.
        public static void CapturePublished()
        {
            string commit = LatestMapScreenshots.CommittedTree();
            Capture(Path.Combine("Screenshots/Development/TrapCorridor", commit), commit);
        }

        private static void Capture(string destination, string commit)
        {
            if (SystemInfo.graphicsDeviceType != GraphicsDeviceType.Direct3D11)
                throw new InvalidOperationException("Trap corridor review requires a Windows D3D11 graphics device.");
            if (Directory.Exists(destination))
                throw new IOException($"Capture already exists at {destination}. Preserve the previous run before retrying.");

            string staging = destination + "-" + Guid.NewGuid().ToString("N") + ".staging";
            Directory.CreateDirectory(staging);
            var scene = EditorSceneManager.OpenScene(TrapCorridorGeneratorV3.ScenePath);
            var layout = scene.GetRootGameObjects().Select(root => root.GetComponent<TrapCorridorLayoutV3>()).Single(item => item);
            var corridor = layout.GetComponentsInChildren<Renderer>();
            var lights = layout.GetComponentsInChildren<Light>();
            Physics.SyncTransforms();
            var sectionShell = corridor.Where(r => r.name == "Ceiling slab" || r.name.Contains("vault") ||
                r.name.Contains("merlon")).ToArray();
            var eastCut = corridor.Where(r => r.name == "East curtain" || r.name == "East exterior buttress" ||
                r.name == "East footing").Concat(sectionShell).ToArray();
            var camera = new GameObject("Unsaved trap corridor review camera").AddComponent<Camera>();
            var target = new RenderTexture(Width, Height, 24);
            var image = new Texture2D(Width, Height, TextureFormat.RGB24, false);
            var previous = RenderTexture.active;
            bool fog = RenderSettings.fog;
            try
            {
                Debug.Log($"TRAP02 visual environment: Unity {Application.unityVersion} {SystemInfo.graphicsDeviceVersion} " +
                          $"{SystemInfo.graphicsDeviceName} {Width}x{Height}; staging={staging}");
                RenderSettings.fog = false;
                camera.enabled = false;
                camera.targetTexture = target;
                camera.aspect = (float)Width / Height;
                camera.farClipPlane = 800;
                camera.clearFlags = CameraClearFlags.SolidColor;
                camera.backgroundColor = new Color(.08f, .11f, .14f);
                camera.fieldOfView = 60;

                Shot("castle_east_extension", new Vector3(270, 109, 2233), new Vector3(148, 64, 2303));
                Shot("entry", new Vector3(176, 61, 2352.7f), new Vector3(176, 61, 2314));
                Shot("exit", new Vector3(176, 61, 2245.3f), new Vector3(176, 61, 2284));
                Shot("masonry_and_tiles", new Vector3(156, 65, 2342), new Vector3(177, 60, 2314));
                Shot("vault_ribs", new Vector3(174, 60.5f, 2324), new Vector3(175, 70, 2294));
                Shot("underground_door_approach", new Vector3(62, 64, 2391), new Vector3(88, 60, 2363));
                Shot("east_yard_return_passage", new Vector3(120, 82, 2340), new Vector3(115, 58, 2363));
                Shot("sewer_reservation", new Vector3(220, 67, 2369), new Vector3(211.5f, 59, 2318));

                camera.fieldOfView = 65;
                camera.nearClipPlane = .035f;
                Shot("first_person_eye_reference", new Vector3(173.511f, 59.47f, 2336.465f),
                    new Vector3(174, 57.3f, 2329));
                camera.fieldOfView = 60;
                camera.nearClipPlane = .1f;
                var pivot = new Vector3(151.75f, 59.55f, 2311);
                var orbit = new Vector3(-.9f, .28f, .35f).normalized;
                bool hitWall = Physics.SphereCast(pivot, .22f, orbit, out var wallHit, 5, ~0, QueryTriggerInteraction.Ignore);
                if (!hitWall || wallHit.collider.name != "West curtain")
                    throw new InvalidOperationException("Expected the near-wall 5 m camera orbit to clip against the west curtain.");
                float distance = Mathf.Max(.15f, wallHit.distance - .1f);
                Shot("third_person_wall_reference", pivot + orbit * distance, pivot);
                Debug.Log($"TRAP02 camera collision reference: orbit requested 5 m, resolved {distance:F3} m.");

                Measure("hall_in_view", new Vector3(176, 61, 2352.7f), new Vector3(176, 61, 2314));
                Measure("existing_world_plus_extension", new Vector3(270, 109, 2233), new Vector3(148, 64, 2303));
                foreach (var renderer in corridor) renderer.forceRenderingOff = true;
                foreach (var light in lights) light.enabled = false;
                Measure("existing_world_reference_same_view", new Vector3(270, 109, 2233), new Vector3(148, 64, 2303));
                foreach (var renderer in corridor) renderer.forceRenderingOff = false;
                foreach (var light in lights) light.enabled = true;

                foreach (var renderer in sectionShell) renderer.forceRenderingOff = true;
                camera.orthographic = true;
                camera.orthographicSize = 57;
                Shot("roof_off_plan", new Vector3(176, 151, 2299), new Vector3(176, 58, 2299), Vector3.forward);
                camera.orthographic = false;
                foreach (var renderer in eastCut) renderer.forceRenderingOff = true;
                var removed = layout.tiles.Where(tile => tile.row is >= 8 and <= 12 && tile.column >= 8).ToArray();
                foreach (var tile in removed) tile.floorRenderer.forceRenderingOff = true;
                Shot("pit_section", new Vector3(229, 76, 2312), new Vector3(191, 52, 2297));
                if (commit != "working" && LatestMapScreenshots.CommittedTree() != commit)
                    throw new InvalidOperationException("The committed input changed during the capture.");
                Directory.Move(staging, destination);
                Debug.Log($"TRAP02 captured {Directory.GetFiles(destination, "*.png").Length} validated views at {destination}");
            }
            finally
            {
                foreach (var renderer in corridor) renderer.forceRenderingOff = false;
                foreach (var light in lights) light.enabled = true;
                RenderSettings.fog = fog;
                RenderTexture.active = previous;
                UnityEngine.Object.DestroyImmediate(camera.gameObject);
                UnityEngine.Object.DestroyImmediate(target);
                UnityEngine.Object.DestroyImmediate(image);
            }

            void Orient(Vector3 position, Vector3 focus, Vector3 up)
            {
                camera.transform.SetPositionAndRotation(position, Quaternion.LookRotation(focus - position, up));
            }

            void Shot(string name, Vector3 position, Vector3 focus, Vector3? up = null)
            {
                Orient(position, focus, up ?? Vector3.up);
                for (int pass = 0; pass < 4; pass++) camera.Render();
                RenderTexture.active = target;
                image.ReadPixels(new Rect(0, 0, Width, Height), 0, 0);
                image.Apply();
                var pixels = image.GetPixels32();
                if (pixels.Count(pixel => !pixel.Equals(pixels[0])) < Width * Height / 200)
                    throw new IOException($"Blank trap corridor capture: {name}");
                string path = Path.Combine(staging, $"development_trap_corridor_{name}_v3_{commit}.png");
                File.WriteAllBytes(path, image.EncodeToPNG());
                if (!image.LoadImage(File.ReadAllBytes(path)) || image.width != Width || image.height != Height)
                    throw new IOException($"Cannot decode {path}");
            }

            void Measure(string name, Vector3 position, Vector3 focus)
            {
                Orient(position, focus, Vector3.up);
                for (int pass = 0; pass < 4; pass++) camera.Render();
                const int samples = 12;
                var latest = new FrameTiming[1];
                var ticks = new double[samples];
                var stopwatch = new Stopwatch();
                using var draw = ProfilerRecorder.StartNew(ProfilerCategory.Render, "Draw Calls Count");
                using var batch = ProfilerRecorder.StartNew(ProfilerCategory.Render, "Batches Count");
                using var setPass = ProfilerRecorder.StartNew(ProfilerCategory.Render, "SetPass Calls Count");
                long gcStart = GC.GetAllocatedBytesForCurrentThread();
                for (int i = 0; i < samples; i++)
                {
                    stopwatch.Restart();
                    camera.Render();
                    ticks[i] = stopwatch.Elapsed.TotalMilliseconds;
                }
                long gcBytes = GC.GetAllocatedBytesForCurrentThread() - gcStart;
                FrameTimingManager.CaptureFrameTimings();
                string gpu = FrameTimingManager.GetLatestTimings(1, latest) > 0 && latest[0].gpuFrameTime > 0 ?
                    $"{latest[0].gpuFrameTime:F3}" : "N/A";
                Array.Sort(ticks);
                Debug.Log($"TRAP02 sample {name}: Camera.Render median CPU submit {ticks[samples / 2]:F3} ms, " +
                          $"GPU frame ms={gpu}, editor allocated memory={Profiler.GetTotalAllocatedMemoryLong()} bytes, " +
                          $"managed camera caller allocations={gcBytes / samples} bytes/render, " +
                          $"draws={Counter(draw)} batches={Counter(batch)} setpass={Counter(setPass)}");
            }
        }

        private static string Counter(ProfilerRecorder recorder) =>
            recorder.Valid && recorder.Count > 0 ? recorder.LastValue.ToString() : "N/A";
    }
}
