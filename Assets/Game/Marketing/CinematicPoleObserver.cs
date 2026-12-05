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
        string folder, mode;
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
            if (flag < 0 || flag + 1 >= args.Length || evidence < 0 || evidence + 1 >= args.Length) return;
            var mode = args[flag + 1];
            if (mode != "wide" && mode != "track" && mode != "oblique") return;
            var go = new GameObject("Concept observation") { hideFlags = HideFlags.HideAndDontSave };
            DontDestroyOnLoad(go);
            var observer = go.AddComponent<CinematicPoleObserver>();
            observer.mode = mode;
            observer.folder = args[evidence + 1];
        }

        void LateUpdate()
        {
            var pole = CooperativePole.Current;
            try
            {
                if (!armed)
                {
                    if (!pole || !Camera.main || !File.Exists(Path.Combine(folder, "host-trailer-pole-swap-ready.txt"))) return;
                    Begin(pole);
                }
                if (!pole || !pole.IsSpawned || !owner || Camera.main != owner ||
                    File.Exists(Path.Combine(folder, "observer-stop")))
                {
                    Destroy(gameObject);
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
                UnityEngine.Debug.LogException(error);
                enabled = false;
                Destroy(gameObject);
            }
        }

        void Begin(CooperativePole pole)
        {
            owner = Camera.main;
            prior = owner.targetTexture;
            var s = pole.Snapshot;
            origin = (s.a + s.b) * .5f + Vector3.up;
            side = Vector3.Cross(s.b - s.a, Vector3.up).normalized;
            if (side.z < 0) side = -side;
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
            poses.WriteLine("qpc\tframe\tphase\trevision\tsurface\tposition\trotation\townerRotation\tviewportA\tviewportB");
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
            if (armed) UnityEngine.Debug.Log($"Concept observation closed. Camera restored={owner && owner.targetTexture == prior}, overlays={overlays.Count}");
            armed = false;
        }
    }
}
#endif
