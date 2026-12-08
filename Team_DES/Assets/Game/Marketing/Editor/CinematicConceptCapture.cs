using System;
using System.IO;
using System.Linq;
using System.Reflection;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using TwinEdge.Gameplay;
using TwinEdge.Levels;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using static TwinEdge.Marketing.Editor.TrailerCaptureDirector;
using Object = UnityEngine.Object;

namespace TwinEdge.Marketing.Editor
{
    internal static class CinematicConceptCapture
    {
        public static void Capture()
        {
            if (!Application.isBatchMode || SystemInfo.graphicsDeviceType != GraphicsDeviceType.Direct3D11)
                throw new InvalidOperationException("Concept capture requires the D3D11 batch editor.");
            var manifest = Read("Tools/Marketing/CinematicConceptManifest.json");
            string requestFile = Environment.GetEnvironmentVariable("TWIN_EDGE_CONCEPT_REQUEST");
            var request = string.IsNullOrEmpty(requestFile) ? manifest["offlineCapture"] : Read(requestFile);
            if (request == null) throw new InvalidOperationException("Missing concept capture selection.");
            var setup = EditorSceneManager.GetSceneManagerSetup();
            var pipeline = QualitySettings.renderPipeline;
            try
            {
                QualitySettings.renderPipeline = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>("Assets/Settings/PC_RPAsset.asset");
                var scene = EditorSceneManager.OpenScene("Assets/Game/Level/Scenes/LevelBlockoutV3.unity");
                foreach (var saved in Roots<Camera>(scene)) saved.enabled = false;
                foreach (var listener in Roots<AudioListener>(scene)) listener.enabled = false;
                Physics.SyncTransforms();
                foreach (var job in request["jobs"])
                {
                    var shot = manifest["shots"].Single(s => (string)s["id"] == (string)job["id"]);
                    var path = Path.Combine((string)request["directory"], (string)job["name"]);
                    if (Directory.Exists(path) && Directory.EnumerateFileSystemEntries(path).Any())
                        throw new IOException("Take already exists: " + path);
                    Directory.CreateDirectory(path);
                    try { Render(scene, shot, job, path); }
                    catch (Exception error)
                    {
                        File.WriteAllText(Path.Combine(path, "failure.txt"), error.ToString());
                        if (!(bool)job["preview"]) throw;
                    }
                }
            }
            finally
            {
                QualitySettings.renderPipeline = pipeline;
                if (setup.Length > 0 && setup.All(s => !string.IsNullOrEmpty(s.path)))
                    EditorSceneManager.RestoreSceneManagerSetup(setup);
                else EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            }
        }

        static Vector3 Ground(Vector3 point, float above, float distance)
        {
            var hit = TrailerCameraRig.Support(point, above, distance);
            if (!hit.collider) throw new InvalidOperationException("No saved support at " + point);
            return hit.point;
        }

        static void Render(Scene scene, JToken shot, JToken job, string path)
        {
            string id = (string)shot["id"];
            int variant = (int)job["variant"], count = (int)shot["durationFrames"];
            var root = new GameObject("Concept take") { hideFlags = HideFlags.HideAndDontSave };
            TrailerActors actors = null;
            VolumeProfile profile = null;
            var hidden = new System.Collections.Generic.List<GameObject>();
            try
            {
                var camera = new GameObject("Concept lens").AddComponent<Camera>();
                camera.transform.SetParent(root.transform,false);
                camera.enabled = false;
                camera.nearClipPlane = .1f;
                camera.farClipPlane = 5000;
                camera.aspect = 16f / 9;
                camera.allowHDR = camera.allowMSAA = false;
                var transforms = Roots<Transform>(scene).ToArray();
                Transform Find(string name) => transforms.Single(t => t.name == name);
                var peak = Find("Peak_11").position;
                Vector3 start, end, aim, aimEnd;
                float arc = 0;
                if (id == "P01" || id == "P07")
                {
                    var mark = peak + (variant == 0 ? new Vector3(-91,0,-110) : variant == 1 ? new Vector3(-43,0,-92) : new Vector3(-84,0,-128));
                    var rock = Ground(mark, 170, 450);
                    start = rock + new Vector3(-2,variant == 2 ? 5 : 1.7f,-1);
                    end = rock + new Vector3(9,variant == 2 ? 39 : 23,8);
                    aim = peak - Vector3.up * 7;
                    aimEnd = peak;
                    camera.fieldOfView = 44;
                    if (id == "P07") { start = end; aim = aimEnd; }
                }
                else
                {
                    bool altar = id == "P04";
                    var anchor = altar ? Find("JointSealLanding").GetComponent<Collider>().bounds.center : Find("Peak_08").position;
                    if (altar)
                    {
                        var parent = Find("JointSealLanding").parent;
                        foreach (var label in new[] {"GemReservation", "SealInteractionA", "SealInteractionB"})
                            {
                            var display = parent.Find(label).gameObject;
                            if (display.activeSelf) { hidden.Add(display); display.SetActive(false); }
                        }
                        foreach (Transform child in parent)
                            if (child.name.StartsWith("Timed_", StringComparison.Ordinal) && child.gameObject.activeSelf)
                            {
                                hidden.Add(child.gameObject);
                                child.gameObject.SetActive(false);
                            }
                    }
                    var ground = Ground(anchor, altar ? 3 : 8, 22);
                    var forward = altar ? (variant == 2 ? Vector3.back : Vector3.forward) : Vector3.ProjectOnPlane(peak-ground,Vector3.up).normalized;
                    var basis = Quaternion.LookRotation(forward);
                    var placement = new JObject { ["actorSpacing"] = altar ? (variant == 2 ? 1.25 : 1.65) : .77, ["actorForward"] = altar ? .23 : .8, ["actorStagger"] = .48 };
                    if (altar) placement["facePoint"] = new JArray(ground.x, ground.y, ground.z);
                    actors = new TrailerActors(ground, basis, placement);
                    aim = actors.Center + Vector3.up * 1.15f;
                    if (altar)
                    {
                        var cave = Find("JointSealLanding").GetComponentInParent<FortressSectionV3>();
                        var seal = cave.config.origin + cave.config.seal;
                        Model(root.transform, "FIX_GEM_ALTAR_01", seal + Vector3.up * .52f, new Vector3(2.1f,1.04f,2.1f));
                        var gem = Model(root.transform, "ITEM_GEM_01", seal + Vector3.up * 1.45f, Vector3.one * .85f);
                        var bounds = gem.GetComponentsInChildren<Renderer>()[0].bounds;
                        foreach (var r in gem.GetComponentsInChildren<Renderer>()) bounds.Encapsulate(r.bounds);
                        aim = bounds.center;
                        start = aim + (variant == 0 ? new Vector3(-2.2f,.48f,-6.4f) : variant == 1 ? new Vector3(3.2f,1.15f,7.4f) : new Vector3(1.3f,.15f,5.8f));
                        end = start;
                        arc = variant == 0 ? 16 : -20;
                        camera.fieldOfView = variant == 0 ? 34 : 32;
                        if (variant == 2) aim -= Vector3.up * .24f;
                        Light(root.transform, aim + new Vector3(-2,2.4f,-1.4f), new Color(1,.91f,.74f), 3);
                        if ((bool?)job["dof"] == true)
                        {
                            profile = ScriptableObject.CreateInstance<VolumeProfile>();
                            var volume = root.AddComponent<Volume>();
                            volume.sharedProfile = profile;
                            volume.isGlobal = true;
                            volume.priority = 100;
                            var dof = profile.Add<DepthOfField>(true);
                            dof.mode.Override(DepthOfFieldMode.Gaussian);
                            dof.gaussianStart.Override(7);
                            dof.gaussianEnd.Override(16);
                            camera.GetUniversalAdditionalCameraData().renderPostProcessing = true;
                        }
                    }
                    else
                    {
                        start = actors.Center + basis * (variant == 0 ? new Vector3(-1.85f,.95f,-4.7f) : new Vector3(4.4f,1.15f,-2.9f));
                        end = start + basis * new Vector3(variant == 0 ? 1.4f : -.85f,.48f,-.75f);
                        camera.fieldOfView = 40;
                        Light(root.transform, aim + basis * new Vector3(1,2.5f,2), new Color(1,.75f,.49f), 3);
                    }
                    aimEnd = aim;
                }
                using var pixels = new TrailerFrameCapture(camera, 1920, 1080);
                using var log = new StreamWriter(Path.Combine(path,"poses.jsonl"));
                var frames = (bool)job["preview"] ? new[] {0, count/2, count-1} : Enumerable.Range(0,id == "P07" ? 1 : count);
                foreach (int frame in frames)
                {
                    float t = Mathf.SmoothStep(0,1,(float)frame/(count-1));
                    var look = Vector3.Lerp(aim,aimEnd,t);
                    var point = look + Quaternion.AngleAxis(arc*t,Vector3.up) * (Vector3.Lerp(start,end,t)-look);
                    camera.transform.SetPositionAndRotation(point, Quaternion.LookRotation(look-point));
                    if (Physics.CheckSphere(point,.2f,~0,QueryTriggerInteraction.Ignore))
                        throw new InvalidOperationException("Camera intersects saved geometry at " + point);
                    var pose = actors?.Sample(frame/30d,camera);
                    pixels.Save(Path.Combine(path,$"{frame:D4}.png"),frame==0);
                    log.WriteLine(JsonConvert.SerializeObject(new {frame, position=V(point), look=V(look), rotation=Q(camera.transform.rotation),camera.fieldOfView,pose}));
                }
            }
            finally
            {
                actors?.Dispose();
                Object.DestroyImmediate(root);
                if (profile) Object.DestroyImmediate(profile);
                foreach (var display in hidden) display.SetActive(true);
            }
        }

        internal static Transform Model(Transform parent,string name,Vector3 position,Vector3 size)
        {
            var mount = new GameObject(name).transform;
            mount.SetParent(parent,false);
            mount.position = position;
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>($"Assets/05_Gimmick_Working_Assets/04_Jump_Map_Treasure/{name}.prefab");
            if (!prefab) throw new InvalidOperationException("Missing prefab " + name);
            typeof(CastleGameplay).GetMethod("Model",BindingFlags.NonPublic|BindingFlags.Static)
                .Invoke(null,new object[]{mount,prefab,size,false,false});
            return mount;
        }

        static void Light(Transform parent,Vector3 point,Color color,float intensity)
        {
            var lamp = new GameObject("Take light").AddComponent<Light>();
            lamp.transform.SetParent(parent,false);
            lamp.transform.position = point;
            lamp.type = LightType.Point;
            lamp.color = color;
            lamp.intensity = intensity;
            lamp.range = 9;
        }
    }
}
