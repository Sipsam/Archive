#if UNITY_EDITOR || DEVELOPMENT_BUILD
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using TwinEdge.Levels;
using TwinEdge.Presentation;
using Unity.Netcode;
using Unity.Profiling;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;
using Graphics = TwinEdge.Presentation.LocalGraphicsSettings;
using SsaoQuality = TwinEdge.Presentation.LocalGraphicsSettings.SsaoQuality;

namespace TwinEdge.Gameplay
{
    internal sealed partial class PresentationRelaySmoke
    {
        string graphicsComparison;
        bool graphicsLocalProbe;
        static UniversalRenderPipelineAsset Pipeline =>
            (UniversalRenderPipelineAsset)GraphicsSettings.currentRenderPipeline;

        void CheckGraphicsDefaults()
        {
            Require(Graphics.Quality == Graphics.Preset.High && Graphics.ScaleStep == Graphics.FullScaleStep &&
                Graphics.Ssao == SsaoQuality.High && !Graphics.ShowFps && !Graphics.VSync && Graphics.Limit == Graphics.FrameLimit.Unlimited,
                "default graphics preserves production quality and pacing");
            CheckPipeline(100, 2048, 50, 4, SsaoQuality.High);
        }

        static void CheckPipeline(int scale, int atlas, int distance, int cascades, SsaoQuality ssao)
        {
            var pipeline = Pipeline;
            var renderer = pipeline.rendererDataList[0];
            bool hasSsao = renderer.rendererFeatures.Any(feature => feature is ScreenSpaceAmbientOcclusion && feature.isActive);
            string suffix = ssao switch { SsaoQuality.Off => "_NoSSAO", SsaoQuality.Low => "_DownsampleSSAO", _ => "" };
            string name = "PC_RPAsset" + suffix;
            Require(Mathf.Approximately(pipeline.renderScale, scale / 100f) && pipeline.mainLightShadowmapResolution == atlas &&
                pipeline.shadowDistance == distance && pipeline.shadowCascadeCount == cascades && hasSsao == (ssao != SsaoQuality.Off) &&
                Graphics.Ssao == ssao && renderer.name == "PC_Renderer" + suffix &&
                (pipeline.name == name || pipeline.name == name + "(Clone)") && pipeline.supportsAdditionalLightShadows,
                $"URP applies {pipeline.name}/{renderer.name} at {scale}% {atlas} {distance}m {cascades} cascades SSAO={ssao}");
        }

        void CheckGraphicsControls()
        {
            CheckGraphicsDefaults();
            Click(Settings, "그래픽");
            Click(Settings, "그래픽 품질");
            CheckPipeline(67, 512, 25, 1, SsaoQuality.Off);
            Click(Settings, "그래픽 품질");
            CheckPipeline(85, 1024, 35, 2, SsaoQuality.High);
            Click(Settings, "그래픽 품질");
            CheckGraphicsDefaults();
            Click(Settings, "그래픽 품질");
            Click(Settings, "그래픽 품질");
            Click(Settings, SessionPresentation.SsaoLabel);
            CheckPipeline(85, 1024, 35, 2, SsaoQuality.Off);
            Require(Graphics.Quality == Graphics.Preset.Custom, "changing just SSAO selects Custom");
            SettingSlider("렌더링 해상도").value = 75;
            foreach (var quality in new[] { SsaoQuality.Low, SsaoQuality.High, SsaoQuality.Off, SsaoQuality.Low })
            {
                Click(Settings, SessionPresentation.SsaoLabel);
                CheckPipeline(75, 1024, 35, 2, quality);
            }
            Require(Graphics.Quality == Graphics.Preset.Custom, "SSAO changes keep Custom selected");
            Click(Settings, "최대 FPS");
            Require(Application.targetFrameRate == 30, "30 FPS applied");
            Click(Settings, "최대 FPS");
            Require(Application.targetFrameRate == 60, "60 FPS applied");
            Click(Settings, "최대 FPS");
            Require(Application.targetFrameRate == 120, "120 FPS applied");
            Click(Settings, "수직 동기화 (VSync)");
            Require(QualitySettings.vSyncCount == 1 && Application.targetFrameRate == -1 &&
                !Settings.GetComponentsInChildren<Button>().Single(button => button.name == "최대 FPS").interactable,
                "VSync synchronizes to refresh and disables cap selection");
            Click(Settings, "수직 동기화 (VSync)");
            Require(Application.targetFrameRate == 120 && QualitySettings.vSyncCount == 0, "VSync off restores stored cap");
            Click(Settings, "FPS 표시");
            Require(Graphics.ShowFps && Root.transform.Find("FPS display").gameObject.activeSelf &&
                Root.transform.Find("FPS display").GetComponentsInChildren<Graphic>().All(element => !element.raycastTarget),
                "FPS badge is visible and does not receive input");
            Graphics.Save();
        }

        IEnumerator RunGraphicsComparison(NetworkObject local, Keyboard keys)
        {
            Require(SystemInfo.graphicsDeviceType == GraphicsDeviceType.Direct3D11, "actual Windows D3D11 graphics");
            Graphics.Reset();
            LocalPresentationSettings.PrefersFirstPerson = false;
            LocalPresentationSettings.ThirdFov = 60;
            yield return Barrier("graphics-ready");
            var movement = local.GetComponent<PlayerMovement>();
            var rig = movement.DeveloperCamera;
            var camera = rig.GetComponent<Camera>();
            Require(Camera.allCameras.Length == 1 && camera == Camera.main, "one real player camera");

            if (graphicsComparison is "views" or "ssaoviews")
            {
                yield return CaptureGraphicsReview(local, keys, rig, camera);
                yield break;
            }

            bool suppress = host && (graphicsComparison is "isolated" or "ssaotiming");
            var view = gameObject.AddComponent<GraphicsComparisonView>();
            view.Lens = camera;
            // Match the captured foothill pose from the two-window run for each owner.
            Vector3 position = host ? new Vector3(-49.794f, 77.212f, -369.559f) : new Vector3(-47.198f, 76.795f, -371.062f);
            view.Pose = new Pose(position, Quaternion.LookRotation(new Vector3(.499f, .087f, .862f)));
            Camera[] enabledCameras = null;
            Canvas[] enabledCanvases = null;
            if (suppress)
            {
                view.Cameras = FindObjectsByType<Camera>(FindObjectsSortMode.None);
                view.Canvases = FindObjectsByType<Canvas>(FindObjectsSortMode.None);
                enabledCameras = view.Cameras.Where(item => item.enabled).ToArray();
                enabledCanvases = view.Canvases.Where(item => item.enabled).ToArray();
            }
            try
            {
                if (graphicsComparison == "ssaotiming")
                {
                    Require(Screen.width == 1920 && Screen.height == 1080, "SSAO timing uses the 1080p window");
                    int trial = 0;
                    foreach (var quality in new[] { SsaoQuality.High, SsaoQuality.Low, SsaoQuality.High })
                    {
                        string label = $"ssao-{++trial}-{quality}";
                        SetSsaoComparisonQuality(quality);
                        yield return Barrier(label + "-applied");
                        yield return Delay(8);
                        yield return MeasureGraphics(label, camera, suppress, 12);
                        yield return Barrier(label + "-recorded");
                    }
                    yield break;
                }
                // Rotate test order to distribute temperature and run-order effects.
                for (int repeat = 0; repeat < 3; repeat++)
                for (int index = 0; index < 3; index++)
                {
                    int quality = (repeat + index + 2) % 3;
                    SetComparisonQuality((Graphics.Preset)quality);
                    string label = $"foothill-{Graphics.Quality}-r{repeat + 1}";
                    yield return Barrier(label + "-applied");
                    yield return Delay(8);
                    yield return MeasureGraphics(label, camera, suppress);
                    yield return Barrier(label + "-recorded");
                }
            }
            finally
            {
                view.enabled = false;
                Destroy(view);
                if (suppress)
                {
                    foreach (var item in enabledCameras) if (item) item.enabled = true;
                    foreach (var item in enabledCanvases) if (item) item.enabled = true;
                }
                Graphics.Reset();
            }
        }

        static void SetComparisonQuality(Graphics.Preset quality)
        {
            while (Graphics.Quality != quality) Graphics.NextPreset();
            switch (quality)
            {
                case Graphics.Preset.Low: CheckPipeline(67, 512, 25, 1, SsaoQuality.Off); break;
                case Graphics.Preset.Medium: CheckPipeline(85, 1024, 35, 2, SsaoQuality.High); break;
                default: CheckPipeline(100, 2048, 50, 4, SsaoQuality.High); break;
            }
        }

        static void SetSsaoComparisonQuality(SsaoQuality quality)
        {
            while (Graphics.Ssao != quality) Graphics.NextSsaoQuality();
            CheckPipeline(100, 2048, 50, 4, quality);
        }

        IEnumerable<string> GraphicsReviewQualities()
        {
            if (graphicsComparison == "ssaoviews")
            {
                foreach (var quality in new[] { SsaoQuality.High, SsaoQuality.Low, SsaoQuality.Off })
                {
                    SetSsaoComparisonQuality(quality);
                    yield return quality.ToString();
                }
                yield break;
            }
            foreach (var quality in new[] { Graphics.Preset.Low, Graphics.Preset.Medium, Graphics.Preset.High })
            {
                SetComparisonQuality(quality);
                yield return quality.ToString();
            }
        }

        IEnumerator CaptureGraphicsReview(NetworkObject local, Keyboard keys, ThirdPersonCamera rig, Camera camera)
        {
            yield return Press(keys, Key.Escape);
            Click(EscapeMenu, "설정");
            Click(Settings, "그래픽");
            if (host)
            {
                if (graphicsComparison == "ssaoviews")
                {
                    Click(Settings, SessionPresentation.SsaoLabel);
                    Click(Settings, SessionPresentation.SsaoLabel);
                }
                yield return CaptureSettingsView("GraphicsSettings", camera);
            }
            Graphics.Reset();
            Click(Settings, "뒤로 가기");
            Click(EscapeMenu, "계속하기");
            yield return Barrier("graphics-menu");
            var stations = new V3DeveloperStations(game);
            foreach (var (name, label) in new[] { ("산기슭 시작", "foothill"), ("Big Summit", "mountain"),
                         ("성채 A 퍼즐방", "castle"), ("회랑 초반", "corridor"), ("하수도 중앙", "sewer") })
            {
                Pose pose = stations.All.Single(item => item.Name == name).PoseAt(host ? 0 : 1).Value;
                // The high world snap would pick the sewer roof above the saved channel bed.
                Vector3 feet = label == "sewer" ? pose.position + Vector3.up * .12f :
                    V3GameplayBootstrap.SafeGround(pose.position);
                local.GetComponent<PlayerMovement>().PlaceAtOwner(feet, pose.rotation);
                rig.FaceInitialSpawn(pose.rotation);
                yield return Delay(.6f);
                if (label == "sewer")
                    Require(game.ActiveSewer.Contains(local.transform.position), "review camera is inside the saved sewer");
                yield return Barrier("station-" + label);
                if (!host) yield return Press(keys, Key.V);
                string view = host ? "third" : "first";
                yield return Wait(() => rig.ShowsFirstPerson != host, "review uses the configured owner perspective");
                if (label == "corridor") yield return CaptureGraphicsTraps(local.GetComponent<PlayerMovement>(), rig, camera, view);
                else
                {
                    var fixedView = FixGraphicsCamera(camera);
                    foreach (string quality in GraphicsReviewQualities())
                    {
                        yield return Delay(.65f);
                        yield return GraphicsPicture($"{label}-{view}-{quality}");
                    }
                    fixedView.enabled = false;
                    Destroy(fixedView);
                }
                if (!host) yield return Press(keys, Key.V);
                yield return Barrier("review-" + label);
            }
            if (graphicsComparison == "ssaoviews") SetSsaoComparisonQuality(SsaoQuality.Low);
            else SetComparisonQuality(Graphics.Preset.Low);
            // Give the new renderer a frame before requesting its camera capture, as the settings exit does.
            yield return Delay(.65f);
            int mask = camera.cullingMask;
            yield return Press(keys, Key.M);
            yield return Wait(() => Root.HasModal, "Low full map opens");
            yield return Wait(() => camera.cullingMask == 0, "Low full map freezes the world backdrop");
            yield return GraphicsPicture($"map-{Role}-Low");
            yield return Press(keys, Key.M);
            Require(!Root.HasModal && camera.cullingMask == mask, "map close restores the world camera");
            if (graphicsComparison == "ssaoviews")
                yield return CaptureGraphicsGemAndCheckpoint(local, rig, camera);
            Graphics.Reset();
        }

        IEnumerator CaptureGraphicsGemAndCheckpoint(NetworkObject local, ThirdPersonCamera rig, Camera camera)
        {
            var spawn = new V3DeveloperStations(game).All.Single(item => item.Name == "산기슭 시작").PoseAt(host ? 0 : 1).Value;
            var movement = local.GetComponent<PlayerMovement>();
            movement.PlaceAtOwner(V3GameplayBootstrap.SafeGround(spawn.position), spawn.rotation);
            rig.FaceInitialSpawn(spawn.rotation);
            yield return Delay(.65f);
            var fixedView = FixGraphicsCamera(camera);
            var gem = GemOwnership.Current;
            if (host)
            {
                Require(State.AdvanceFoundation(FoundationPhase.SealPending), "SSAO review stages the gem");
                gem.UnlockServer(camera.transform.position + camera.transform.forward * 4 - camera.transform.up * .35f);
            }
            yield return Wait(() => gem.State == GemState.Available, "review gem is visible to both peers");
            foreach (string quality in GraphicsReviewQualities())
            {
                if (host)
                    game.respawns.SetCheckpoint(movement, local.transform.position, local.transform.rotation, $"검증 체크포인트 ({quality})");
                yield return Delay(.65f);
                if (host) yield return GraphicsPicture($"gem-checkpoint-third-{quality}");
            }
            fixedView.enabled = false;
            Destroy(fixedView);
            yield return Barrier("graphics-gem-checkpoint");
        }

        GraphicsComparisonView FixGraphicsCamera(Camera camera)
        {
            var view = gameObject.AddComponent<GraphicsComparisonView>();
            view.Lens = camera;
            view.Pose = new Pose(camera.transform.position, camera.transform.rotation);
            return view;
        }

        IEnumerator CaptureGraphicsTraps(PlayerMovement player, ThirdPersonCamera rig, Camera camera, string view)
        {
            var layout = game.Corridor.Layout;
            var palette = Resources.FindObjectsOfTypeAll<CorridorTrapAssets>().Single();
            using var presentation = new CorridorTrapPresentation(layout.transform, palette);
            var empty = Array.Empty<CorridorTrapTarget>();
            var kinds = graphicsComparison == "ssaoviews"
                ? new[] { CorridorTrapKind.Falling, CorridorTrapKind.Collapse, CorridorTrapKind.Spike }
                : new[] { CorridorTrapKind.Falling, CorridorTrapKind.Collapse, CorridorTrapKind.Spike,
                    CorridorTrapKind.Flame, CorridorTrapKind.Arrow, CorridorTrapKind.Blade, CorridorTrapKind.Shock };
            foreach (var kind in kinds)
            {
                int tileId = kind switch
                {
                    CorridorTrapKind.Arrow => TrapCorridorLayoutV3.TileId(host ? 3 : 8, 1),
                    CorridorTrapKind.Blade => TrapCorridorLayoutV3.TileId(host ? 4 : 9, host ? 4 : 6),
                    _ => TrapCorridorLayoutV3.TileId(3, host ? 7 : 4)
                };
                var tile = layout.tiles[tileId - 1];
                bool arrow = kind == CorridorTrapKind.Arrow;
                var eye = tile.worldCenter + (arrow ? Vector3.right * 5 : Vector3.forward * (host ? 3.9f : 4.8f));
                if (kind == CorridorTrapKind.Collapse) eye.z -= .7f;
                var facing = Quaternion.LookRotation(arrow ? Vector3.left : Vector3.back);
                player.PlaceAtOwner(V3GameplayBootstrap.SafeGround(eye), facing);
                rig.FaceInitialSpawn(facing);
                yield return Delay(.6f);
                var fixedView = FixGraphicsCamera(camera);
                foreach (string quality in GraphicsReviewQualities())
                {
                    yield return Delay(.45f);
                    using var mechanics = new CorridorTrapMechanics(layout, true, 31, 1, presentation);
                    var activation = new CorridorTrapActivation(kind, tile, 31, 1, 1, 0, 0);
                    Require(mechanics.TryActivate(activation), "review stages " + kind);
                    mechanics.Tick(activation.ActiveStart * .65, empty);
                    yield return GraphicsPicture($"{kind}-warning-{view}-{quality}");
                    mechanics.Tick(activation.ActiveStart + (kind == CorridorTrapKind.Falling ? .023 : .24), empty);
                    yield return GraphicsPicture($"{kind}-active-{view}-{quality}");
                }
                fixedView.enabled = false;
                Destroy(fixedView);
            }
        }

        IEnumerator GraphicsPicture(string label)
        {
            yield return new WaitForEndOfFrame();
            string path = Path.Combine(folder, label + ".png");
            ScreenCapture.CaptureScreenshot(path);
            yield return Wait(() => File.Exists(path) && new FileInfo(path).Length > 0, label + " saved");
        }

        IEnumerator MeasureGraphics(string label, Camera camera, bool suppressed, int seconds = 30)
        {
            using var draws = ProfilerRecorder.StartNew(ProfilerCategory.Render, "Draw Calls Count");
            using var batches = ProfilerRecorder.StartNew(ProfilerCategory.Render, "Batches Count");
            using var setPass = ProfilerRecorder.StartNew(ProfilerCategory.Render, "SetPass Calls Count");
            using var triangles = ProfilerRecorder.StartNew(ProfilerCategory.Render, "Triangles Count");
            using var gc = ProfilerRecorder.StartNew(ProfilerCategory.Memory, "GC Allocated In Frame");
            using var ssao = ProfilerRecorder.StartNew(ProfilerCategory.Render, "SSAO");
            var ssaoGpu = UnityEngine.Profiling.Recorder.Get("SSAO");
            if (ssaoGpu.isValid) ssaoGpu.enabled = true;
            var timings = new FrameTiming[1];
            var frames = new List<GraphicsFrame>(16000);
            var cameras = new HashSet<Camera>();
            var pipeline = Pipeline;
            var position = camera.transform.position;
            var rotation = camera.transform.rotation;
            bool poseStable = true;
            string metadata = FormattableString.Invariant(
                $"screen={Screen.width}x{Screen.height} lens={camera.name} fov={camera.fieldOfView:R} camera={camera.transform.position.ToString("F3")} forward={camera.transform.forward.ToString("F3")} cap={Application.targetFrameRate} vsync={QualitySettings.vSyncCount} scale={pipeline.renderScale:R} atlas={pipeline.mainLightShadowmapResolution} distance={pipeline.shadowDistance} cascades={pipeline.shadowCascadeCount} ssao={Graphics.Ssao} suppressed={suppressed}");
            void OnCamera(ScriptableRenderContext _, Camera rendered)
            {
                cameras.Add(rendered);
                if (rendered == camera) poseStable &= rendered.transform.position == position && rendered.transform.rotation == rotation;
            }
            RenderPipelineManager.beginCameraRendering += OnCamera;
            try
            {
                double end = Time.realtimeSinceStartupAsDouble + seconds;
                while (Time.realtimeSinceStartupAsDouble < end)
                {
                    FrameTimingManager.CaptureFrameTimings();
                    var timing = FrameTimingManager.GetLatestTimings(1, timings) > 0 ? timings[0] : default;
                    frames.Add(new GraphicsFrame(Time.unscaledDeltaTime * 1000, timing, Application.isFocused,
                        Read(gc), Read(draws), Read(batches), Read(setPass), Read(triangles), Read(ssao),
                        ssaoGpu.isValid && ssaoGpu.gpuSampleBlockCount > 0 ? ssaoGpu.gpuElapsedNanoseconds / 1e6 : -1));
                    yield return null;
                }
            }
            finally
            {
                RenderPipelineManager.beginCameraRendering -= OnCamera;
                if (ssaoGpu.isValid) ssaoGpu.enabled = false;
            }
            Require(suppressed ? cameras.Count == 0 : cameras.SetEquals(new[] { camera }),
                $"observed SRP camera set for {label}: {string.Join(", ", cameras.Select(item => item.name))}");
            Require(poseStable, "observed SRP camera pose is fixed for " + label);
            File.WriteAllLines(Path.Combine(folder, $"{Role}-{label}.csv"), frames.Select(frame => frame.ToCsv())
                .Prepend("interval_ms,gpu_ms,main_ms,present_ms,focused,gc_bytes,draws,batches,setpass,triangles,ssao_marker,ssao_gpu_ms")
                .Prepend("# " + metadata + " renderCameras=" + cameras.Count));
        }

        static long Read(ProfilerRecorder recorder) => recorder.Valid && recorder.Count > 0 ? recorder.LastValue : -1;

        readonly struct GraphicsFrame
        {
            readonly float interval;
            readonly FrameTiming timing;
            readonly bool focused;
            readonly long gc, draws, batches, setPass, triangles, ssao;
            readonly double ssaoGpu;

            internal GraphicsFrame(float interval, FrameTiming timing, bool focused, long gc, long draws,
                long batches, long setPass, long triangles, long ssao, double ssaoGpu)
            {
                this.interval = interval;
                this.timing = timing;
                this.focused = focused;
                this.ssaoGpu = ssaoGpu;
                (this.gc, this.draws, this.batches, this.setPass, this.triangles, this.ssao) =
                    (gc, draws, batches, setPass, triangles, ssao);
            }

            internal string ToCsv() => FormattableString.Invariant(
                $"{interval:R},{timing.gpuFrameTime:R},{timing.cpuMainThreadFrameTime:R},{timing.cpuMainThreadPresentWaitTime:R},{(focused ? 1 : 0)},{gc},{draws},{batches},{setPass},{triangles},{ssao},{ssaoGpu:R}");
        }
    }

    [DefaultExecutionOrder(31000)]
    internal sealed class GraphicsComparisonView : MonoBehaviour
    {
        internal Camera Lens;
        internal Pose Pose;
        internal Camera[] Cameras = Array.Empty<Camera>();
        internal Canvas[] Canvases = Array.Empty<Canvas>();

        void LateUpdate()
        {
            Lens.transform.SetPositionAndRotation(Pose.position, Pose.rotation);
            // Presentation refresh can enable its cameras and canvases again in Update.
            foreach (var camera in Cameras) if (camera) camera.enabled = false;
            foreach (var canvas in Canvases) if (canvas) canvas.enabled = false;
        }
    }
}
#endif
