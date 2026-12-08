using System;
using System.Linq;
using System.Reflection;
using Newtonsoft.Json.Linq;
using TwinEdge.Levels;
using TwinEdge.Levels.Editor;
using UnityEngine;
using UnityEngine.SceneManagement;
using static TwinEdge.Marketing.Editor.TrailerCaptureDirector;
using Object = UnityEngine.Object;

namespace TwinEdge.Marketing.Editor
{
    internal sealed class TrailerCameraRig : IDisposable
    {
        const BindingFlags StaticInternal = BindingFlags.Static | BindingFlags.NonPublic;
        readonly Camera camera;
        readonly Vector3 target, start, end;
        readonly float orbit;
        readonly string easing;
        readonly TrailerActors actors;
        Vector3? previous;

        internal object Anchor { get; }
        internal object Motion => new { start = V(start), end = V(end), lookTarget = V(target), orbitDegrees = orbit, easing, roll = 0 };
        internal object ActorInfo => actors?.Info ?? Array.Empty<object>();
        internal string[] Costumes => actors?.Costumes ?? Array.Empty<string>();

        internal TrailerCameraRig(Scene level, Camera camera, JToken shot, JToken settings)
        {
            this.camera = camera;
            easing = (string)shot["camera"]["easing"];
            if (easing != "linear" && easing != "easeInOut") throw new ArgumentException("Unknown path easing: " + easing);
            string anchorId = (string)shot["anchorId"];
            var transforms = Roots<Transform>(level).ToArray();
            Transform Find(string name) => transforms.Single(t => t.name == name);
            Transform anchor;
            object reference = null;
            orbit = (float?)settings["orbitDegrees"] ?? 0;
            if (anchorId == "spawn")
            {
                anchor = Find("InitialSpawn");
                var trail = Find("TrailEntrance");
                var forward = Vector3.ProjectOnPlane(trail.position - anchor.position, Vector3.up).normalized;
                var basis = Quaternion.LookRotation(forward);
                actors = new TrailerActors(anchor.position, basis, settings);
                target = actors.Center + basis * ReadVector(settings["lookOffset"]);
                start = actors.Center + basis * ReadVector(settings["startOffset"]);
                end = actors.Center + basis * ReadVector(settings["endOffset"]);
                reference = new { trailObjectPath = PathOf(trail), trailPosition = V(trail.position), direction = V(forward) };
            }
            else
            {
                var allRenderers = Roots<MeshRenderer>(level).Where(r => r.enabled).ToArray();
                Renderer[] renderers;
                switch (anchorId)
                {
                    case "ridge":
                        anchor = Find("Mountain_ConnectedGeology");
                        renderers = allRenderers.Where(r => r.GetComponentInParent<MountainSectionV3>()).Cast<Renderer>().ToArray();
                        break;
                    case "canyon":
                        anchor = Find("LowerCheckpoint");
                        renderers = allRenderers.Where(r => r.GetComponentInParent<ValleySectionV3>()?.part == ValleyPartV3.CanyonDescent)
                            .Cast<Renderer>().ToArray();
                        break;
                    case "castleFront":
                        anchor = Find("GateLintel");
                        renderers = allRenderers.Where(r => r.GetComponentInParent<FortressSectionV3>() is { } section &&
                            (section.part == FortressPartV3.CastleExterior || section.part == FortressPartV3.CastleInterior) ||
                            r.GetComponentInParent<TrapCorridorLayoutV3>()).Cast<Renderer>().ToArray();
                        break;
                    default: throw new InvalidOperationException("Unsupported anchor: " + anchorId);
                }
                Bounds box = renderers[0].bounds;
                foreach (var renderer in renderers) box.Encapsulate(renderer.bounds);
                var officialRotation = anchorId == "ridge" ? Quaternion.Euler(38, -26, 0) :
                    LevelViewCamera.Rotation(LevelViewMode.Perspective, false);
                camera.transform.rotation = officialRotation;
                float originalFov = camera.fieldOfView;
                float originalAspect = camera.aspect;
                camera.aspect = 1.5f;
                camera.fieldOfView = 42;
                var (officialDistance, officialTarget) = Frame(camera, anchorId, renderers, box);
                Vector3 officialPosition = officialTarget - camera.transform.forward * officialDistance;
                var official = new { position = V(officialPosition), rotation = Q(officialRotation), lookTarget = V(officialTarget),
                    verticalFov = 42, aspect = 1.5, nearClip = .1, farClip = officialDistance + box.extents.magnitude * 1.25f + 10 };
                reference = official;
                camera.fieldOfView = originalFov;
                camera.aspect = originalAspect;
                var center = anchor.position;
                var basis = officialRotation;
                if (anchorId == "ridge")
                {
                    var peak = Find((string)settings["targetMarker"]);
                    center = peak.position;
                    basis = Quaternion.LookRotation(Vector3.ProjectOnPlane(peak.position - Find("Start").position, Vector3.up));
                    reference = new { official, targetObjectPath = PathOf(peak), targetPosition = V(peak.position) };
                }
                if (anchorId == "canyon")
                {
                    var stairs = Find("Canyon Stone Stairway").GetComponent<Renderer>();
                    var dock = Find("LowerDock");
                    basis = Quaternion.LookRotation(Vector3.ProjectOnPlane(anchor.position - stairs.bounds.center, Vector3.up));
                    reference = new { official, stairObjectPath = PathOf(stairs.transform), stairBoundsCenter = V(stairs.bounds.center),
                        dockObjectPath = PathOf(dock), dockPosition = V(dock.position) };
                }
                if (anchorId == "castleFront")
                {
                    var approach = Find("CastleEntranceReservation");
                    basis = Quaternion.LookRotation(Vector3.ProjectOnPlane(anchor.position - approach.position, Vector3.up));
                    reference = new { official, approachObjectPath = PathOf(approach), approachPosition = V(approach.position) };
                }
                target = center + basis * ReadVector(settings["lookOffset"]);
                start = target + basis * ReadVector(settings["startOffset"]);
                end = target + basis * ReadVector(settings["endOffset"]);
            }

            var ground = Support(anchor.position, 1200, 2400);
            Anchor = new { id = anchorId, scenePath = level.path, objectPath = PathOf(anchor),
                worldPosition = V(anchor.position), worldRotation = Q(anchor.rotation),
                supportHeight = ground.collider ? (float?)ground.point.y : null, reference };
        }

        static (float distance, Vector3 target) Frame(Camera camera, string anchorId, Renderer[] renderers, Bounds box)
        {
            // The official still tool owns these fit calculations and retains its own rendering and publishing entry points.
            var method = typeof(LatestMapScreenshots).GetMethod(anchorId == "ridge" ? "FrameMountain" : "Frame", StaticInternal);
            if (method == null) throw new InvalidOperationException("Missing official camera framing method.");
            object[] args = anchorId == "ridge" ? new object[] { camera, renderers, null } : new object[] { camera, box };
            float distance = (float)method.Invoke(null, args);
            return (distance, anchorId == "ridge" ? (Vector3)args[2] : box.center);
        }

        internal object Sample(int frame, int fps, int totalFrames)
        {
            double time = (double)frame / fps;
            float t = (float)(time * fps / (totalFrames - 1));
            if (easing == "easeInOut") t = t * t * (3 - 2 * t);

            var point = Vector3.Lerp(start, end, t);
            if (orbit != 0)
                point = target + Quaternion.AngleAxis(Mathf.Lerp(orbit, 0, t), Vector3.up) * (point - target);
            var rotation = Quaternion.LookRotation(target - point, Vector3.up);
            camera.transform.SetPositionAndRotation(point, rotation);
            var near = camera.nearClipPlane;
            float halfHeight = near * Mathf.Tan(camera.fieldOfView * .5f * Mathf.Deg2Rad);
            float radius = Mathf.Sqrt(near * near + halfHeight * halfHeight * (1 + camera.aspect * camera.aspect));
            if (Physics.CheckSphere(point, radius, ~0, QueryTriggerInteraction.Ignore))
                throw new InvalidOperationException($"Camera body or near plane intersects geometry at frame {frame}: {point}.");
            if (previous.HasValue)
            {
                var delta = point - previous.Value;
                if (delta.sqrMagnitude > 0.000001f && Physics.SphereCast(previous.Value, radius, delta.normalized,
                        out var hit, delta.magnitude, ~0, QueryTriggerInteraction.Ignore))
                    throw new InvalidOperationException($"Camera sweep hit {hit.collider.name} at frame {frame}.");
            }
            previous = point;
            var support = Support(point, 0, camera.farClipPlane);
            var actorPoses = actors?.Sample(time, camera);
            return new { position = V(point), rotation = Q(rotation), lookTarget = V(target),
                verticalFov = camera.fieldOfView, nearClip = near, farClip = camera.farClipPlane,
                supportHeight = support.collider ? (float?)support.point.y : null, cameraCollision = "CLEAR", actorPoses };
        }

        internal static RaycastHit Support(Vector3 point, float above, float distance)
        {
            Physics.Raycast(point + Vector3.up * above, Vector3.down, out var result, distance, ~0, QueryTriggerInteraction.Ignore);
            return result;
        }

        static Vector3 ReadVector(JToken token)
        {
            var values = token.Values<float>().ToArray();
            return new Vector3(values[0], values[1], values[2]);
        }

        public void Dispose() => actors?.Dispose();
    }

    internal sealed class TrailerActors : IDisposable
    {
        const string PlayerPath = "Assets/Game/Gameplay/Prefabs/V3NetworkPlayer.prefab";
        readonly GameObject container;
        readonly GameObject[] visuals = new GameObject[2];
        readonly Renderer[][] renderers = new Renderer[2][];
        readonly Transform[][] feet = new Transform[2][];
        readonly RaycastHit[] supports = new RaycastHit[2];
        readonly AnimationClip clip;

        internal Transform RigContainer => container.transform;

        internal Vector3 Center => (visuals[0].transform.position + visuals[1].transform.position) * .5f;
        internal string[] Costumes => new[] { "Cape index 0", "Cape index 3" };
        internal object Info { get; }

        internal TrailerActors(Vector3 spawn, Quaternion direction, JToken settings)
        {
            var prefab = UnityEditor.AssetDatabase.LoadAssetAtPath<GameObject>(PlayerPath);
            var source = prefab.GetComponent<TwinEdge.Gameplay.GameplayCharacter>().animator;
            var controller = source.runtimeAnimatorController;
            var walk = controller.animationClips.Single(c => c.name == "Walk");
            clip = controller.animationClips.Single(c => c.name == "Idle");
            container = new GameObject("Trailer actors") { hideFlags = HideFlags.HideAndDontSave };
            try
            {
                container.SetActive(false);
                var cape = typeof(TwinEdge.Gameplay.GameplayCharacter).GetMethod("ApplyCapeAppearance", BindingFlags.Static | BindingFlags.NonPublic);
                if (cape == null) throw new InvalidOperationException("Cannot resolve the production cape palette.");
                for (int i = 0; i < 2; i++)
                {
                    var placement = spawn + direction * new Vector3(i == 0 ? -(float)settings["actorSpacing"] : (float)settings["actorSpacing"],
                        0, (float)settings["actorForward"] + i * (float)settings["actorStagger"]);
                    var hit = TrailerCameraRig.Support(placement, 1.5f, 4);
                    if (!hit.collider || hit.normal.y < .68f)
                        throw new InvalidOperationException("Missing walkable saved support for actor " + i + " at " + placement);
                    supports[i] = hit;
                    var visual = visuals[i] = Object.Instantiate(source.gameObject, container.transform, false);
                    var facing = direction;
                    if (settings["facePoint"] is JArray target)
                    {
                        var delta = new Vector3((float)target[0], hit.point.y, (float)target[2]) - hit.point;
                        facing = Quaternion.LookRotation(delta);
                    }
                    visual.transform.SetPositionAndRotation(hit.point, facing);
                    foreach (var component in visual.GetComponentsInChildren<Component>(true))
                        if (component is MonoBehaviour || component is Collider || component is Rigidbody ||
                            component is AudioSource || component is AudioListener || component is Camera)
                            Object.DestroyImmediate(component);
                    var animator = visual.GetComponent<Animator>();
                    animator.applyRootMotion = false;
                    animator.enabled = false;
                    renderers[i] = visual.GetComponentsInChildren<Renderer>();
                    feet[i] = visual.GetComponentsInChildren<Transform>().Where(t => t.name is "Foot.L" or "Foot.R").ToArray();
                    if (feet[i].Length != 2) throw new InvalidOperationException("Missing production foot bones.");
                    var mesh = renderers[i].OfType<MeshRenderer>().Single(r => r.name == "Cape");
                    cape.Invoke(null, new object[] { mesh, new MaterialPropertyBlock(), (byte)(i == 0 ? 0 : 3) });
                }
                container.SetActive(true);
                Info = Enumerable.Range(0, 2).Select(i => new
                {
                    slot = i, alias = i == 0 ? "A" : "B", prefab = PlayerPath,
                    rig = source.name, controller = UnityEditor.AssetDatabase.GetAssetPath(controller),
                    clip = UnityEditor.AssetDatabase.GetAssetPath(clip), clipLength = clip.length,
                    walkCandidate = UnityEditor.AssetDatabase.GetAssetPath(walk), walkRootMotion = walk.hasRootCurves || walk.hasMotionCurves,
                    appliedRootMotion = false, movementMeters = 0, fallback = "Production Idle",
                    fallbackReason = "Walk is in-place with root motion disabled in the production Animator. The saved entrance slopes across the two marks; Idle preserves stance without staging artificial walk translation.",
                    supportHeight = supports[i].point.y,
                    supportObjectPath = PathOf(supports[i].collider.transform),
                    materials = renderers[i].SelectMany(r => r.sharedMaterials).Where(m => m).Select(UnityEditor.AssetDatabase.GetAssetPath).Distinct().ToArray()
                }).ToArray();
            }
            catch
            {
                Dispose();
                throw;
            }
        }

        internal object Sample(double time, Camera camera, bool allowLowerCrop = false)
        {
            var result = new object[2];
            for (int i = 0; i < 2; i++)
            {
                float phase = (float)((time + i * .23) % clip.length);
                clip.SampleAnimation(visuals[i], phase);
                var bounds = renderers[i][0].bounds;
                foreach (var renderer in renderers[i]) bounds.Encapsulate(renderer.bounds);
                for (int x = -1; x <= 1; x += 2)
                for (int y = -1; y <= 1; y += 2)
                for (int z = -1; z <= 1; z += 2)
                {
                    var vp = camera.WorldToViewportPoint(bounds.center + Vector3.Scale(bounds.extents, new Vector3(x, y, z)));
                    if (vp.z <= camera.nearClipPlane || vp.z >= camera.farClipPlane ||
                        vp.x < .015f || vp.x > .985f || (!allowLowerCrop && vp.y < .015f) || vp.y > .985f)
                        throw new InvalidOperationException($"Actor {i} leaves frame at t={time:F3}, viewport {vp}.");
                }
                var mid = bounds.center;
                if (Physics.Linecast(camera.transform.position, mid, out var obstruction, ~0, QueryTriggerInteraction.Ignore))
                    throw new InvalidOperationException($"Actor {i} is obscured by {obstruction.collider.name} at t={time:F3}.");
                result[i] = new { slot = i, position = V(visuals[i].transform.position), rotation = Q(visuals[i].transform.rotation),
                    clipTime = phase, supportHeight = supports[i].point.y, feet = feet[i].Select(t => V(t.position)).ToArray() };
            }
            return result;
        }

        public void Dispose() => Object.DestroyImmediate(container);
    }
}
