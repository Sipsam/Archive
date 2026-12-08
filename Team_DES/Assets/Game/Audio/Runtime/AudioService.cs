using System;
using System.Collections.Generic;
using TwinEdge.Gameplay;
using TwinEdge.Presentation;
using UnityEngine;
using UnityEngine.Audio;

namespace TwinEdge.Audio
{
    public sealed class AudioService : MonoBehaviour
    {
        public const string MasterPreference = "TwinEdge.Audio.MasterPercent";
        public const string MasterParameter = "MasterVolumeDb";
        const int VoiceCount = 16;

        public enum VolumeBus { Master, Music, GameplaySfx, Ambience, UI, CharacterVoice }

        static readonly (string Preference, string Parameter, string Group, float BaseDb)[] volumeBuses =
        {
            (MasterPreference, MasterParameter, "Master", 0),
            ("TwinEdge.Audio.MusicPercent", "MusicVolumeDb", "Music", -16),
            ("TwinEdge.Audio.GameplaySfxPercent", "GameplaySfxVolumeDb", "Gameplay SFX", -7),
            ("TwinEdge.Audio.AmbiencePercent", "AmbienceVolumeDb", "Ambience", -18),
            ("TwinEdge.Audio.UIPercent", "UIVolumeDb", "UI", -6),
            ("TwinEdge.Audio.CharacterVoicePercent", "CharacterVoiceVolumeDb", "Character Voice", -9)
        };

        struct Voice
        {
            internal AudioSource Source;
            internal AudioCueCatalog.Entry Cue;
            internal double Started;
        }

        static readonly int?[] cachedVolumes = new int?[volumeBuses.Length];
        static AudioService current;
        AudioCueCatalog catalog;
        CourseAudio course;
        CourseMapData courseMap;
        readonly System.Random pitchRandom = new();
        readonly Voice[] voices = new Voice[VoiceCount];
        AudioCueCatalog.Entry[] cues;
        double[] lastPlayed;
        readonly Dictionary<AudioMixerGroup, VolumeBus> sourceBuses = new();
        readonly bool[] muted = new bool[volumeBuses.Length];
        AudioSource[] sources;
        AudioListener listener;
        bool started;
#if UNITY_EDITOR || DEVELOPMENT_BUILD
        bool trace;
#else
        const bool trace = false;
#endif

        public static int MasterPercent => GetVolumePercent(VolumeBus.Master);

        public static void SetMasterPercent(int percent) => SetVolumePercent(VolumeBus.Master, percent);

        public static int GetVolumePercent(VolumeBus bus) =>
            cachedVolumes[(int)bus] ??= Mathf.Clamp(PlayerPrefs.GetInt(volumeBuses[(int)bus].Preference, 100), 0, 100);

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetCachedVolumes() => Array.Clear(cachedVolumes, 0, cachedVolumes.Length);

        public static void SetVolumePercent(VolumeBus bus, int percent)
        {
            SaveVolume(bus, percent);
            PlayerPrefs.Save();
        }

        public static void ResetVolumes()
        {
            for (int i = 0; i < volumeBuses.Length; i++) SaveVolume((VolumeBus)i, 100);
            PlayerPrefs.Save();
        }

        static void SaveVolume(VolumeBus bus, int percent)
        {
            percent = Mathf.Clamp(percent, 0, 100);
            cachedVolumes[(int)bus] = percent;
            PlayerPrefs.SetInt(volumeBuses[(int)bus].Preference, percent);
            if (current && current.started) current.ApplyVolume(bus, percent);
        }

        internal static float MasterDecibels(int percent) => percent <= 0 ? -80 : 20 * Mathf.Log10(percent / 100f);

        internal static void UseListener(AudioListener active)
        {
            if (current) current.listener = active;
        }

        void Awake()
        {
            if (current)
            {
                Debug.LogError("Twin Edge audio service already exists.");
                enabled = false;
                return;
            }
            current = this;
            catalog = Resources.Load<AudioCueCatalog>("CoreAudioCues");
            if (!catalog || !catalog.mixer)
            {
                Debug.LogError("Twin Edge audio catalog or mixer is missing.");
                return;
            }
            cues = new AudioCueCatalog.Entry[Enum.GetValues(typeof(AudioCueId)).Length];
            lastPlayed = new double[cues.Length];
            foreach (var cue in catalog.cues) cues[(int)cue.id] = cue;
            ClearRepeatLimits();

            for (int i = 0; i < voices.Length; i++)
            {
                var emitter = new GameObject($"Audio Voice {i + 1}");
                emitter.transform.SetParent(transform, false);
                var source = emitter.AddComponent<AudioSource>();
                source.playOnAwake = false;
                source.dopplerLevel = 0;
                voices[i].Source = source;
            }
#if UNITY_EDITOR || DEVELOPMENT_BUILD
            trace = Array.IndexOf(Environment.GetCommandLineArgs(), "-twinAudioTrace") >= 0;
#endif
        }

        void Start()
        {
            if (!catalog || !catalog.mixer) return;
            var content = Resources.Load<CourseAudioCatalog>("V3CourseAudio");
            courseMap = Resources.Load<CourseMapData>("V3CourseMap");
            if (content && courseMap) course = new CourseAudio(transform, content, courseMap);
            else Debug.LogError("Twin Edge course audio catalog or zone map is missing.");
            sources = GetComponentsInChildren<AudioSource>();
            foreach (var group in catalog.mixer.FindMatchingGroups(""))
                for (int i = 1; i < volumeBuses.Length; i++)
                    if (group.name == volumeBuses[i].Group) sourceBuses.Add(group, (VolumeBus)i);

            for (int i = 0; i < volumeBuses.Length; i++)
                ApplyVolume((VolumeBus)i, GetVolumePercent((VolumeBus)i));
            started = true;
        }

        void LateUpdate()
        {
            if (course != null && V3GameplayBootstrap.Current is { } game && listener && listener.isActiveAndEnabled)
                course.Tick(game, listener, trace);
        }

        void ApplyVolume(VolumeBus bus, int percent)
        {
            int index = (int)bus;
            var definition = volumeBuses[index];
            bool mute = percent == 0;
            float gain = mute ? -80 : definition.BaseDb + MasterDecibels(percent);
            if (!catalog.mixer.SetFloat(definition.Parameter, gain))
                Debug.LogError($"Twin Edge audio mixer is missing the exposed {definition.Parameter} parameter.");

            if (bus == VolumeBus.Master)
            {
                AudioListener.volume = mute ? 0 : 1;
                return;
            }

            // The mixer floor is finite. Mute the sources too, preserving playback and fade state.
            if (muted[index] == mute) return;
            muted[index] = mute;
            foreach (var source in sources)
                if (source.outputAudioMixerGroup && sourceBuses.TryGetValue(source.outputAudioMixerGroup, out var route) && route == bus)
                    source.mute = mute;
        }

        public static bool Play(AudioCueId id, Vector3 position = default) =>
            current && current.isActiveAndEnabled && current.started && current.PlayCue(id, position);

        internal static bool HasHardFooting(Vector3 feet) => current && current.courseMap &&
            current.courseMap.At(feet) is CourseMapData.Zone.Bridge or CourseMapData.Zone.CastleInterior
                or CourseMapData.Zone.Stair or CourseMapData.Zone.Cavern;

        bool PlayCue(AudioCueId id, Vector3 position)
        {
            if ((int)id >= cues.Length) return false;
            var cue = cues[(int)id];
            if (cue == null || !cue.clip || !cue.output || !listener || !listener.isActiveAndEnabled) return false;
            float distanceSquared = cue.spatialBlend > 0 ? (listener.transform.position - position).sqrMagnitude : 0;
            if (cue.spatialBlend > 0 && distanceSquared >= cue.maxDistance * cue.maxDistance)
            {
                TraceCorridorVoice(id, distanceSquared, "distance");
                return false;
            }
            double now = AudioSettings.dspTime;
            if (now - lastPlayed[(int)id] < cue.repeatInterval)
            {
                TraceCorridorVoice(id, distanceSquared, "repeat");
                return false;
            }

            int free = -1, replace = -1, count = 0, occupied = 0;
            for (int i = 0; i < voices.Length; i++)
            {
                ref Voice voice = ref voices[i];
                if (!voice.Source.isPlaying)
                {
                    if (free < 0) free = i;
                    continue;
                }
                occupied++;
                if (voice.Cue == cue) count++;
                if (voice.Cue.priority <= cue.priority) continue;
                if (replace < 0 || voice.Cue.priority > voices[replace].Cue.priority ||
                    (voice.Cue.priority == voices[replace].Cue.priority && voice.Started < voices[replace].Started))
                    replace = i;
            }

            int slot = free >= 0 ? free : replace;
            if (slot < 0 || count >= cue.simultaneous)
            {
                TraceCorridorVoice(id, distanceSquared, count >= cue.simultaneous ? "cue-limit" : "priority", occupied);
#if UNITY_EDITOR || DEVELOPMENT_BUILD
                if (trace && (uint)((int)id - (int)AudioCueId.CorridorSpikeWarning) < 14)
                    Debug.LogFormat(LogType.Log, LogOption.NoStacktrace, null,
                        "TRAP04 CUE_REJECT cue={0} saturated={1} cueLimit={2}", id, slot < 0, count >= cue.simultaneous);
#endif
                return false;
            }
            ref Voice selected = ref voices[slot];
            AudioSource source = selected.Source;
            source.Stop();
            source.transform.position = position;
            source.clip = cue.clip;
            source.outputAudioMixerGroup = cue.output;
            source.mute = sourceBuses.TryGetValue(cue.output, out var bus) && muted[(int)bus];
            source.volume = cue.volume;
            source.pitch = Mathf.Lerp(cue.pitch.x, cue.pitch.y, (float)pitchRandom.NextDouble());
            source.spatialBlend = cue.spatialBlend;
            source.minDistance = cue.minDistance;
            source.maxDistance = cue.maxDistance;
            source.rolloffMode = cue.rolloff;
            source.priority = cue.priority;
            selected.Cue = cue;
            selected.Started = lastPlayed[(int)id] = now;
            source.Play();
            TraceCorridorVoice(id, distanceSquared, "accepted", occupied + (free >= 0 ? 1 : 0));
#if UNITY_EDITOR || DEVELOPMENT_BUILD
            if (trace) Debug.Log($"AUDIO_PLAY {id} {now:F3} {position:F2}");
#endif
            return true;
        }

        [System.Diagnostics.Conditional("UNITY_EDITOR"), System.Diagnostics.Conditional("DEVELOPMENT_BUILD")]
        void TraceCorridorVoice(AudioCueId id, float distanceSquared, string result, int occupied = -1)
        {
#if UNITY_EDITOR || DEVELOPMENT_BUILD
            if (trace && (uint)((int)id - (int)AudioCueId.CorridorSpikeWarning) < 14)
                Debug.LogFormat(LogType.Log, LogOption.NoStacktrace, null,
                    "TRAP07 AUDIO cue={0} result={1} metres={2:F2} occupied={3}",
                    id, result, Mathf.Sqrt(distanceSquared), occupied);
#endif
        }

        internal static void StopSession(bool keepMenuMusic = true)
        {
            if (!current) return;
            current.course?.StopSession(keepMenuMusic);
            foreach (var voice in current.voices)
            {
                if (!voice.Source) continue;
                voice.Source.Stop();
                voice.Source.clip = null;
            }
            current.ClearRepeatLimits();
        }

        void ClearRepeatLimits()
        {
            if (lastPlayed != null) Array.Fill(lastPlayed, double.NegativeInfinity);
        }

        void OnDestroy()
        {
            if (current != this) return;
            current = null;
            AudioListener.volume = 1;
        }

        void OnDisable() => course?.StopSession(false);

#if UNITY_EDITOR || DEVELOPMENT_BUILD
        internal static int DeveloperPlayingSources
        {
            get
            {
                int count = 0;
                if (current && current.sources != null)
                    foreach (var source in current.sources)
                        if (source && source.isPlaying) count++;
                return count;
            }
        }

        internal AudioSource[] PooledSources => Array.ConvertAll(voices, voice => voice.Source);
        internal void SuspendCourseAudio()
        {
            course?.StopSession(false);
            course = null;
        }
#endif
    }
}
