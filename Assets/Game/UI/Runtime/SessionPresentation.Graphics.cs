using System;
using UnityEngine;
using UnityEngine.UI;
using Graphics = TwinEdge.Presentation.LocalGraphicsSettings;

namespace TwinEdge.Presentation
{
    public sealed partial class SessionPresentation
    {
        const int GraphicsRowHeight = 39;
        internal const string SsaoLabel = "주변광 차폐(SSAO)";
        static readonly string[] qualityLabels = { "낮음", "중간", "높음", "사용자 지정" };
        UiButton frameLimitButton;
        Text presetValue, shadowValue, ssaoValue, frameLimitValue, vsyncValue, fpsValue;
        Slider renderScaleSlider, shadowDistanceSlider;

        void BuildGraphicsSettings(Transform body)
        {
            Label(body, "렌더링 해상도는 3D 화면에 적용됩니다. 화면 출력 크기는 유지됩니다.",
                17, 24, PresentationTheme.SecondaryText);
            AddGraphicsChoice(body, "그래픽 품질", Graphics.NextPreset, out presetValue).interactable = Graphics.SupportsWorldQuality;
            renderScaleSlider = AddSlider(body, "렌더링 해상도", Graphics.MinScale, Graphics.FullScaleStep,
                value => ChangeGraphics(() => Graphics.SetScaleStep(value)), "%", GraphicsRowHeight,
                value => value == Graphics.FullScaleStep ? 100 : value);
            renderScaleSlider.interactable = Graphics.SupportsWorldQuality;
            AddGraphicsChoice(body, "그림자 품질", Graphics.NextShadowQuality, out shadowValue).interactable = Graphics.SupportsWorldQuality;
            shadowDistanceSlider = AddSlider(body, "그림자 거리", Graphics.MinShadowDistance, Graphics.MaxShadowDistance,
                value => ChangeGraphics(() => Graphics.SetShadowDistance(value)), "m", GraphicsRowHeight);
            shadowDistanceSlider.interactable = Graphics.SupportsWorldQuality;
            AddGraphicsChoice(body, SsaoLabel, Graphics.NextSsaoQuality, out ssaoValue).interactable = Graphics.SupportsWorldQuality;
            frameLimitButton = AddGraphicsChoice(body, "최대 FPS", Graphics.NextLimit, out frameLimitValue);
            AddGraphicsChoice(body, "수직 동기화 (VSync)", Graphics.ToggleVSync, out vsyncValue);
            AddGraphicsChoice(body, "FPS 표시", Graphics.ToggleFps, out fpsValue);
            Label(body, "수직 동기화를 켜면 디스플레이 주사율을 따릅니다.", 17, 24, PresentationTheme.SecondaryText);
        }

        UiButton AddGraphicsChoice(Transform body, string title, Action change, out Text value) =>
            AddChoice(body, title, () => ChangeGraphics(change), out value, GraphicsRowHeight);

        void ChangeGraphics(Action change)
        {
            change();
            RefreshGraphicsSettings();
        }

        void RefreshGraphicsSettings()
        {
            bool wasSyncing = syncingSettings;
            syncingSettings = true;
            presetValue.text = qualityLabels[(int)Graphics.Quality];
            renderScaleSlider.value = Graphics.ScaleStep;
            shadowValue.text = qualityLabels[(int)Graphics.Shadows];
            shadowDistanceSlider.value = Graphics.Distance;
            ssaoValue.text = Graphics.Ssao switch
            {
                Graphics.SsaoQuality.Off => "끄기",
                Graphics.SsaoQuality.Low => "낮음",
                _ => "높음"
            };
            frameLimitButton.interactable = !Graphics.VSync;
            frameLimitValue.text = Graphics.VSync ? "주사율 동기화" : Graphics.Limit switch
            {
                Graphics.FrameLimit.Fps30 => "30 FPS",
                Graphics.FrameLimit.Fps60 => "60 FPS",
                Graphics.FrameLimit.Fps120 => "120 FPS",
                _ => "무제한"
            };
            vsyncValue.text = ToggleLabel(Graphics.VSync);
            fpsValue.text = ToggleLabel(Graphics.ShowFps);
            root.SetFpsVisible(Graphics.ShowFps);
            syncingSettings = wasSyncing;
        }

        static string ToggleLabel(bool enabled) => enabled ? "켜짐" : "꺼짐";
    }
}
