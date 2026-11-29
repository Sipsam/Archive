using System;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.Profiling;
using UnityEngine.Rendering;
using Unity.Profiling;
using UnityEngine.SceneManagement;
using static TwinEdge.Levels.Editor.TrapCorridorMechanicsReview;

namespace TwinEdge.Levels.Editor
{
    public static class SewerReviewV3
    {
        static SewerLayoutV3 Sewer() => SceneManager.GetActiveScene().GetRootGameObjects()
            .Select(root => root.GetComponent<SewerLayoutV3>()).Single(sewer => sewer);

        static void Check(bool condition, string label)
        {
            if (!condition) throw new InvalidOperationException($"TRAP06 FAIL {label}");
            Debug.Log($"TRAP06 PASS {label}");
        }

        public static void ValidateSaved()
        {
            var hall = OpenLayout();
            var sewer = Sewer();
            var probe = Probe();
            var second = Probe();
            try
            {
                float x = sewer.channel.center.x;
                var entry = hall.sewerEntry.position;
                var exit = hall.sewerExit.position;
                Check(sewer.interior.size.x is >= 6 and <= 8 && entry.z - exit.z == 106 &&
                    sewer.channel.width == 4 && sewer.waterHeight - sewer.bedHeight is >= .20f and <= .40f,
                    "saved dimensions and water depth");
                Check(sewer.transform.Find("Polluted water surface").GetComponent<Collider>() == null,
                    "water renderer has no support collider");
                Check(!sewer.interior.Intersects(hall.interior) && !sewer.interior.Intersects(hall.pit) &&
                    hall.commissioningSeals.All(seal => seal.enabled && seal.gameObject.activeSelf),
                    "reserved footprint and saved commissioning seals");
                foreach (var seal in hall.commissioningSeals) seal.gameObject.SetActive(false);
                Physics.SyncTransforms();
                Place(probe, entry + Vector3.forward * 1.6f);
                Walk(probe, entry + Vector3.back * 2.5f);
                Check(probe.transform.position.z > sewer.entry.position.z, "entrance gate blocks forward capsule");
                Place(probe, exit + Vector3.back * 1.6f);
                Walk(probe, exit + Vector3.forward * 2.5f);
                Check(probe.transform.position.z < sewer.endpoint.position.z, "exit gate blocks reverse capsule");
                foreach (var gate in sewer.gates) gate.gameObject.SetActive(false);
                Physics.SyncTransforms();

                foreach (int side in new[] { -1, 1 })
                {
                    // The gallery guard walls project 0.25 m into the approach.
                    var dry = Vector3.right * (side * 2.25f);
                    Place(probe, hall.fork.position + Vector3.forward);
                    float galleryX = x + dry.x;
                    MoveTo(probe, new Vector3(galleryX, 57.94f, hall.fork.position.z + 1));
                    MoveTo(probe, entry + dry - Vector3.up * .06f + Vector3.forward * 2);
                    MoveTo(probe, exit + dry + Vector3.back * 6 - Vector3.up * .06f);
                    MoveTo(probe, hall.merge.position + Vector3.left * 2);
                }
                Place(probe, entry + Vector3.back * 4 + Vector3.right * 2.5f);
                Place(second, entry + Vector3.back * 4 + Vector3.left * 2.5f);
                Vector3 wetEnd = new(x, sewer.bedHeight, exit.z + 6);
                MoveTo(probe, new Vector3(x, sewer.bedHeight, entry.z - 4));
                Check(sewer.IsWet(probe.transform.position, false) && !sewer.IsWet(second.transform.position, false),
                    "independent wet and dry capsules");
                MoveTo(probe, wetEnd);
                MoveTo(probe, wetEnd + Vector3.right * 2.5f + Vector3.up * .26f);
                Check(!sewer.IsWet(probe.transform.position, true), "capsule steps back up to dry path");
                Check(!sewer.IsWet(wetEnd + Vector3.up * .25f, true), "jump exits wet hysteresis");
                Check(!sewer.IsWet(wetEnd + Vector3.left * 4.5f, true), "no wet spill outside side wall");

                Vector3 center = new(x, 59.55f, sewer.interior.center.z);
                Check(Physics.Raycast(center, Vector3.up, out var roof, 6, ~0, QueryTriggerInteraction.Ignore) &&
                    roof.collider.transform.IsChildOf(sewer.transform) && Mathf.Abs(roof.point.y - 62.5f) < .12f,
                    "4.5 m vault crown and real ceiling collider");
                foreach (var dir in new[] { Vector3.left, Vector3.right, new Vector3(-.5f, .8f, .2f).normalized })
                    Check(Physics.SphereCast(center, .22f, dir, out var occlusion, 5, ~0, QueryTriggerInteraction.Ignore) &&
                        occlusion.collider.transform.IsChildOf(sewer.transform), "camera boom is occluded inside tunnel");
                Check(Physics.Raycast(center, Vector3.down, out var support, 5, ~0, QueryTriggerInteraction.Ignore) &&
                    Mathf.Abs(support.point.y - sewer.bedHeight) < .025f &&
                    support.collider.transform.IsChildOf(sewer.transform), "real gem support under channel");
                float sewerDistance = 2 * (x - hall.fork.position.x) + hall.fork.position.z - hall.merge.position.z;
                float hallDistance = hall.fork.position.z - hall.merge.position.z;
                Debug.Log($"TRAP06 AXES fork-to-merge sewer={sewerDistance:F1}m hall={hallDistance:F1}m " +
                          $"ideal_dry_walk={sewerDistance / 3.5f:F2}s ideal_wet_walk={102 / 2.975f + (sewerDistance - 102) / 3.5f:F2}s");
            }
            finally
            {
                DestroyProbe(probe);
                DestroyProbe(second);
            }
        }

        static void DestroyProbe(CharacterController probe) => UnityEngine.Object.DestroyImmediate(probe.gameObject);

        static void MoveTo(CharacterController probe, Vector3 destination)
        {
            Walk(probe, destination);
            Check(Vector3.Distance(probe.transform.position, destination) < .18f && probe.isGrounded,
                $"grounded capsule at {destination:F2}, actual {probe.transform.position:F2}");
        }

        static void Walk(CharacterController probe, Vector3 destination)
        {
            Vector3 delta = destination - probe.transform.position;
            delta.y = 0;
            int steps = Mathf.Max(10, Mathf.CeilToInt(delta.magnitude / .07f));
            for (int i = 0; i < steps; i++) probe.Move(delta / steps + Vector3.down * .04f);
            for (int i = 0; i < 12; i++) probe.Move(Vector3.down * .035f);
        }

        public static void CaptureReview() => Capture(
            Path.Combine("Docs/Development/TrapCorridorRenewal/V1/Sewer", $"visual-{DateTime.UtcNow:yyyyMMdd-HHmmssfff}"), "working");

        public static void CapturePublished()
        {
            string commit = LatestMapScreenshots.CommittedTree();
            Capture(Path.Combine("Screenshots/Development/Sewer", commit), commit);
        }

        static void Capture(string destination, string commit)
        {
            Check(SystemInfo.graphicsDeviceType == GraphicsDeviceType.Direct3D11, "Windows D3D11");
            if (Directory.Exists(destination)) throw new IOException($"Capture already exists at {destination}");
            string staging = destination + $"-{Guid.NewGuid():N}.staging";
            Directory.CreateDirectory(staging);
            var hall = OpenLayout();
            var sewer = Sewer();
            foreach (var seal in hall.commissioningSeals) seal.gameObject.SetActive(false);
            var camera = new GameObject("Sewer development capture camera").AddComponent<Camera>();
            var target = new RenderTexture(1800, 1200, 24);
            var texture = new Texture2D(1800, 1200, TextureFormat.RGB24, false);
            var prior = RenderTexture.active;
            try
            {
                camera.enabled = false;
                camera.targetTexture = target;
                camera.aspect = 1.5f;
                camera.farClipPlane = 450;
                camera.nearClipPlane = .05f;
                camera.clearFlags = CameraClearFlags.SolidColor;
                camera.backgroundColor = new Color(.11f, .13f, .15f);
                RenderSettings.fog = false;
                Shot("extension", new Vector3(268, 87, 2378), new Vector3(199, 54, 2301));
                Shot("locked_gate", new Vector3(214.5f, 60.2f, 2357), new Vector3(214.5f, 60.2f, 2350));
                foreach (var gate in sewer.gates) gate.gameObject.SetActive(false);
                Shot("vault_and_channel", new Vector3(212, 60, 2344), new Vector3(214.3f, 59.7f, 2320));
                Shot("wet_masonry_and_drain", new Vector3(214.7f, 59.52f, 2349.1f), new Vector3(211, 59.4f, 2347));
                Shot("junction_fork", new Vector3(200, 68, 2379), new Vector3(197, 58, 2359));
                Shot("junction_merge", new Vector3(193, 68, 2224), new Vector3(196, 58, 2244));
                Measure();
                foreach (var roof in sewer.GetComponentsInChildren<MeshCollider>())
                    roof.GetComponent<Renderer>().forceRenderingOff = true;
                camera.orthographic = true;
                camera.orthographicSize = 57;
                Shot("section_plan", new Vector3(200, 148, 2299), new Vector3(200, 58, 2299), Vector3.forward);
                if (commit != "working" && LatestMapScreenshots.CommittedTree() != commit)
                    throw new IOException("Committed input changed during capture.");
                Directory.Move(staging, destination);
            }
            finally
            {
                RenderTexture.active = prior;
                UnityEngine.Object.DestroyImmediate(camera.gameObject);
                UnityEngine.Object.DestroyImmediate(target);
                UnityEngine.Object.DestroyImmediate(texture);
            }

            void Shot(string name, Vector3 position, Vector3 at, Vector3? up = null)
            {
                camera.transform.SetPositionAndRotation(position, Quaternion.LookRotation(at - position, up ?? Vector3.up));
                for (int pass = 0; pass < 6; pass++) camera.Render();
                RenderTexture.active = target;
                texture.ReadPixels(new Rect(0, 0, target.width, target.height), 0, 0);
                texture.Apply();
                var pixels = texture.GetPixels32();
                Check(pixels.Count(c => !c.Equals(pixels[0])) > pixels.Length / 200, $"nonblank {name}");
                File.WriteAllBytes(Path.Combine(staging, $"development_sewer_{name}_v3_{commit}.png"), texture.EncodeToPNG());
            }

            void Measure()
            {
                camera.transform.SetPositionAndRotation(new Vector3(212, 60, 2344), Quaternion.LookRotation(Vector3.back));
                for (int pass = 0; pass < 6; pass++) camera.Render();
                using var draw = ProfilerRecorder.StartNew(ProfilerCategory.Render, "Draw Calls Count");
                using var batch = ProfilerRecorder.StartNew(ProfilerCategory.Render, "Batches Count");
                using var setPass = ProfilerRecorder.StartNew(ProfilerCategory.Render, "SetPass Calls Count");
                const int count = 20;
                var timer = new System.Diagnostics.Stopwatch();
                var duration = new double[count];
                long allocated = GC.GetAllocatedBytesForCurrentThread();
                for (int i = 0; i < count; i++)
                {
                    timer.Restart();
                    camera.Render();
                    duration[i] = timer.Elapsed.TotalMilliseconds;
                }
                long bytesPerRender = (GC.GetAllocatedBytesForCurrentThread() - allocated) / count;
                Array.Sort(duration);
                var frame = new FrameTiming[1];
                FrameTimingManager.CaptureFrameTimings();
                string gpu = FrameTimingManager.GetLatestTimings(1, frame) > 0 && frame[0].gpuFrameTime > 0 ?
                    frame[0].gpuFrameTime.ToString("F3") : "NOT_MEASURED";
                var filters = sewer.GetComponentsInChildren<MeshFilter>(true);
                var materials = sewer.GetComponentsInChildren<Renderer>(true).SelectMany(r => r.sharedMaterials).Distinct();
                Debug.Log($"TRAP06 D3D11 {SystemInfo.graphicsDeviceName} device={SystemInfo.graphicsDeviceVersion} " +
                    $"objects={sewer.GetComponentsInChildren<Transform>(true).Length} colliders={sewer.GetComponentsInChildren<Collider>(true).Length} " +
                    $"renderers={filters.Length} materials={materials.Count()} meshes={filters.Select(m => m.sharedMesh).Distinct().Count()} " +
                    $"meshTriangles={filters.Sum(m => (long)m.sharedMesh.GetIndexCount(0) / 3)} " +
                    $"cpuSubmitMs={duration[count / 2]:F3} gpuFrameMs={gpu} callerBytes={bytesPerRender} " +
                    $"draw={Result(draw)} batches={Result(batch)} setPass={Result(setPass)} transparentWaterPasses=0");
            }
        }

        static string Result(ProfilerRecorder recorder) =>
            recorder.Valid && recorder.Count > 0 ? recorder.LastValue.ToString() : "NOT_MEASURED";
    }
}
