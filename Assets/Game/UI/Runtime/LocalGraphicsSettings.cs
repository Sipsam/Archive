using System;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace TwinEdge.Presentation
{
    internal static class LocalGraphicsSettings
    {
        internal enum Preset { Low, Medium, High, Custom }
        internal enum ShadowQuality { Low, Medium, High }
        internal enum SsaoQuality { Off, Low, High }
        internal enum FrameLimit { Unlimited = 0, Fps30 = 30, Fps60 = 60, Fps120 = 120 }

        const string PrefsKey = "TwinEdge.GraphicsSettings";
        const string NoSsaoAsset = "PC_RPAsset_NoSSAO";
        const string DownsampleSsaoAsset = "PC_RPAsset_DownsampleSSAO";
        const int SettingsVersion = 2;
        internal const int MinScale = 50, LastScaledPercent = 95, FullScaleStep = 96;
        internal const int MinShadowDistance = 25, MaxShadowDistance = 50;

        [Serializable]
        struct Settings
        {
            public int version;
            public Preset preset;
            public int scale;
            public ShadowQuality shadows;
            public int distance;
            public SsaoQuality ssaoQuality;
            public FrameLimit limit;
            public bool vsync, showFps;
        }

        [Serializable]
        struct LegacySsao
        {
            public bool ssao;
        }

        static Settings settings;
        static RenderPipelineAsset originalOverride;
        static UniversalRenderPipelineAsset source, standard, noSsao, downsampleSsao;
        static int originalCap, originalVSync;
        static bool initialized, pendingSave;
        static float saveAt;

        internal static Preset Quality => settings.preset;
        internal static int ScaleStep => settings.scale == 100 ? FullScaleStep : settings.scale;
        internal static ShadowQuality Shadows => settings.shadows;
        internal static int Distance => settings.distance;
        internal static SsaoQuality Ssao => settings.ssaoQuality;
        internal static FrameLimit Limit => settings.limit;
        internal static bool VSync => settings.vsync;
        internal static bool ShowFps => settings.showFps;
        internal static bool SupportsWorldQuality => source;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Load()
        {
            originalOverride = QualitySettings.renderPipeline;
            source = GraphicsSettings.currentRenderPipeline as UniversalRenderPipelineAsset;
            originalCap = Application.targetFrameRate;
            originalVSync = QualitySettings.vSyncCount;
            initialized = true;
            Application.quitting += Release;
#if UNITY_EDITOR
            UnityEditor.EditorApplication.playModeStateChanged += OnPlayModeChanged;
#endif
            settings = Defaults();
            string saved = PlayerPrefs.GetString(PrefsKey);
            if (saved.Length > 0)
            {
                // Read a single snapshot so a preset and its individual settings are restored together.
                try
                {
                    var snapshot = JsonUtility.FromJson<Settings>(saved);
                    if (snapshot.version == 1)
                    {
                        snapshot.ssaoQuality = JsonUtility.FromJson<LegacySsao>(saved).ssao ? SsaoQuality.High : SsaoQuality.Off;
                        snapshot.version = SettingsVersion;
                    }
                    if (snapshot.version == SettingsVersion) settings = snapshot;
                }
                catch (ArgumentException) { settings = Defaults(); }
            }
            Normalize();
            ApplyWorldQuality();
            ApplyPacing();
        }

        static Settings Defaults() => new()
        {
            version = SettingsVersion,
            preset = Preset.High, scale = 100, shadows = ShadowQuality.High,
            distance = MaxShadowDistance, ssaoQuality = SsaoQuality.High, limit = FrameLimit.Unlimited
        };

        static void Normalize()
        {
            if (settings.limit is not (FrameLimit.Unlimited or FrameLimit.Fps30 or FrameLimit.Fps60 or FrameLimit.Fps120))
                settings.limit = FrameLimit.Unlimited;
            if (settings.ssaoQuality is < SsaoQuality.Off or > SsaoQuality.High)
                settings.ssaoQuality = SsaoQuality.High;
            if (settings.preset == Preset.Custom && settings.scale >= MinScale &&
                settings.distance >= MinShadowDistance && settings.shadows is >= ShadowQuality.Low and <= ShadowQuality.High)
            {
                settings.scale = settings.scale > LastScaledPercent ? 100 : settings.scale;
                settings.distance = Mathf.Min(settings.distance, MaxShadowDistance);
                return;
            }
            SetPresetValues(settings.preset is >= Preset.Low and <= Preset.High ? settings.preset : Preset.High);
        }

        static void SetPresetValues(Preset preset)
        {
            (settings.scale, settings.shadows, settings.distance, settings.ssaoQuality) = preset switch
            {
                Preset.Low => (67, ShadowQuality.Low, 25, SsaoQuality.Off),
                Preset.Medium => (85, ShadowQuality.Medium, 35, SsaoQuality.High),
                _ => (100, ShadowQuality.High, 50, SsaoQuality.High)
            };
            settings.preset = preset;
        }

        internal static void NextPreset()
        {
            SetPresetValues(settings.preset switch { Preset.Low => Preset.Medium, Preset.Medium => Preset.High, _ => Preset.Low });
            WorldChanged();
        }

        internal static void SetScaleStep(int value)
        {
            settings.scale = value == FullScaleStep ? 100 : Mathf.Clamp(value, MinScale, LastScaledPercent);
            Customize();
        }

        internal static void NextShadowQuality()
        {
            settings.shadows = (ShadowQuality)(((int)settings.shadows + 1) % 3);
            Customize();
        }

        internal static void SetShadowDistance(int value)
        {
            settings.distance = Mathf.Clamp(value, MinShadowDistance, MaxShadowDistance);
            Customize();
        }

        internal static void NextSsaoQuality()
        {
            settings.ssaoQuality = settings.ssaoQuality switch
            {
                SsaoQuality.Off => SsaoQuality.Low,
                SsaoQuality.Low => SsaoQuality.High,
                _ => SsaoQuality.Off
            };
            Customize();
        }

        static void Customize()
        {
            settings.preset = Preset.Custom;
            WorldChanged();
        }

        static void WorldChanged()
        {
            ApplyWorldQuality();
            ScheduleSave();
        }

        static void ApplyWorldQuality()
        {
            if (!source) return;
            if (settings.ssaoQuality == SsaoQuality.High && settings.scale == 100 &&
                settings.shadows == ShadowQuality.High && settings.distance == MaxShadowDistance)
            {
                if (QualitySettings.renderPipeline != originalOverride) QualitySettings.renderPipeline = originalOverride;
                return;
            }

            var pipeline = settings.ssaoQuality switch
            {
                SsaoQuality.Off => noSsao ??= Clone(Resources.Load<UniversalRenderPipelineAsset>(NoSsaoAsset)),
                SsaoQuality.Low => downsampleSsao ??= Clone(Resources.Load<UniversalRenderPipelineAsset>(DownsampleSsaoAsset)),
                _ => standard ??= Clone(source)
            };
            pipeline.renderScale = settings.scale / 100f;
            pipeline.shadowDistance = settings.distance;
            (pipeline.mainLightShadowmapResolution, pipeline.shadowCascadeCount) = settings.shadows switch
            {
                ShadowQuality.Low => (512, 1),
                ShadowQuality.Medium => (1024, 2),
                _ => (source.mainLightShadowmapResolution, source.shadowCascadeCount)
            };
            if (QualitySettings.renderPipeline != pipeline) QualitySettings.renderPipeline = pipeline;
        }

        static UniversalRenderPipelineAsset Clone(UniversalRenderPipelineAsset template)
        {
            var pipeline = UnityEngine.Object.Instantiate(template);
            pipeline.hideFlags = HideFlags.HideAndDontSave;
            return pipeline;
        }

        internal static void NextLimit()
        {
            settings.limit = settings.limit switch
            {
                FrameLimit.Unlimited => FrameLimit.Fps30,
                FrameLimit.Fps30 => FrameLimit.Fps60,
                FrameLimit.Fps60 => FrameLimit.Fps120,
                _ => FrameLimit.Unlimited
            };
            ApplyPacing();
            ScheduleSave();
        }

        internal static void ToggleVSync()
        {
            settings.vsync = !settings.vsync;
            ApplyPacing();
            ScheduleSave();
        }

        static void ApplyPacing()
        {
            QualitySettings.vSyncCount = settings.vsync ? 1 : 0;
            Application.targetFrameRate = settings.vsync || settings.limit == FrameLimit.Unlimited ? -1 : (int)settings.limit;
        }

#if UNITY_EDITOR || DEVELOPMENT_BUILD
        internal static void ApplyFullReplayGraphics()
        {
            SetPresetValues(Preset.Low);
            settings.limit = FrameLimit.Fps60;
            settings.vsync = false;
            ApplyWorldQuality();
            ApplyPacing();
        }
#endif

        internal static void ToggleFps()
        {
            settings.showFps = !settings.showFps;
            ScheduleSave();
        }

        internal static void Reset()
        {
            settings = Defaults();
            ApplyWorldQuality();
            ApplyPacing();
            ScheduleSave();
        }

        static void ScheduleSave()
        {
            pendingSave = true;
            saveAt = Time.unscaledTime + .35f;
        }

        internal static void UpdateSave()
        {
            if (pendingSave && Time.unscaledTime >= saveAt) Save();
        }

        internal static void Save()
        {
            if (!pendingSave) return;
            PlayerPrefs.SetString(PrefsKey, JsonUtility.ToJson(settings));
            PlayerPrefs.Save();
            pendingSave = false;
        }

#if UNITY_EDITOR
        static void OnPlayModeChanged(UnityEditor.PlayModeStateChange change)
        {
            if (change == UnityEditor.PlayModeStateChange.ExitingPlayMode) Release();
        }
#endif

        static void Release()
        {
            if (!initialized) return;
            Save();
            if (QualitySettings.renderPipeline != originalOverride) QualitySettings.renderPipeline = originalOverride;
            QualitySettings.vSyncCount = originalVSync;
            Application.targetFrameRate = originalCap;
            if (standard) UnityEngine.Object.Destroy(standard);
            if (noSsao) UnityEngine.Object.Destroy(noSsao);
            if (downsampleSsao) UnityEngine.Object.Destroy(downsampleSsao);
            source = standard = noSsao = downsampleSsao = null;
            initialized = false;
            Application.quitting -= Release;
#if UNITY_EDITOR
            UnityEditor.EditorApplication.playModeStateChanged -= OnPlayModeChanged;
#endif
        }
    }
}
