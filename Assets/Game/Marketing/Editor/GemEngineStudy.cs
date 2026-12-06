using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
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
    internal static class GemEngineStudy
    {
        static string Work => Environment.GetEnvironmentVariable("TWIN_EDGE_GEM_WORK") ?? "Marketing/Blender/Working";
        const string Scene = "Assets/Game/Level/Scenes/LevelBlockoutV3.unity";
        static float[] RGB(Color c) => new[]{c.r,c.g,c.b};
        static object MaterialData(Renderer renderer, Material m)
        {
            var block = new MaterialPropertyBlock();
            renderer.GetPropertyBlock(block);
            Color tint = block.HasColor("_BaseColor") ? block.GetColor("_BaseColor") :
                m.HasProperty("_BaseColor") ? m.GetColor("_BaseColor") : m.color;
            float Value(string prop,float fallback) => m.HasProperty(prop) ? m.GetFloat(prop) : fallback;
            var maps = new Dictionary<string,string>();
            foreach (var prop in m.GetTexturePropertyNames())
                if (m.GetTexture(prop)) maps[prop] = AssetDatabase.GetAssetPath(m.GetTexture(prop));
            var tile = m.HasProperty("_BaseMap") ? m.GetTextureScale("_BaseMap") : Vector2.one;
            return new {m.name, source=AssetDatabase.GetAssetPath(m),shader=m.shader.name, tint=RGB(tint.linear),
                metallic=Value("_Metallic",0),smoothness=Value("_Smoothness",.3f),normalStrength=Value("_BumpScale",1),
                emission=m.HasProperty("_EmissionColor") ? RGB(m.GetColor("_EmissionColor").linear) : new float[3],
                tile=new[]{tile.x,tile.y}, maps};
        }

        static object Surface(Renderer r,Vector3 origin, Transform actors)
        {
            var skin = r as SkinnedMeshRenderer;
            Mesh source = skin ? skin.sharedMesh : r.GetComponent<MeshFilter>().sharedMesh;
            var m = source;
            if (skin) { m = new Mesh(); skin.BakeMesh(m); }
            try
            {
                var normalMatrix = r.localToWorldMatrix.inverse.transpose;
                return new {path=PathOf(r.transform), actorSlot=r.transform.IsChildOf(actors.GetChild(0)) ? 0 :
                    r.transform.IsChildOf(actors.GetChild(1)) ? 1 : -1, mesh=source.name,source=AssetDatabase.GetAssetPath(source),
                    position=V(r.transform.position),rotation=Q(r.transform.rotation),scale=V(r.transform.lossyScale),
                    bounds=V(r.bounds.size), mirrored=r.localToWorldMatrix.determinant < 0,
                    vertices=m.vertices.Select(v=>V((skin ? r.transform.position+r.transform.rotation*v :
                        r.transform.TransformPoint(v))-origin)).ToArray(),
                    normals=m.normals.Select(n=>V(normalMatrix.MultiplyVector(n).normalized)).ToArray(),
                    uv=m.uv.Select(u=>new[]{u.x,u.y}).ToArray(),
                    indices=Enumerable.Range(0,m.subMeshCount).Select(i=>m.GetTriangles(i)).ToArray(),
                    materials=r.sharedMaterials.Select(mat=>MaterialData(r,mat)).ToArray()};
            }
            finally { if(skin) Object.DestroyImmediate(m); }
        }

        static Light Lamp(Transform root,string name, Vector3 position,Vector3 target,Color color,float intensity,float angle)
        {
            var l=new GameObject(name).AddComponent<Light>();
            l.transform.SetParent(root,false);
            l.transform.position=position;
            l.transform.LookAt(target);
            l.type=angle==0 ? LightType.Point : LightType.Spot;
            l.range=angle==0 ? 4 : 45;
            l.spotAngle=Mathf.Max(1,angle);
            l.innerSpotAngle=l.spotAngle*.65f;
            l.color=color;
            l.intensity=intensity;
            l.shadows=LightShadows.Soft;
            l.shadowBias=.018f;
            l.shadowNormalBias=.08f;
            return l;
        }

        public static void Capture()
        {
            if (!Application.isBatchMode || SystemInfo.graphicsDeviceType!=GraphicsDeviceType.Direct3D11)
                throw new InvalidOperationException("Run from the D3D11 batch editor.");
            Directory.CreateDirectory(Work);
            var scene=EditorSceneManager.OpenScene(Scene);
            var landing=Roots<Transform>(scene).Single(t=>t.name=="JointSealLanding");
            var config=landing.GetComponentInParent<FortressSectionV3>().config;
            var mark=config.origin+config.seal;
            foreach(Transform t in landing.parent)
                if(t.name.StartsWith("Timed_") || t.name is "GemReservation" or "SealInteractionA" or "SealInteractionB")
                    t.gameObject.SetActive(false);
            foreach(var label in Roots<TextMesh>(scene)) label.GetComponent<Renderer>().enabled=false;
            foreach(var l in Roots<Light>(scene)) l.enabled=false;
            foreach(var v in Roots<Volume>(scene)) v.enabled=false;
            var root=new GameObject("R2 staged still").transform;
            var camera=new GameObject("Lens").AddComponent<Camera>();
            camera.enabled=false;
            camera.aspect=16f/9;
            camera.allowHDR=true;
            camera.nearClipPlane=.05f;
            camera.farClipPlane=140;
            camera.clearFlags=CameraClearFlags.SolidColor;
            camera.backgroundColor=new Color(.064f,.079f,.104f);
            RenderSettings.fog=false;
            RenderSettings.ambientMode=AmbientMode.Flat;
            RenderSettings.ambientLight=new Color(.21f,.23f,.28f);
            var altar=CinematicConceptCapture.Model(root,"FIX_GEM_ALTAR_01",mark+Vector3.up*.52f,new Vector3(2.1f,1.04f,2.1f));
            var gem=CinematicConceptCapture.Model(root,"ITEM_GEM_01",mark+Vector3.up*1.45f,Vector3.one*.85f);
            var crystal=gem.GetComponentsInChildren<Renderer>().Single(r=>r.name=="UI_Gem_Blue").bounds.center;
            Physics.SyncTransforms();
            using var actors=new TrailerActors(mark,Quaternion.identity,new JObject{
                ["actorSpacing"]=1.16,["actorForward"]=-.56,["actorStagger"]=1.28,["facePoint"]=JArray.FromObject(V(mark))});
            var idle=AssetDatabase.LoadAssetAtPath<AnimationClip>("Assets/06_Character_Animation_Test/Animations/Idle.anim");
            var pickup=AssetDatabase.LoadAllAssetsAtPath(AssetDatabase.FindAssets("CHAR_PLAYER_BASE_01 t:Model")
                .Select(AssetDatabase.GUIDToAssetPath).Single()).OfType<AnimationClip>()
                .FirstOrDefault(c=>c.name.EndsWith("PickUp",StringComparison.OrdinalIgnoreCase));
            var near=actors.RigContainer.GetChild(0);
            (pickup ? pickup : idle).SampleAnimation(near.gameObject,pickup ? pickup.length*.22f : .4f);
            idle.SampleAnimation(actors.RigContainer.GetChild(1).gameObject,.63f);
            var feet=CinematicLookDevelopment.SeatActors(actors.RigContainer);
            // At this scale the orthographic boot raster resolves about 2.3 mm.
            // Seat the sampled mesh soles exactly on the verified level landing.
            var soleAdjustments = new List<float>();
            foreach (Transform actor in actors.RigContainer)
            {
                var body=actor.GetComponentInChildren<SkinnedMeshRenderer>();
                var baked=new Mesh();
                try
                {
                    body.BakeMesh(baked);
                    float sole=baked.vertices.Min(v=>(body.transform.position+body.transform.rotation*v).y);
                    float correction=landing.GetComponent<Collider>().bounds.max.y-sole;
                    if (Mathf.Abs(correction)>.01f) throw new InvalidOperationException("Inspect sole transfer.");
                    actor.position+=Vector3.up*correction;
                    soleAdjustments.Add(correction);
                }
                finally { Object.DestroyImmediate(baked); }
            }
            Lamp(root,"Key",mark+new Vector3(-2.3f,4,1),crystal,new Color(1,.81f,.66f),66,70);
            Lamp(root,"Edge",mark+new Vector3(3.3f,3.4f,2.4f),mark+Vector3.up,new Color(1,.66f,.41f),95,70);
            Lamp(root,"Fill",mark+new Vector3(.6f,3,-3),crystal,new Color(.64f,.77f,1),16,92);
            var glow=Lamp(root,"Gem bounce",crystal+new Vector3(0,.10f,-.18f),mark,new Color(.18f,.56f,1),2.4f,0);
            var sun=Lamp(root,"Vault",mark+new Vector3(5,6,8),mark,new Color(.59f,.69f,.86f),.46f,60);
            sun.type=LightType.Directional;
            RenderSettings.sun=sun;
            var profile=ScriptableObject.CreateInstance<VolumeProfile>();
            var volume=root.gameObject.AddComponent<Volume>();
            volume.isGlobal=true;
            volume.priority=100;
            volume.sharedProfile=profile;
            profile.Add<Bloom>(true).intensity.Override(.09f);
            profile.Add<Tonemapping>(true).mode.Override(TonemappingMode.Neutral);
            var post=camera.GetUniversalAdditionalCameraData();
            post.renderPostProcessing=true;
            var cameras=new List<object>();
            var visible=new HashSet<Renderer>();
            var offsets=new[]{new Vector3(-.75f,1.95f,-1.62f),new Vector3(-.56f,1.94f,-3.05f),new Vector3(.65f,.96f,-2.92f)};
            var targets=new[]{crystal,mark+new Vector3(.02f,1.32f,.1f),mark+new Vector3(0,1.54f,0)};
            var fovs=new[]{32f,43f,50f};
            var selected=Environment.GetEnvironmentVariable("TWIN_EDGE_GEM_SHOT");
            for(int i=0;i<3;i++)
            {
                var id=$"D0{i+1}";
                bool final=id==selected;
                if (!string.IsNullOrEmpty(selected) && !final) continue;
                camera.transform.position=mark+offsets[i];
                camera.transform.LookAt(targets[i]);
                camera.fieldOfView=fovs[i];
                var planes=GeometryUtility.CalculateFrustumPlanes(camera);
                foreach(var r in Roots<MeshRenderer>(scene))
                    if(r.enabled && IsBackground(r.name) &&
                       GeometryUtility.TestPlanesAABB(planes,r.bounds)) visible.Add(r);
                cameras.Add(new {id,position=V(offsets[i]),target=V(targets[i]-mark),rotation=Q(camera.transform.rotation),fov=fovs[i]});
                var stem=Path.Combine(Work,final ? "Unity-"+id+"-final" : "Unity-"+id);
                using var frame=new TrailerFrameCapture(camera,final ? 1920 : 768,final ? 1080 : 432);
                var timer=Stopwatch.StartNew();
                frame.Save(stem+".png",true);
                File.WriteAllText(stem+".json",JsonConvert.SerializeObject(new {seconds=timer.Elapsed.TotalSeconds,
                    unityAllocatedBytes=UnityEngine.Profiling.Profiler.GetTotalAllocatedMemoryLong()}));
                if (final)
                {
                    post.renderPostProcessing=false;
                    frame.Save(stem+"-raw.png",true);
                    post.renderPostProcessing=true;
                    glow.enabled=false;
                    frame.Save(stem+"-unlit-gem.png",true);
                    glow.enabled=true;
                }
            }
            var renderers=visible.Cast<Renderer>().Concat(actors.RigContainer.GetComponentsInChildren<Renderer>())
                .Concat(altar.GetComponentsInChildren<Renderer>()).Concat(gem.GetComponentsInChildren<Renderer>());
            File.WriteAllText(Path.Combine(Work,"stage.json"),JsonConvert.SerializeObject(new {scene=Scene,
                origin=V(mark),gem=V(crystal-mark),feet,soleAdjustments, pickup=pickup ? pickup.name : null,cameras,
                surfaces=renderers.Select(r=>Surface(r,mark,actors.RigContainer)).ToArray()}));
        }

        // Export the visible terrace and its facing ridge for the travelling two-shot.
        public static void ExportProductionRidge()
        {
            if (!Application.isBatchMode) throw new InvalidOperationException("Use the batch editor.");
            var scene = EditorSceneManager.OpenScene(Scene);
            Physics.SyncTransforms();
            var peaks = Roots<Transform>(scene).Where(t => t.name == "Peak_27" || t.name == "Peak_24")
                .ToDictionary(t => t.name, t => t.position);
            var basis = Quaternion.LookRotation(Vector3.ProjectOnPlane(peaks["Peak_24"] - peaks["Peak_27"], Vector3.up));
            var lip = TrailerCameraRig.Support(peaks["Peak_27"] + basis * new Vector3(12, 0, 16), 35, 100);
            if (!lip.collider || lip.normal.y < .999f) throw new InvalidOperationException("Terrace support changed.");
            var mark = lip.point;
            var r = Roots<MeshRenderer>(scene).Single(x => x.name == "Mountain_ConnectedGeology");
            var mesh = r.GetComponent<MeshFilter>().sharedMesh;
            var world = mesh.vertices.Select(v => r.transform.TransformPoint(v) - mark).ToArray();
            var normal = mesh.normals;
            var uv = mesh.uv;
            var lookup = new Dictionary<int,int>();
            var source = new List<int>();
            var indices = new List<int[]>();
            for (int slot = 0; slot < mesh.subMeshCount; ++slot)
            {
                var subset = new List<int>();
                var tri = mesh.GetTriangles(slot);
                for (int t = 0; t < tri.Length; t += 3)
                {
                    var local = Quaternion.Inverse(basis) * ((world[tri[t]] + world[tri[t+1]] + world[tri[t+2]]) / 3);
                    // Three-quarter views face left of the walking axis. Retain the opposing
                    // slopes intersecting the swept camera cone, including the far silhouette.
                    var along = local.z * .90f - local.x * .436f;
                    var across = local.z * .436f + local.x * .90f;
                    if (along < -25 || along > 340 || Mathf.Abs(across) > 30 + Mathf.Max(0, along) * .84f) continue;
                    for (int k = t; k < t + 3; ++k)
                    {
                        int original = tri[k];
                        if (!lookup.TryGetValue(original, out int reduced))
                        {
                            reduced = source.Count;
                            source.Add(original);
                            lookup.Add(original, reduced);
                        }
                        subset.Add(reduced);
                    }
                }
                indices.Add(subset.ToArray());
            }
            if (source.Count == 0 || source.Count == world.Length) throw new InvalidOperationException("Inspect ridge selection.");
            var surface = new {path=PathOf(r.transform),actorSlot=-1,mesh=mesh.name,
                source=AssetDatabase.GetAssetPath(mesh),mirrored=r.localToWorldMatrix.determinant<0,
                vertices=source.Select(i=>V(world[i])),normals=source.Select(i=>V(r.localToWorldMatrix.inverse.transpose.MultiplyVector(normal[i]).normalized)),
                uv=uv.Length == 0 ? Array.Empty<float[]>() : source.Select(i=>new[]{uv[i].x,uv[i].y}).ToArray(),indices, materials=r.sharedMaterials.Select(m=>MaterialData(r,m))};
            var stage = new {scene=Scene, origin=V(mark), forward=V(basis*Vector3.forward), surfaces=new[]{surface}};
            string output = "Marketing/Blender/Working/Production/ridge.json";
            Directory.CreateDirectory(Path.GetDirectoryName(output));
            File.WriteAllText(output, JsonConvert.SerializeObject(stage));
        }

        // Structures hit by camera rays across the D02 plate, plus the adjoining shelves.
        static bool IsBackground(string name) => name is "JointSealLanding" or "Ceiling" or "BedrockAroundCavity"
            or "FacetedCavernWalls" or "LandingSurface" or "OppositeSwitch_A1" or "OppositeSwitch_A2" or "OppositeSwitch_B2";
    }
}
