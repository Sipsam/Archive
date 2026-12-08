#if UNITY_EDITOR || DEVELOPMENT_BUILD
using System.Collections;
using System;
using System.Linq;
using TwinEdge.Presentation;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.Rendering;

namespace TwinEdge.Gameplay
{
    internal static class CameraFixture
    {
        internal static bool Enabled => Array.IndexOf(Environment.GetCommandLineArgs(), "-v3FixturePerspective") >= 0;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Apply()
        {
            var args = Environment.GetCommandLineArgs();
            int index = Array.IndexOf(args, "-v3FixturePerspective");
            if (index >= 0 && index + 1 < args.Length)
                LocalPresentationSettings.PrefersFirstPerson = args[index + 1] == "first";
        }
    }

    internal sealed partial class PresentationRelaySmoke
    {
        IEnumerator CheckCameraPerspectives(GameplayCharacter owner, Keyboard keys)
        {
            var lens = game.standbyCamera;
            var rig = lens.GetComponent<ThirdPersonCamera>();
            var movement = owner.GetComponent<PlayerMovement>();
            var mouse = InputSystem.AddDevice<Mouse>();
            mouse.MakeCurrent();
            LocalPresentationSettings.PrefersFirstPerson = false;
            LocalPresentationSettings.FirstFov = 65;
            LocalPresentationSettings.ThirdFov = 60;
            LocalPresentationSettings.FirstMousePercent = LocalPresentationSettings.ThirdMousePercent = 100;
            yield return Delay(.2f);
            CheckListener(lens.name);
            var intent = rig.IntentRotation;
            movement.GetMovementAxes(out var forward, out var right);
            float requestedAt = Time.unscaledTime;
            yield return SwitchCamera(keys, lens, 65);
            float elapsed = Time.unscaledTime - requestedAt;
            // The graphics regression includes background D3D11 windows with long presented frames.
            if (graphicsComparison != "regression")
                Require(elapsed >= .13f && elapsed < .32f, $"switch settled in {elapsed:F3}s");
            Debug.Log($"CAMERA_VIEW firstFov={lens.fieldOfView:F1} firstTransitionSeconds={elapsed:F3}");
            Require(rig.ShowsFirstPerson && Quaternion.Angle(intent, rig.IntentRotation) < .01f,
                "first-person switch keeps yaw and pitch");
            movement.GetMovementAxes(out var newForward, out var newRight);
            Require(Vector3.Distance(forward, newForward) < .001f && Vector3.Distance(right, newRight) < .001f,
                "first-person switch keeps planar gameplay axes");

            var ownerBody = owner.GetComponentsInChildren<SkinnedMeshRenderer>(true).Single(body => body.name == "Owner first-person body");
            var originalBody = ownerBody.transform.parent.GetComponent<SkinnedMeshRenderer>();
            var remote = FindObjectsByType<GameplayCharacter>(FindObjectsSortMode.None).Single(peer => peer != owner);
            var remoteBody = remote.GetComponentInChildren<SkinnedMeshRenderer>();
            Require(ownerBody.enabled && originalBody.shadowCastingMode == ShadowCastingMode.ShadowsOnly &&
                remoteBody.shadowCastingMode == ShadowCastingMode.On &&
                remote.GetComponentsInChildren<SkinnedMeshRenderer>(true).Length == 1, "owner body and regular remote rig");
            Require(View("First-person crosshair").activeInHierarchy, "center dot in first person");
            yield return PresentationMetrics.Sample(folder, Role, "first-person");
            if (host) yield return CaptureSettingsView("FirstPersonForward", lens);
            if (host)
            {
                InputSystem.QueueStateEvent(mouse, new MouseState { delta = new Vector2(0, -600) });
                yield return null;
                yield return new WaitForEndOfFrame();
                Debug.Log($"CAMERA_BODY pitch={lens.transform.eulerAngles.x:F1} eyeFromFeet={lens.transform.position - owner.transform.position:F3} skinBounds={ownerBody.bounds.size:F3}");
                yield return CaptureSettingsView("FirstPersonBody", lens);
                if (capture)
                {
                    keys.MakeCurrent();
                    InputSystem.QueueStateEvent(keys, new KeyboardState(Key.W));
                    yield return Delay(.25f);
                    using var target = new CaptureTarget(Root.Canvas, lens, 1600, 900);
                    yield return new WaitForEndOfFrame();
                    target.Save(System.IO.Path.Combine(folder, "host-FirstPersonBodyWalk-1600x900.png"));
                    InputSystem.QueueStateEvent(keys, new KeyboardState());
                    yield return null;
                }
                rig.FaceInitialSpawn(owner.transform.rotation);
            }

            foreach (int angle in new[] { 50, 90, 65 })
            {
                LocalPresentationSettings.FirstFov = angle;
                yield return new WaitForEndOfFrame();
                Require(Mathf.Abs(lens.fieldOfView - angle) < .01f, $"first-person vertical FOV {lens.fieldOfView:F0}");
                Debug.Log($"CAMERA_FOV first={lens.fieldOfView:F1}");
            }
            yield return CheckPerspectiveSensitivity(mouse, rig, true);
            yield return Press(keys, Key.M);
            Require(View("Detailed map").activeInHierarchy && !View("First-person crosshair").activeInHierarchy, "map hides center dot");
            yield return Press(keys, Key.V);
            Require(LocalPresentationSettings.PrefersFirstPerson, "map consumes V");
            keys.MakeCurrent();
            InputSystem.QueueStateEvent(keys, new KeyboardState(Key.Escape, Key.V));
            yield return Delay(.1f);
            InputSystem.QueueStateEvent(keys, new KeyboardState());
            yield return Delay(.1f);
            Require(!Root.HasModal && LocalPresentationSettings.PrefersFirstPerson &&
                Mathf.Abs(lens.fieldOfView - 65) < .01f && lens.cullingMask != 0, "map close blocks V and restores world/FOV");

            int originalEffect = LocalPresentationSettings.EffectPercent;
            LocalPresentationSettings.EffectPercent = LocalPresentationSettings.ShakePercent = 100;
            Vector3 relativeBefore = lens.transform.position - owner.transform.position;
            var intentBeforeShake = rig.IntentRotation;
            rig.PlayImpact(owner, .055f);
            float deadline = Time.unscaledTime + .22f;
            float observed = 0;
            while (Time.unscaledTime < deadline)
            {
                yield return new WaitForEndOfFrame();
                float delta = lens.transform.position.y - owner.transform.position.y - relativeBefore.y;
                observed = Mathf.Max(observed, Mathf.Abs(delta));
                yield return null;
            }
            Require(observed > .002f && observed < .025f && Quaternion.Angle(intentBeforeShake, rig.IntentRotation) < .01f,
                $"render shake moved lens {observed:F5}m with unchanged intent");
            Debug.Log($"CAMERA_SHAKE applied={observed:F6} intentAngle={Quaternion.Angle(intentBeforeShake, rig.IntentRotation):F3}");
            foreach (var (effect, shake) in new[] { (100, 100), (100, 50), (50, 50), (0, 100), (100, 0) })
            {
                LocalPresentationSettings.EffectPercent = effect;
                LocalPresentationSettings.ShakePercent = shake;
                float offset = rig.SampleShake(.25f);
                float expected = .055f * .75f * .35f * effect / 100f * shake / 100f;
                Require(Mathf.Abs(offset - expected) < .00001f, $"first-person shake {effect}/{shake}: {offset:F6}m");
                Debug.Log($"CAMERA_SHAKE effect={effect} shake={shake} firstOffset={offset:F6}");
            }
            LocalPresentationSettings.EffectPercent = originalEffect;
            yield return SwitchCamera(keys, lens, 60);
            Require(!ownerBody.enabled && originalBody.shadowCastingMode == ShadowCastingMode.On &&
                !View("First-person crosshair").activeInHierarchy, "third-person full body restored and center dot hidden");
            foreach (int angle in new[] { 45, 90, 60 })
            {
                LocalPresentationSettings.ThirdFov = angle;
                yield return new WaitForEndOfFrame();
                Require(Mathf.Abs(lens.fieldOfView - angle) < .01f, $"third-person vertical FOV {lens.fieldOfView:F0}");
                Debug.Log($"CAMERA_FOV third={lens.fieldOfView:F1}");
            }
            yield return CheckPerspectiveSensitivity(mouse, rig, false);
            rig.FaceInitialSpawn(owner.transform.rotation);
            yield return new WaitForEndOfFrame();
            yield return PresentationMetrics.Sample(folder, Role, "third-person");
            if (host) yield return CaptureSettingsView("ThirdPersonForward", lens);
            yield return CheckInterruptedCameraSwitch(keys, lens, owner);
            var cameraCount = FindObjectsByType<Camera>(FindObjectsInactive.Include, FindObjectsSortMode.None).Length;
            var listenerCount = FindObjectsByType<AudioListener>(FindObjectsInactive.Include, FindObjectsSortMode.None).Length;
            for (int i = 0; i < 20; i++)
            {
                yield return SwitchCamera(keys, lens, 65);
                yield return SwitchCamera(keys, lens, 60);
            }
            Require(cameraCount == FindObjectsByType<Camera>(FindObjectsInactive.Include, FindObjectsSortMode.None).Length &&
                listenerCount == FindObjectsByType<AudioListener>(FindObjectsInactive.Include, FindObjectsSortMode.None).Length &&
                owner.GetComponentsInChildren<SkinnedMeshRenderer>(true).Length == 2 &&
                ownerBody == owner.GetComponentsInChildren<SkinnedMeshRenderer>(true).Single(body => body.name == ownerBody.name),
                "20 round trips reuse the camera, listener and one owner body");
            CheckListener(lens.name);
            LocalPresentationSettings.FirstFov = host ? 78 : 63;
            LocalPresentationSettings.ThirdFov = host ? 57 : 61;
            LocalPresentationSettings.FirstMousePercent = host ? 126 : 72;
            LocalPresentationSettings.ThirdMousePercent = host ? 73 : 117;
            LocalPresentationSettings.ShakePercent = host ? 35 : 65;
            if (host) yield return SwitchCamera(keys, lens, 78);
            InputSystem.RemoveDevice(mouse);
        }

        IEnumerator CheckPerspectiveSensitivity(Mouse mouse, ThirdPersonCamera rig, bool first)
        {
            foreach (int percent in new[] { 10, 100, 200 })
            {
                if (first) LocalPresentationSettings.FirstMousePercent = percent;
                else LocalPresentationSettings.ThirdMousePercent = percent;
                var before = rig.IntentRotation.eulerAngles.y;
                mouse.MakeCurrent();
                InputSystem.QueueStateEvent(mouse, new MouseState { delta = new Vector2(40, 0) });
                yield return null;
                yield return new WaitForEndOfFrame();
                float turn = Mathf.DeltaAngle(before, rig.IntentRotation.eulerAngles.y);
                Require(Mathf.Abs(turn - 6 * percent / 100f) < .05f, $"{(first ? "first" : "third")} person {percent}% turns {turn:F2}°");
                Debug.Log($"CAMERA_MOUSE first={first} percent={percent} yawDelta={turn:F2}");
            }
        }

        IEnumerator CheckInterruptedCameraSwitch(Keyboard keys, Camera lens, GameplayCharacter owner)
        {
            // The temporary wall is outside the capsule and between the target and third-person lens.
            var wall = new GameObject("Camera collision probe wall").AddComponent<BoxCollider>();
            Vector3 direction = Vector3.ProjectOnPlane(lens.transform.forward, Vector3.up).normalized;
            wall.transform.SetPositionAndRotation(owner.transform.position + Vector3.up * 1.8f - direction * .95f,
                Quaternion.LookRotation(direction));
            wall.size = new Vector3(4, 3, .14f);
            Physics.SyncTransforms();
            try
            {
                keys.MakeCurrent();
                for (int i = 0; i < 4; i++)
                {
                    InputSystem.QueueStateEvent(keys, new KeyboardState(Key.V));
                    yield return null;
                    InputSystem.QueueStateEvent(keys, new KeyboardState());
                    yield return new WaitForEndOfFrame();
                    Vector3 gap = lens.transform.position - wall.ClosestPoint(lens.transform.position);
                    Require(gap.sqrMagnitude > .035f && Vector3.Dot(gap, direction) > 0,
                        "camera stays ahead of the oriented wall during V");
                    yield return null;
                }
                yield return Wait(() => Mathf.Abs(lens.fieldOfView - 60) < .01f, "rapid re-input settles on the last view");
            }
            finally { Destroy(wall.gameObject); }
        }

        IEnumerator SwitchCamera(Keyboard keys, Camera lens, float angle)
        {
            keys.MakeCurrent();
            InputSystem.QueueStateEvent(keys, new KeyboardState(Key.V));
            yield return null;
            InputSystem.QueueStateEvent(keys, new KeyboardState());
            yield return Wait(() => Mathf.Abs(lens.fieldOfView - angle) < .01f, "V reaches vertical FOV " + angle);
        }
    }
}
#endif
