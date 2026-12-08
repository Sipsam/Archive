#if UNITY_EDITOR || DEVELOPMENT_BUILD
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.IO;
using TwinEdge.Gameplay;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace TwinEdge.Marketing
{
    [DefaultExecutionOrder(20000)]
    internal sealed class CinematicPoleObserver : MonoBehaviour
    {
        string folder, mode, readyMarker;
        GameplayCharacter subject, partner;
        bool followsActors => readyMarker != null;
        Camera owner, lens;
        RenderTexture prior, small;
        readonly List<Canvas> overlays = new();
        StreamWriter poses;
        Vector3 origin, side;
        bool armed;

        [DllImport("kernel32.dll")]
        static extern bool QueryPerformanceCounter(out long counter);

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Install()
        {
            var args = Environment.GetCommandLineArgs();
            int flag = Array.IndexOf(args, "-cinematicPole");
            int evidence = Array.IndexOf(args, "-fullMatchEvidence");
            int sequence = Array.IndexOf(args, "-cinematicShot");
            if (sequence >= 0) flag = sequence;
            if (flag < 0 || flag + 1 >= args.Length || evidence < 0 || evidence + 1 >= args.Length) return;
            var mode = args[flag + 1];
            string marker = sequence < 0 ? null : mode switch
            {
                "timber" => "trailer-first-timber",
                "raft" => "lower-boarding",
                "jump" => "trailer-underground-first",
                "corridor" => "trailer-corridor",
                "sewer" => "trailer-sewer-movement",
                "strike" => "trailer-pvp-strike",
                "collapse" => "trailer-bridge-collapse",
                "launch" or "hook-launch" => "trailer-mountain-launch",
                "ascent" => "trailer-pole-rotate",
                "steps" => "normal-spawns",
                _ => null
            };
            if (sequence >= 0 && marker == null) return;
            if (marker == null && mode != "wide" && mode != "track" && mode != "oblique") return;
            var go = new GameObject("Concept observation") { hideFlags = HideFlags.HideAndDontSave };
            DontDestroyOnLoad(go);
            var observer = go.AddComponent<CinematicPoleObserver>();
            observer.mode = mode;
            observer.readyMarker = marker;
            observer.folder = args[evidence + 1];
        }

        void LateUpdate()
        {
            var pole = CooperativePole.Current;
            try
            {
                if (!armed)
                {
                    if (!Camera.main) return;
                    if (followsActors)
                    {
                        if (!File.Exists(Path.Combine(folder, "host-" + readyMarker + "-ready.txt")) &&
                            !File.Exists(Path.Combine(folder, "client-" + readyMarker + "-ready.txt"))) return;
                        foreach (var actor in FindObjectsByType<GameplayCharacter>(FindObjectsSortMode.None))
                        {
                            if (!actor.IsSpawned) continue;
                            if (actor.IsOwner) subject = actor;
                            else partner = actor;
                        }
                        if (!subject || !partner) return;
                        side = subject.transform.right;
                    }
                    else
                    {
                        if (!pole || !File.Exists(Path.Combine(folder, "host-trailer-pole-swap-ready.txt"))) return;
                        var snapshot = pole.Snapshot;
                        origin = (snapshot.a + snapshot.b) * .5f + Vector3.up;
                        side = Vector3.Cross(snapshot.b - snapshot.a, Vector3.up).normalized;
                        if (side.z < 0) side = -side;
                    }
                    Begin();
                }
                bool targetLost = followsActors ? !subject || !partner || !subject.IsSpawned || !partner.IsSpawned :
                    !pole || !pole.IsSpawned;
                if (targetLost || !owner || Camera.main != owner ||
                    File.Exists(Path.Combine(folder, "observer-stop")))
                {
                    Destroy(gameObject);
                    return;
                }
                if (followsActors)
                {
                    TrackActors();
                    return;
                }
                var s = pole.Snapshot;
                var mid = (s.a + s.b) * .5f + Vector3.up;
                var look = mode == "wide" ? origin : mid;
                var offset = mode == "oblique" ? Quaternion.Euler(0, 24, 0) * side : side;
                var pos = look + offset * (mode == "wide" ? 34 : 29) + Vector3.up * (mode == "oblique" ? 12 : 7);
                lens.transform.SetPositionAndRotation(pos, Quaternion.LookRotation(look - pos));
                var left = lens.WorldToViewportPoint(s.a);
                var right = lens.WorldToViewportPoint(s.b);
                QueryPerformanceCounter(out long counter);
                poses.WriteLine(FormattableString.Invariant($"{counter}\t{Time.frameCount}\t{s.phase}\t{s.revision}\t{s.surface}\t{pos:F4}\t{lens.transform.rotation:F5}\t{owner.transform.rotation:F5}\t{left:F4}\t{right:F4}"));
            }
            catch (Exception error)
            {
                // A failed recorder must leave the live match and its input camera usable.
                UnityEngine.Debug.LogWarning($"Cinematic observation stopped: {error}");
                enabled = false;
                Destroy(gameObject);
            }
        }

        void TrackActors()
        {
            var a = subject.transform.position;
            var b = partner.transform.position;
            bool pair = mode is "timber" or "raft" or "strike";
            var focus = (pair ? (a + b) * .5f : a) + Vector3.up * (mode switch { "steps" => .45f, "ascent" => 1.55f, _ => .95f });
            float distance = mode switch
            {
                "hook-launch" => 9.5f, "ascent" => 8, "steps" => 3.5f, "launch" => 17, "collapse" => 10, "raft" => 8, "timber" => 8,
                "strike" => 4, _ => 5
            };
            float lift = mode switch { "hook-launch" => 2.5f, "ascent" => 1.5f, "launch" => 4, "collapse" => 3, "jump" => 1.7f, "corridor" => 1.8f, _ => .4f };
            var direction = (side - Vector3.Cross(side, Vector3.up) * .4f).normalized;
            if (mode == "hook-launch")
                direction = (side * .75f + Vector3.Cross(side, Vector3.up)).normalized;
            var pos = focus + direction * distance + Vector3.up * lift;
            Ray sight = new Ray(focus, (pos - focus).normalized);
            if (Physics.Raycast(sight, out var hit, Vector3.Distance(focus, pos),
                Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore) && !hit.transform.GetComponentInParent<GameplayCharacter>())
                pos = sight.GetPoint(Mathf.Max(.35f, hit.distance - .2f));
            lens.transform.SetPositionAndRotation(pos, Quaternion.LookRotation(focus - pos));
            QueryPerformanceCounter(out long counter);
            poses.WriteLine(FormattableString.Invariant($"{counter}\t{Time.frameCount}\t{mode}\t{pos:F4}\t{lens.transform.rotation:F5}\t{owner.transform.rotation:F5}\t{a:F4}\t{b:F4}"));
        }

        void Begin()
        {
            owner = Camera.main;
            prior = owner.targetTexture;
            lens = gameObject.AddComponent<Camera>();
            lens.CopyFrom(owner);
            lens.targetTexture = null;
            lens.fieldOfView = mode == "wide" ? 52 : 48;
            var data = lens.GetUniversalAdditionalCameraData();
            data.renderType = CameraRenderType.Base;
            data.renderPostProcessing = owner.GetUniversalAdditionalCameraData().renderPostProcessing;
            small = new RenderTexture(160, 90, 24);
            small.Create();
            owner.targetTexture = small;
            foreach (var canvas in FindObjectsByType<Canvas>(FindObjectsSortMode.None))
                if (canvas.enabled && canvas.renderMode == RenderMode.ScreenSpaceOverlay)
                {
                    overlays.Add(canvas);
                    canvas.enabled = false;
                }
            poses = new StreamWriter(Path.Combine(folder, "observer.tsv")) { AutoFlush = true };
            poses.WriteLine(followsActors ? "qpc\tframe\tshot\tposition\trotation\townerRotation\tsubjectFeet\tpartnerFeet" : "qpc\tframe\tphase\trevision\tsurface\tposition\trotation\townerRotation\tviewportA\tviewportB");
            armed = true;
        }

        void OnDisable()
        {
            if (lens) lens.enabled = false;
            if (owner && owner.targetTexture == small) owner.targetTexture = prior;
            foreach (var canvas in overlays) if (canvas) canvas.enabled = true;
            if (small) { small.Release(); Destroy(small); }
            poses?.Dispose();
            poses = null;
            if (armed || owner)
                UnityEngine.Debug.Log($"Concept observation closed. Camera restored={owner && owner.targetTexture == prior}, overlays={overlays.Count}, enabled={overlays.TrueForAll(c => !c || c.enabled)}, main={owner && Camera.main == owner}");
            armed = false;
        }
    }
}
#endif
