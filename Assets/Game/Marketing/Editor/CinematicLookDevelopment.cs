using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using TwinEdge.Gameplay;
using TwinEdge.Levels;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using static TwinEdge.Marketing.Editor.TrailerCaptureDirector;
using Object = UnityEngine.Object;

namespace TwinEdge.Marketing.Editor
{
    internal static class CinematicLookDevelopment
    {
        const string ScenePath = "Assets/Game/Level/Scenes/LevelBlockoutV3.unity";
        static readonly string[] Scenes = { "L01-Travellers", "L02-Gem", "L03-Corridor" };

        public static void Capture()
        {
            if (!Application.isBatchMode || SystemInfo.graphicsDeviceType != GraphicsDeviceType.Direct3D11)
                throw new InvalidOperationException("Look development requires the D3D11 batch editor.");
            string dir = Environment.GetEnvironmentVariable("TWIN_EDGE_LOOK_TAKE");
            if (string.IsNullOrWhiteSpace(dir) || Directory.Exists(dir))
                throw new IOException("Supply a new take directory in TWIN_EDGE_LOOK_TAKE.");
            Directory.CreateDirectory(dir);
            var setup = EditorSceneManager.GetSceneManagerSetup();
            if (GraphicsSettings.currentRenderPipeline != AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>("Assets/Settings/PC_RPAsset.asset"))
                throw new InvalidOperationException("Select the existing PC pipeline before capture.");
            try
            {
                foreach (string shot in Scenes)
                    foreach (string style in new[] { "Baseline", "A", "B", "C" })
                        Plate(shot, style, dir);
            }
            finally
            {
                if (setup.Length > 0 && setup.All(s => !string.IsNullOrEmpty(s.path)))
                    EditorSceneManager.RestoreSceneManagerSetup(setup);
                else EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            }
        }

        static Color Rgb(string hex)
        {
            if (!ColorUtility.TryParseHtmlString("#" + hex, out var c)) throw new ArgumentException(hex);
            return c;
        }

        static void Plate(string shot, string style, string dir)
        {
            var scene = EditorSceneManager.OpenScene(ScenePath);
            var transforms = Roots<Transform>(scene).ToArray();
            Transform Find(string name) => transforms.Single(t => t.name == name);
            foreach (var c in Roots<Camera>(scene)) c.enabled = false;
            var root = new GameObject("Look plate");
            var camera = new GameObject("Look lens").AddComponent<Camera>();
            camera.transform.SetParent(root.transform,false);
            camera.enabled = false;
            camera.nearClipPlane = .08f;
            camera.farClipPlane = 4500;
            camera.aspect = 16f/9;
            camera.allowMSAA = false;
            bool ridge = shot == Scenes[0], cave = shot == Scenes[1], styled = style != "Baseline";
            camera.allowHDR = styled;
            var transient = new List<Object>();
            CorridorTrapPresentation views = null;
            CorridorTrapMechanics mechanics = null;
            var savedLights = Roots<Light>(scene).ToArray();
            var savedLighting = savedLights.Select(l => new {l.name, type=l.type.ToString(), l.intensity, shadows=l.shadows.ToString()}).ToArray();
            var originals = Roots<Renderer>(scene).ToArray();
            try
            {
                Physics.SyncTransforms();
                Vector3 mark, aim, offset;
                Quaternion basis = Quaternion.identity;
                var placement = new JObject();
                Transform gem = null, altar = null;
                object hazard = null;
                if (ridge)
                {
                    var terrace = Find("Peak_27").position;
                    basis = Quaternion.LookRotation(Vector3.ProjectOnPlane(Find("Peak_24").position-terrace,Vector3.up));
                    var lip = TrailerCameraRig.Support(terrace+basis*new Vector3(12,0,16),35,100);
                    if (!lip.collider || lip.normal.y<.999f) throw new InvalidOperationException("Missing selected terrace lip.");
                    mark = lip.point;
                    offset = basis * new Vector3(1.6f, 2.0f, -4.8f);
                    aim = mark + basis * new Vector3(.6f,1.15f,1.5f);
                    placement["actorSpacing"] = .86;
                    placement["actorForward"] = .8;
                    placement["actorStagger"] = 1.15;
                    camera.fieldOfView = 38;
                }
                else if (cave)
                {
                    var landing = Find("JointSealLanding");
                    var config = landing.GetComponentInParent<FortressSectionV3>().config;
                    mark = config.origin + config.seal;
                    foreach (Transform child in landing.parent)
                        if (child.name is "GemReservation" or "SealInteractionA" or "SealInteractionB" || child.name.StartsWith("Timed_",StringComparison.Ordinal))
                            child.gameObject.SetActive(false);
                    foreach (var label in Roots<TextMesh>(scene).ToArray()) label.GetComponent<Renderer>().enabled = false;
                    altar = CinematicConceptCapture.Model(root.transform,"FIX_GEM_ALTAR_01",mark+Vector3.up*.52f,new Vector3(2.1f,1.04f,2.1f));
                    var seal = CinematicConceptCapture.Model(root.transform,"MOV_GEM_SEAL_01",mark+Vector3.up*1.45f,new Vector3(2,1.8f,2));
                    seal.gameObject.SetActive(false);
                    gem = CinematicConceptCapture.Model(root.transform,"ITEM_GEM_01",mark+Vector3.up*1.45f,Vector3.one*.85f);
                    aim = gem.GetComponentsInChildren<Renderer>().Single(r => r.name=="UI_Gem_Blue").bounds.center - Vector3.up*.20f;
                    offset = new Vector3(-.25f, 1.76f,-3.15f);
                    placement["actorSpacing"] = 1.38;
                    placement["actorForward"] = 1.12;
                    placement["actorStagger"] = .55;
                    placement["facePoint"] = JArray.FromObject(V(mark));
                    camera.fieldOfView = 43;
                }
                else
                {
                    var layout = Roots<TrapCorridorLayoutV3>(scene).Single();
                    var tile = layout.tiles.Single(t => t.row == 3 && t.column == 5);
                    mark = tile.worldCenter;
                    var assets = AssetDatabase.LoadAssetAtPath<CorridorTrapAssets>("Assets/Game/Level/Data/TrapCorridorV3/TrapMechanicAssets.asset");
                    views = new CorridorTrapPresentation(root.transform, assets, false, () => 1);
                    mechanics = new CorridorTrapMechanics(layout,true,4,7,views);
                    var activation = new CorridorTrapActivation(CorridorTrapKind.Blade,tile,4,7,1,0,91);
                    if (!mechanics.TryActivate(activation)) throw new InvalidOperationException("Blade fixture rejected.");
                    mechanics.Tick(activation.ActiveStart + .31, Array.Empty<CorridorTrapTarget>());
                    hazard = new {tile.id,kind="Blade", secondsIntoActive=.31,seed=91, center=V(mark)};
                    aim = mark + new Vector3(0,1,0);
                    offset = new Vector3(1.6f,2.40f,7.8f);
                    placement["actorSpacing"] = 2.75;
                    placement["actorForward"] = -.85;
                    placement["actorStagger"] = 1.95;
                    placement["facePoint"] = JArray.FromObject(V(mark));
                    camera.fieldOfView = 42;
                }
                camera.transform.SetPositionAndRotation(mark+offset,Quaternion.LookRotation(aim-mark-offset));
                Physics.SyncTransforms();
                if (Physics.CheckSphere(camera.transform.position,.12f,~0,QueryTriggerInteraction.Ignore))
                    throw new InvalidOperationException("Lens inside collider: "+shot);
                using var actors = new TrailerActors(mark,basis,placement);
                var poses = actors.Sample(.4,camera, allowLowerCrop:cave);
                var feet = SeatActors(actors.RigContainer);
                Light key = null, accent = null;
                var settings = new Dictionary<string,object>();
                if (styled)
                {
                    foreach (var l in savedLights)
                    {
                        l.enabled = cave && l.name.StartsWith("CavernBlockoutLight_",StringComparison.Ordinal);
                        if (l.enabled)
                        {
                            l.color = Rgb(style=="B" ? "FFFFFF" : "ABBCD5");
                            l.intensity *= .7f;
                        }
                    }
                    foreach (var v in Roots<Volume>(scene)) v.enabled = false;
                    bool mono = style == "B", cel = style == "C";
                    string sky = mono ? "909090" : cel ? "A3D5D6" : "93A7B9";
                    string ambient = mono ? "8A8A8A" : cel ? "A3ABC7" : "8498B7";
                    RenderSettings.ambientMode = AmbientMode.Flat;
                    RenderSettings.ambientLight = Rgb(ambient);
                    camera.clearFlags = CameraClearFlags.SolidColor;
                    camera.backgroundColor = Rgb(sky);
                    RenderSettings.fog = true;
                    RenderSettings.fogMode = FogMode.ExponentialSquared;
                    RenderSettings.fogColor = Rgb(ridge ? sky : mono ? "4D4D4D" : cel ? "626F86" : "3C4D64");
                    RenderSettings.fogDensity = ridge ? .0046f : cave ? .006f : .018f;
                    string keyColor = mono ? "FFFFFF" : cel ? "FFE7AC" : "FFD39A";
                    key = Lamp(root.transform,ridge ? LightType.Directional : LightType.Spot,Rgb(keyColor),ridge ? (cel ? 1.4f : 1.75f) : (cave ? 44 : 100));
                    key.transform.rotation = basis * Quaternion.Euler(34,-56,0);
                    if (!ridge)
                    {
                        key.transform.position = aim + (cave ? new Vector3(-2.4f,3.4f,-2.6f) : new Vector3(-3,5,1.5f));
                        key.transform.LookAt(aim);
                        key.range = 18;
                        key.spotAngle = 105;
                        key.innerSpotAngle = 52;
                    }
                    key.shadows = LightShadows.Soft;
                    key.shadowBias = .035f;
                    key.shadowNormalBias = .16f;
                    key.GetUniversalAdditionalLightData().usePipelineSettings = false;
                    if (ridge) RenderSettings.sun = key;
                    else
                    {
                        // Open the unlit ceiling and rear arches without competing with the local key.
                        var fill = Lamp(root.transform,LightType.Directional,Rgb(mono ? "FFFFFF" : cel ? "B3D6E4" : "A2BED4"),cave ? .62f : .30f);
                        fill.transform.rotation = Quaternion.Euler(48,148,0);
                        RenderSettings.sun = fill;
                        settings["bounce"] = new {color=ColorUtility.ToHtmlStringRGB(fill.color),fill.intensity,rotation=Q(fill.transform.rotation),shadows="None"};
                    }
                    accent = Lamp(root.transform,LightType.Point,Rgb(mono ? "FFFFFF" : cave ? "ABDFFF" : "FFD6A0"), cave ? 6 : 14);
                    accent.transform.position = cave ? gem.position + new Vector3(-.5f,.75f,-.85f) : aim+basis*new Vector3(1.7f,2.2f,-2.3f);
                    accent.range = cave ? 5 : 8;
                    ApplyMaterials(originals,altar,gem,style,transient);
                    if (mono) NeutralBody(actors.RigContainer,transient);
                    var profile = ScriptableObject.CreateInstance<VolumeProfile>();
                    transient.Add(profile);
                    var volume = root.AddComponent<Volume>();
                    volume.isGlobal = true;
                    volume.priority = 100;
                    volume.sharedProfile = profile;
                    var grade = profile.Add<ColorAdjustments>(true);
                    grade.contrast.Override(cel ? 16 : 9);
                    var vignette = profile.Add<Vignette>(true);
                    vignette.intensity.Override(cel ? .09f : .17f);
                    var tone = profile.Add<Tonemapping>(true);
                    tone.mode.Override(TonemappingMode.Neutral);
                    if (style == "A") profile.Add<Bloom>(true).intensity.Override(.08f);
                    camera.GetUniversalAdditionalCameraData().renderPostProcessing = true;
                    settings["lighting"] = new {ambient,sky,keyColor,key.intensity,type=key.type.ToString(),position=V(key.transform.position),key.range,key.spotAngle,key.innerSpotAngle,rotation=Q(key.transform.rotation),key.shadowBias,key.shadowNormalBias,accentPosition=V(accent.transform.position),accentIntensity=accent.intensity,accentRange=accent.range,accentColor=ColorUtility.ToHtmlStringRGB(accent.color),fog=ColorUtility.ToHtmlStringRGB(RenderSettings.fogColor),RenderSettings.fogDensity};
                    settings["volume"] = new {contrast=grade.contrast.value,vignette=vignette.intensity.value,bloom=style=="A"?.08:0,tone="Neutral"};
                }
                using var capture = new TrailerFrameCapture(camera,1920,1080);
                var stem = Path.Combine(dir,shot+"-"+style);
                capture.Save(stem+".png",true);
                File.WriteAllText(stem+".json",JsonConvert.SerializeObject(new {shot,style,scene=ScenePath, camera=new {position=V(camera.transform.position),rotation=Q(camera.transform.rotation),camera.fieldOfView,camera.nearClipPlane,camera.farClipPlane,camera.allowHDR}, poses,feet,actors.Info,gem=gem ? V(gem.position):null,hazard,savedLighting,settings},Formatting.Indented));
                if (style == "A")
                {
                    key.shadows = LightShadows.None;
                    capture.Save(stem+"-no-shadow.png",true);
                    key.shadows = LightShadows.Soft;
                    camera.GetUniversalAdditionalCameraData().renderPostProcessing = false;
                    capture.Save(stem+"-no-volume.png",true);
                    camera.GetUniversalAdditionalCameraData().renderPostProcessing = true;
                    accent.enabled = false;
                    capture.Save(stem+"-no-accent.png",true);
                    accent.enabled = true;
                    camera.allowHDR = false;
                    capture.Save(stem+"-no-hdr.png",true);
                    camera.allowHDR = true;
                    WithoutOcclusion(capture,stem+"-no-ssao.png");
                }
            }
            finally
            {
                mechanics?.Dispose();
                views?.Dispose();
                Object.DestroyImmediate(root);
                foreach (var item in transient) Object.DestroyImmediate(item);
            }
        }

        static void WithoutOcclusion(TrailerFrameCapture capture,string path)
        {
            var data = AssetDatabase.LoadAssetAtPath<UniversalRendererData>("Assets/Settings/PC_Renderer.asset");
            var occlusion = data.rendererFeatures.Single(f => f && f.name=="ScreenSpaceAmbientOcclusion");
            bool active = occlusion.isActive;
            try
            {
                occlusion.SetActive(false);
                capture.Save(path,true);
            }
            finally { occlusion.SetActive(active); }
        }

        static Light Lamp(Transform parent,LightType type,Color color,float intensity)
        {
            var light = new GameObject("Session "+type).AddComponent<Light>();
            light.transform.SetParent(parent,false);
            light.type = type;
            light.color = color;
            light.intensity = intensity;
            return light;
        }

        internal static object SeatActors(Transform container)
        {

            var results = new List<object>();
            foreach (Transform actor in container)
            {
                // Measure the visible sole in an orthographic side plate. Imported rig meshes
                // and bones use different coordinate scales. Mask only this disposable actor.
                var probe = new GameObject("Boot silhouette").AddComponent<Camera>();
                var parts = actor.GetComponentsInChildren<Transform>();
                var layers = parts.Select(t => t.gameObject.layer).ToArray();
                var target = RenderTexture.GetTemporary(512,512,24,RenderTextureFormat.ARGB32);
                var pixels = new Texture2D(512,512,TextureFormat.RGB24,false);
                var previous = RenderTexture.active;
                try
                {
                    foreach (var part in parts) part.gameObject.layer = 31;
                    probe.enabled = false;
                    probe.orthographic = true;
                    probe.orthographicSize = .6f;
                    probe.aspect = 1;
                    probe.allowHDR = probe.allowMSAA = false;
                    probe.nearClipPlane = .1f;
                    probe.farClipPlane = 5;
                    probe.cullingMask = 1 << 31;
                    probe.clearFlags = CameraClearFlags.SolidColor;
                    probe.backgroundColor = Color.magenta;
                    probe.transform.SetPositionAndRotation(actor.position - actor.forward*2,actor.rotation);
                    probe.targetTexture = target;
                    probe.Render();
                    RenderTexture.active = target;
                    pixels.ReadPixels(new Rect(0,0,512,512),0,0);
                    var rgb = pixels.GetPixels32();
                    int index = Array.FindIndex(rgb,c => c.g > 32 || c.r < 210 || c.b < 210);
                    if (index < 512 || index >= 511*512) throw new InvalidOperationException("Boot mask is empty or clipped.");
                    float bottom = actor.position.y + ((index/512+.5f)/512-.5f)*1.2f;
                    var supports = parts.Where(t => t.name is "Foot.L" or "Foot.R")
                        .Select(t => TrailerCameraRig.Support(t.position,.55f,1.2f)).ToArray();
                    if (supports.Length!=2 || supports.Any(h => !h.collider) ||
                        Mathf.Abs(supports[0].point.y-supports[1].point.y)>.025f)
                        throw new InvalidOperationException("Uneven or missing boot support.");
                    float gap = bottom - supports.Max(hit => hit.point.y);
                    if (Mathf.Abs(gap)>.3f) throw new InvalidOperationException("Unexpected rendered boot gap "+gap);
                    actor.position -= Vector3.up*gap;
                    results.Add(new {silhouetteRow=index/512, originalBottom=bottom, originalGap=gap,
                        root=V(actor.position),lowestVisibleY=bottom-gap, support=supports.Select(h => V(h.point)).ToArray()});
                }
                finally
                {
                    for (int i=0;i<parts.Length;i++) parts[i].gameObject.layer=layers[i];
                    RenderTexture.active = previous;
                    probe.targetTexture = null;
                    RenderTexture.ReleaseTemporary(target);
                    Object.DestroyImmediate(pixels);
                    Object.DestroyImmediate(probe.gameObject);
                }
            }
            return results;
        }

        static void NeutralBody(Transform actors,List<Object> cleanup)
        {
            foreach (var r in actors.GetComponentsInChildren<Renderer>().Where(r => r.name!="Cape"))
            {
                var slots = r.sharedMaterials;
                for (int i=0;i<slots.Length;i++)
                {
                    if (!slots[i] || !slots[i].HasProperty("_BaseColor")) continue;
                    var copy = new Material(slots[i]);
                    var gray = copy.GetColor("_BaseColor").grayscale;
                    copy.SetColor("_BaseColor", new Color(gray,gray,gray));
                    slots[i] = copy;
                    cleanup.Add(copy);
                }
                r.sharedMaterials = slots;
            }
        }

        static void ApplyMaterials(Renderer[] environment,Transform altar,Transform gem,string style,List<Object> cleanup)
        {
            var lit = Shader.Find("Universal Render Pipeline/Lit");
            var copies = new Dictionary<Material,Material>();
            foreach (var r in environment.Concat(altar ? altar.GetComponentsInChildren<Renderer>() : Array.Empty<Renderer>()).Concat(gem ? gem.GetComponentsInChildren<Renderer>().Where(r => r.name!="UI_Gem_Blue") : Array.Empty<Renderer>()))
            {
                bool isAltar = altar && (r.transform.IsChildOf(altar) || r.transform.IsChildOf(gem));
                if ((!isAltar && style=="A") || !r.enabled || r is not MeshRenderer) continue;
                var slots = r.sharedMaterials;
                for (int i=0;i<slots.Length;i++)
                {
                    var source = slots[i];
                    if (!source) continue;
                    if (!copies.TryGetValue(source,out var copy))
                    {
                        var color = source.HasProperty("_BaseColor") ? source.GetColor("_BaseColor") : source.HasProperty("_Color") ? source.color : Color.gray;
                        float lightness = Mathf.Clamp01(color.grayscale);
                        copy = new Material(lit) {hideFlags=HideFlags.HideAndDontSave};
                        copy.SetColor("_BaseColor",isAltar ? Rgb(style=="B"?"555555":"514B55") :
                            style=="B" ? Color.Lerp(Rgb("353535"),Rgb("A0A0A0"),lightness) :
                            Color.Lerp(Rgb("33415C"),Rgb("7BA5A2"),Mathf.Round(lightness*3)/3));
                        copy.SetFloat("_Smoothness",.14f);
                        copies[source]=copy;
                        cleanup.Add(copy);
                    }
                    slots[i]=copy;
                }
                r.sharedMaterials=slots;
            }
        }
    }
}
