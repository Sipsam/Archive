using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using TwinEdge.Gameplay;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

namespace TwinEdge.Marketing.Editor
{
    public static class TrailerCaptureDirector
    {
        const string ManifestPath = "Tools/Marketing/TrailerManifest.json";
        const string SettingsPath = "Tools/Marketing/TrailerCaptureSettings.json";

        public static void Capture()
        {
            var request = Read(Environment.GetEnvironmentVariable("TWIN_EDGE_TRAILER_REQUEST"));
            try
            {
                Run(request);
            }
            catch (Exception error)
            {
                File.WriteAllText(Path.Combine((string)request["directory"], "failure.txt"), error.ToString());
                throw;
            }
        }

        static void Run(JObject request)
        {
            if (!Application.isBatchMode || EditorApplication.isPlayingOrWillChangePlaymode ||
                SystemInfo.graphicsDeviceType != GraphicsDeviceType.Direct3D11)
                throw new InvalidOperationException("Capture requires the batch Editor in D3D11 Edit mode.");

            var manifest = Read(ManifestPath);
            var settings = Read(SettingsPath);
            string directory = (string)request["directory"];
            string id = (string)request["shotId"];
            var shot = manifest["shots"].Single(item => (string)item["id"] == id);
            var setup = EditorSceneManager.GetSceneManagerSetup();
            var pipeline = QualitySettings.renderPipeline;
            var high = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>((string)settings["highPipeline"]);
            if (!high || !Mathf.Approximately(high.renderScale, 1))
                throw new InvalidOperationException("Approved High pipeline at 100% is required.");

            var scenePaths = shot["scenes"].Values<string>().Select(alias => (string)manifest["scenes"][alias]).ToList();
            scenePaths.Add((string)manifest["scenes"]["gameplay"]);

            try
            {
                QualitySettings.renderPipeline = high;
                // Read the saved gameplay references in Edit mode, then close that scene before rendering.
                var gameplay = EditorSceneManager.OpenScene(scenePaths[1], OpenSceneMode.Single);
                var bootstrap = Roots<V3GameplayBootstrap>(gameplay).Single();
                var clearFlags = bootstrap.standbyCamera.clearFlags;
                var backgroundColor = bootstrap.standbyCamera.backgroundColor;
                string[] spawnPaths = (string)shot["captureClass"] == "CINEMATIC_STAGED"
                    ? bootstrap.spawnPoints.Select(t => PathOf(t)).ToArray() : Array.Empty<string>();
                Scene level = EditorSceneManager.OpenScene(scenePaths[0], OpenSceneMode.Single);
                var preview = Roots<Camera>(level).Single(c => c.name == "MountainPreviewCamera");
                foreach (var saved in Roots<Camera>(level)) saved.enabled = false;
                foreach (var listener in Roots<AudioListener>(level)) listener.enabled = false;
                Physics.SyncTransforms();
                var go = new GameObject("Trailer capture camera") { hideFlags = HideFlags.HideAndDontSave };
                try
                {
                    var camera = go.AddComponent<Camera>();
                    camera.enabled = false;
                    camera.allowHDR = false;
                    camera.allowMSAA = false;
                    camera.clearFlags = clearFlags;
                    camera.backgroundColor = backgroundColor;
                    camera.aspect = (float)(int)manifest["width"] / (int)manifest["height"];
                    camera.nearClipPlane = (float)settings["nearClip"];
                    camera.farClipPlane = Mathf.Max(preview.farClipPlane, (float)settings["farClip"]);
                    camera.fieldOfView = (float)shot["camera"]["verticalFovDegrees"];

                    using var rig = new TrailerCameraRig(level, camera, shot, settings["shots"][id]);
                    using var pixels = new TrailerFrameCapture(camera, (int)manifest["width"], (int)manifest["height"]);
                    int fps = (int)shot["capture"]["sourceFps"];
                    int fullCount = (int)shot["capture"]["minSourceFrames"];
                    var trim = shot["edit"]["sourceSegments"].Single();
                    bool shortTake = (bool)request["shortTake"];
                    int firstSample = shortTake ? (int)trim["inFrame"] : 0;
                    int count = shortTake ? (int)settings["shortFrames"] : fullCount;
                    if (firstSample + count > fullCount) throw new InvalidOperationException("Short capture exceeds source range.");

                    var watch = Stopwatch.StartNew();
                    rig.Sample(firstSample, fps, fullCount);
                    int warmupFrames = 0;
                    while (watch.Elapsed.TotalSeconds < (double)settings["warmupSeconds"])
                    {
                        camera.Render();
                        warmupFrames++;
                    }
                    double warmupSeconds = watch.Elapsed.TotalSeconds;
                    object readback = null;
                    if (shortTake) readback = pixels.CompareReadback(directory);
                    var poses = new List<object>();
                    string framesPath = Path.Combine(directory, "frames.jsonl");
                    using (var frames = new StreamWriter(framesPath))
                    {
                        for (int i = 0; i < count; i++)
                        {
                            int sample = firstSample + i;
                            var pose = rig.Sample(sample, fps, fullCount);
                            if (i == 0 || i == count / 2 || i == count - 1) poses.Add(pose);
                            double start = watch.Elapsed.TotalSeconds;
                            DateTime utc = DateTime.UtcNow;
                            string file = $"frame_{i:D6}.png";
                            pixels.Save(Path.Combine(directory, file), i == 0);
                            frames.WriteLine(JsonConvert.SerializeObject(new
                            {
                                frameId = i, frameIndex = sample, plannedSampleTime = (double)sample / fps,
                                actualCaptureTimeUtc = utc, wallSeconds = start, captureSaveSeconds = watch.Elapsed.TotalSeconds - start,
                                pose, sourceFps = fps, pixels.width, pixels.height, captureMethod = pixels.Method,
                                path = file, saveResult = "SAVED"
                            }));
                            frames.Flush();
                        }
                    }
                    var receipt = new
                    {
                        schemaVersion = 1, shotId = id, sourceKey = (string)trim["sourceKey"],
                        takeId = (string)request["takeId"], status = "CAPTURED",
                        sourceCommit = (string)request["sourceCommit"], inputHashes = request["inputHashes"],
                        selectedSettings = request["selectedSettings"],
                        captureClass = (string)shot["captureClass"], scenePaths,
                        resolvedAnchorIds = new[] { (string)shot["anchorId"] }, anchor = rig.Anchor,
                        cameraPoses = poses, motionPath = rig.Motion, actorSlotAndAlias = rig.ActorInfo,
                        costumeId = rig.Costumes, gameplaySpawnReferences = spawnPaths,
                        exeHash = (string)null, assemblyHash = (string)null, matchAlias = (string)null, phase = (string)shot["phase"],
                        localEventFrames = Array.Empty<int>(), sanitizedServerEventIds = Array.Empty<string>(),
                        eventClockMap = new { mode = "Offline source frame index", firstVideoPts = 0 },
                        devActions = Array.Empty<string>(), visualRequirements = shot["visuals"],
                        requiredActors = shot["actors"], successCriteria = shot["success"], fallback = shot["fallback"],
                        unresolvedRequirementIds = shot["unresolvedRequirementIds"], plannedCamera = shot["camera"],
                        fpsAndTiming = new { fps, count, fullCount, firstSample, shortTake, plannedTrim = trim,
                            playbackSpeed = shot["edit"]["playbackSpeed"], preHandleFrames = shot["capture"]["preHandleFrames"], postHandleFrames = shot["capture"]["postHandleFrames"] },
                        deviceAndGraphics = new
                        {
                            unity = Application.unityVersion, urp = UnityEditor.PackageManager.PackageInfo.FindForAssetPath("Packages/com.unity.render-pipelines.universal").version,
                            os = SystemInfo.operatingSystem, cpu = SystemInfo.processorType, gpu = SystemInfo.graphicsDeviceName,
                            api = SystemInfo.graphicsDeviceType.ToString(), memoryMiB = SystemInfo.systemMemorySize,
                            quality = "High", pipeline = AssetDatabase.GetAssetPath(high), high.renderScale, ssao = "High",
                            colorSpace = QualitySettings.activeColorSpace.ToString(), framebuffer = pixels.Format,
                            dynamicRange = "SDR", pixelEncoding = "sRGB RGB24 PNG", alpha = "discarded",
                            savedWorldFog = RenderSettings.fog, fogMode = RenderSettings.fogMode.ToString(),
                            pixels.width, pixels.height, captureMethod = pixels.Method, maxInFlight = 1, readback,
                            warmupFrames, warmupSeconds, captureWallSeconds = watch.Elapsed.TotalSeconds
                        }
                    };
                    File.WriteAllText(Path.Combine(directory, "capture-receipt.json"), JsonConvert.SerializeObject(receipt, Formatting.Indented));
                }
                finally { Object.DestroyImmediate(go); }
            }
            finally
            {
                QualitySettings.renderPipeline = pipeline;
                if (setup.Length > 0 && setup.All(s => !string.IsNullOrEmpty(s.path)))
                    EditorSceneManager.RestoreSceneManagerSetup(setup);
                else
                    EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            }
        }

        internal static JObject Read(string path) => JObject.Parse(File.ReadAllText(path));
        internal static IEnumerable<T> Roots<T>(Scene scene) where T : Component =>
            scene.GetRootGameObjects().SelectMany(root => root.GetComponentsInChildren<T>());
        internal static string PathOf(Transform target) => target.parent
            ? PathOf(target.parent) + "/" + target.name : target.name;
        internal static float[] V(Vector3 value) => new[] { value.x, value.y, value.z };
        internal static float[] Q(Quaternion value) => new[] { value.x, value.y, value.z, value.w };
    }
}
