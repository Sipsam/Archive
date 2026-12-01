#if UNITY_EDITOR || DEVELOPMENT_BUILD
using System;
using System.Globalization;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using Unity.Profiling;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace TwinEdge.Gameplay
{
    internal sealed class V3FrameMonitor : IDisposable
    {
        internal const int HistoryLength = 300;
        const int RecordingLimit = 60000;
        readonly float[] history = new float[HistoryLength];
        readonly float[] sorted = new float[HistoryLength];
        readonly FrameTiming[] timings = new FrameTiming[1];

        // Main and Render Thread are elapsed profiler marker durations.
        static readonly (ProfilerCategory category, string name)[] Metrics =
        {
            (ProfilerCategory.Internal, "Main Thread"), (ProfilerCategory.Internal, "Render Thread"),
            (ProfilerCategory.Memory, "GC Allocated In Frame"), (ProfilerCategory.Render, "Draw Calls Count"),
            (ProfilerCategory.Render, "Batches Count"), (ProfilerCategory.Render, "SetPass Calls Count"),
            (ProfilerCategory.Render, "Triangles Count"), (ProfilerCategory.Gui, "UI.Layout"),
            (ProfilerCategory.Gui, "Canvas.BuildBatch")
        };
        readonly ProfilerRecorder[] counters = new ProfilerRecorder[Metrics.Length];
        int cursor, count;
        readonly int[] gcStarts = new int[GC.MaxGeneration + 1];
        bool active;
        float frameMs;
        double gpu;
        Sample[] recording;
        int recorded;
        string directory, metadata;
        Task export;
        System.Diagnostics.Process process;
        double nextProcessSample, workingSetMb = double.NaN;
        internal string Status { get; private set; } = "기록 대기";
        internal bool Recording => recording != null;
        internal int Count => count;
        internal float Historical(int i) => history[(cursor - count + i + HistoryLength) % HistoryLength];

        struct Sample
        {
            internal DateTime Utc;
            internal float Interval;
            internal double Main, Render, Gpu, Gc, Layout, Batch, Rtt, Tx, Rx;
            internal int Width, Height, Cap, VSync, Risk;
            internal bool Focused;
            internal string Camera, Region, Role;
            internal Vector3 Position;
        }

        internal void SetActive(bool next)
        {
            if (active == next) return;
            active = next;
            if (next)
            {
                count = cursor = 0;
                for (int i = 0; i < gcStarts.Length; i++) gcStarts[i] = GC.CollectionCount(i);
                for (int i = 0; i < Metrics.Length; i++)
                    counters[i] = ProfilerRecorder.StartNew(Metrics[i].category, Metrics[i].name, 1);
            }
            else
                for (int i = 0; i < counters.Length; i++)
                {
                    counters[i].Dispose();
                    counters[i] = default;
                }
        }

        internal void Tick(V3DeveloperLink link, GameplayCharacter player, string region, string role, int risk)
        {
            frameMs = Time.unscaledDeltaTime * 1000;
            if (!(frameMs > 0) || !float.IsFinite(frameMs)) return;
            history[cursor] = frameMs;
            cursor = (cursor + 1) % HistoryLength;
            count = Mathf.Min(count + 1, HistoryLength);
            FrameTimingManager.CaptureFrameTimings();
            gpu = FrameTimingManager.GetLatestTimings(1, timings) > 0 && timings[0].gpuFrameTime > 0
                ? timings[0].gpuFrameTime : double.NaN;
            if (!Recording) return;
            recording[recorded++] = new Sample
            {
                Utc = DateTime.UtcNow, Interval = frameMs, Main = Read(0, true) * 1e-6, Render = Read(1, true) * 1e-6,
                Gpu = gpu, Gc = Read(2), Layout = Read(7, true) * 1e-6, Batch = Read(8, true) * 1e-6,
                Rtt = link.Rtt > 0 ? link.Rtt : double.NaN, Tx = link.Tx, Rx = link.Rx,
                Width = Screen.width, Height = Screen.height, Cap = Application.targetFrameRate, VSync = QualitySettings.vSyncCount,
                Focused = Application.isFocused, Position = player ? player.transform.position : new Vector3(float.NaN, float.NaN, float.NaN),
                Camera = Perspective(player), Region = region, Role = role, Risk = risk
            };
            if (recorded == recording.Length) Stop();
        }

        internal static string Perspective(GameplayCharacter player) => player ?
            player.GetComponent<PlayerMovement>().DeveloperCamera?.DeveloperPerspective ?? "N/A" : "Standby";
        double Read(int index, bool positive = false)
        {
            var recorder = counters[index];
            if (!recorder.Valid || recorder.Count == 0) return double.NaN;
            long value = recorder.LastValue;
            return positive && value <= 0 ? double.NaN : value;
        }

        internal static string Number(double value, bool positive = false) =>
            !double.IsFinite(value) || positive && value <= 0 ? "N/A" : value.ToString("0.##", CultureInfo.InvariantCulture);

        internal static void AppendNumber(StringBuilder text, double value, bool positive = false, string format = "0.##")
        {
            if (!double.IsFinite(value) || positive && value <= 0)
            {
                text.Append("N/A");
                return;
            }
            Span<char> buffer = stackalloc char[48];
            if (value.TryFormat(buffer, out int length, format, CultureInfo.InvariantCulture))
                text.Append(buffer[..length]);
            else
                text.Append(value.ToString(format, CultureInfo.InvariantCulture));
        }

        internal void Append(StringBuilder text, GameplayCharacter player)
        {
            float seconds = 0, total = 0;
            int recent = 0;
            for (int i = count - 1; i >= 0; i--)
            {
                float frame = Historical(i);
                if (seconds < 1000) { seconds += frame; recent++; }
                total += frame;
                sorted[i] = frame;
            }
            Array.Sort(sorted, 0, count);
            float Percentile(double fraction) =>
                count == 0 ? float.NaN : sorted[Math.Clamp((int)Math.Ceiling(count * fraction) - 1, 0, count - 1)];
            float slowTotal = 0;
            int slowCount = Mathf.CeilToInt(count * .01f);
            for (int i = count - slowCount; i < count; i++) slowTotal += sorted[i];
            AppendNumber(text.Append("FPS "), 1000 / frameMs);
            AppendNumber(text.Append(" · 최근 1초 "), recent * 1000 / seconds);
            AppendNumber(text.Append(" · 1% Low "), slowCount * 1000 / slowTotal);
            text.AppendLine();
            AppendNumber(text.Append("프레임 "), frameMs, true);
            AppendNumber(text.Append(" ms · 평균 "), total / count);
            AppendNumber(text.Append(" ms · P50/P95/P99 "), Percentile(.5));
            AppendNumber(text.Append('/'), Percentile(.95));
            AppendNumber(text.Append('/'), Percentile(.99));
            text.AppendLine(" ms");
            AppendNumber(text.Append("Main (대기 포함) "), Read(0, true) * 1e-6);
            AppendNumber(text.Append(" ms · Render Thread "), Read(1, true) * 1e-6);
            AppendNumber(text.Append(" ms · GPU "), gpu, true);
            text.AppendLine(" ms");
            AppendNumber(text.Append("GC "), Read(2));
            text.Append(" B/frame · 수집 세대별");
            for (int i = 0; i < gcStarts.Length; i++)
                text.Append(' ').Append(i).Append('=').Append(GC.CollectionCount(i) - gcStarts[i]);
            text.AppendLine();
            AppendNumber(text.Append("Unity 메모리 사용/예약 "),
                UnityEngine.Profiling.Profiler.GetTotalAllocatedMemoryLong() / 1048576d, format: "0");
            AppendNumber(text.Append('/'),
                UnityEngine.Profiling.Profiler.GetTotalReservedMemoryLong() / 1048576d, format: "0");
            text.AppendLine(" MiB");
            SampleProcessMemory();
            AppendNumber(text.Append("프로세스 작업 집합 "), workingSetMb, true);
            text.AppendLine(" MiB");
            AppendNumber(text.Append("Draw "), Read(3));
            AppendNumber(text.Append(" · Batch "), Read(4));
            AppendNumber(text.Append(" · SetPass "), Read(5));
            AppendNumber(text.Append(" · Tri "), Read(6));
            text.AppendLine();
            AppendNumber(text.Append("UI Layout "), Read(7, true) * 1e-6);
            AppendNumber(text.Append(" ms · Canvas.BuildBatch "), Read(8, true) * 1e-6);
            text.AppendLine(" ms");
            var urp = UnityEngine.Rendering.GraphicsSettings.currentRenderPipeline as UniversalRenderPipelineAsset;
            AppendNumber(text.Append(Screen.width).Append('×').Append(Screen.height).Append(" · Render Scale "),
                urp ? urp.renderScale : double.NaN);
            text.Append(" · ").AppendLine(SystemInfo.graphicsDeviceType.ToString());
            text.AppendLine($"FPS 제한 {Application.targetFrameRate} · VSync {QualitySettings.vSyncCount} · Focus {Application.isFocused} · Background {Application.runInBackground}");
            text.AppendLine($"시점 {Perspective(player)} · 연출 {TwinEdge.Presentation.LocalPresentationSettings.EffectPercent}%");
        }

        void SampleProcessMemory()
        {
            double now = Time.unscaledTimeAsDouble;
            if (now < nextProcessSample) return;
            nextProcessSample = now + 1;
            try
            {
                process ??= System.Diagnostics.Process.GetCurrentProcess();
                process.Refresh();
                workingSetMb = process.WorkingSet64 / 1048576d;
            }
            catch (InvalidOperationException) { workingSetMb = double.NaN; }
            catch (System.ComponentModel.Win32Exception) { workingSetMb = double.NaN; }
        }

        internal void Start()
        {
            if (Recording || export is { IsCompleted: false }) return;
            directory = Path.Combine(Application.persistentDataPath, "DeveloperCaptures",
                DateTime.UtcNow.ToString("yyyyMMdd-HHmmss-fff", CultureInfo.InvariantCulture) + "-" + Guid.NewGuid().ToString("N"));
            metadata = $"build_guid={Application.buildGUID}\nunity={Application.unityVersion}\n" +
                $"cpu={SystemInfo.processorType}\ngpu={SystemInfo.graphicsDeviceName}\n" +
                $"system_memory_mb={SystemInfo.systemMemorySize}\ngraphics={SystemInfo.graphicsDeviceType}\n" +
                $"developer_session={V3GameplayBootstrap.Current?.state.DeveloperEnabled == true}\n";
            string source = Path.Combine(Path.GetDirectoryName(Application.dataPath), "DeveloperBuildSource.txt");
            try
            {
                if (File.Exists(source)) metadata += File.ReadAllText(source);
            }
            catch (IOException) { metadata += "source=N/A\n"; }
            recording = new Sample[RecordingLimit];
            recorded = 0;
            Status = "기록 중 · 최대 60,000 프레임\n" + directory;
        }

        internal void Stop()
        {
            if (!Recording) return;
            var frames = recording;
            int length = recorded;
            string folder = directory, header = metadata;
            recording = null;
            Status = "기록 저장 중\n" + folder;
            export = Task.Run(() => Export(folder, header, frames, length));
        }

        internal void RefreshExport()
        {
            if (export is not { IsCompleted: true }) return;
            Status = export.IsFaulted ? $"기록 저장 실패 ({export.Exception.GetBaseException().GetType().Name})\n{directory}" :
                "기록 저장 완료\n" + directory;
            export = null;
        }

        static void Export(string directory, string metadata, Sample[] samples, int length)
        {
            Directory.CreateDirectory(directory);
            using var csv = new StreamWriter(Path.Combine(directory, "frames.csv"), false, Encoding.UTF8, 65536);
            csv.WriteLine("utc,frame_ms,main_elapsed_ms,render_elapsed_ms,gpu_ms,gc_bytes,ui_layout_ms,canvas_build_ms,rtt_ms,tx_bytes_s,rx_bytes_s,width,height,cap,vsync,focus,camera,region,role,x,y,z,risk");
            double sum = 0;
            var intervals = new float[length];
            for (int i = 0; i < length; i++)
            {
                ref var s = ref samples[i];
                sum += intervals[i] = s.Interval;
                csv.WriteLine(FormattableString.Invariant($"{s.Utc:O},{s.Interval:F4},{Number(s.Main)},{Number(s.Render)},{Number(s.Gpu)},{Number(s.Gc)},{Number(s.Layout)},{Number(s.Batch)},{Number(s.Rtt)},{Number(s.Tx)},{Number(s.Rx)},{s.Width},{s.Height},{s.Cap},{s.VSync},{s.Focused},{s.Camera},{s.Region},{s.Role},{Number(s.Position.x)},{Number(s.Position.y)},{Number(s.Position.z)},{(s.Risk < 0 ? "N/A" : s.Risk.ToString(CultureInfo.InvariantCulture))}"));
            }
            Array.Sort(intervals);
            string Percentile(double fraction) =>
                length == 0 ? "N/A" : Number(intervals[(int)Math.Ceiling(length * fraction) - 1]);
            File.WriteAllText(Path.Combine(directory, "summary.txt"), metadata +
                FormattableString.Invariant($"\nframes={length}\nmean_frame_ms={Number(sum / length)}\np50_ms={Percentile(.5)}\np95_ms={Percentile(.95)}\np99_ms={Percentile(.99)}\n"));
        }

        public void Dispose()
        {
            Stop();
            SetActive(false);
            process?.Dispose();
            process = null;
        }
    }
}
#endif
