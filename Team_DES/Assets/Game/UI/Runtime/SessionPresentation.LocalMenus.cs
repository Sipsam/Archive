using System;
using TwinEdge.Audio;
using TwinEdge.Gameplay;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace TwinEdge.Presentation
{
    public sealed partial class SessionPresentation
    {
        const float DisplayConfirmationSeconds = 15;
        GameObject settingsPage, escapePage, localDialog;
        UiButton resumeButton, settingsBack, displayButton, dialogCancel, dialogConfirm;
        Text displayValue, minimapValue, dialogTitle, dialogMessage;
        static readonly (AudioService.VolumeBus Bus, string Label)[] soundSettings =
        {
            (AudioService.VolumeBus.Master, "전체 음량"),
            (AudioService.VolumeBus.Music, "배경 음악"),
            (AudioService.VolumeBus.GameplaySfx, "게임 효과음"),
            (AudioService.VolumeBus.Ambience, "환경음"),
            (AudioService.VolumeBus.UI, "UI 효과음"),
            (AudioService.VolumeBus.CharacterVoice, "캐릭터 음성")
        };
        readonly Slider[] soundSliders = new Slider[soundSettings.Length];
        const int GraphicsTab = 3;
        readonly UiButton[] settingsTabs = new UiButton[4];
        readonly RectTransform[] settingsBodies = new RectTransform[4];
        Slider firstFovSlider, thirdFovSlider, firstMouseSlider, thirdMouseSlider, effectSlider, shakeSlider;
        Action cancelDialog, confirmDialog;
        bool restoreCapture;
        float displayDeadline;

        void BuildLocalMenus()
        {
            escapePage = Page("Escape Menu", 176);
            var pause = Panel(escapePage, new Vector2(.5f, .5f), new Vector2(520, 480));
            Label(pause, "경기 메뉴", 36, 58, PresentationTheme.PrimaryText);
            Label(pause, "메뉴를 열어도 온라인 경기는 계속 진행됩니다.", 21, 52, PresentationTheme.SecondaryText);
            resumeButton = ui.Button(pause, "계속하기", ResumeMatch);
            ui.Button(pause, "설정", OpenSettings);
            ui.Button(pause, "조작법 다시 보기", () => gameplay.ShowControls());
            ui.Button(pause, "방 나가기", ConfirmLeave);

            BuildDeveloperRoomControls(escapePage, pauseDeveloperButtons);

            settingsPage = Page("Settings", 184);
            var panel = Panel(settingsPage, new Vector2(.5f, .5f), new Vector2(790, 675));
            Label(panel, "설정", 36, 60, PresentationTheme.PrimaryText);
            var tabs = Row(panel, 56);
            string[] tabLabels = { "사운드", "화면", "조작·연출", "그래픽" };
            for (int i = 0; i < tabLabels.Length; i++)
            {
                int tab = i;
                settingsTabs[i] = ui.Button(tabs, tabLabels[i], () => SelectSettingsTab(tab));
                settingsBodies[i] = UiKit.Rect(panel, tabLabels[i] + " 설정");
                UiKit.Measure(settingsBodies[i], 391);
                UiKit.Stack(settingsBodies[i], i == GraphicsTab ? 3 : 6);
            }

            for (int i = 0; i < soundSettings.Length; i++)
            {
                var (bus, label) = soundSettings[i];
                soundSliders[i] = AddSlider(settingsBodies[0], label, 0, 100,
                    value => AudioService.SetVolumePercent(bus, value));
            }

            displayButton = AddChoice(settingsBodies[1], "화면 모드", ToggleDisplay, out displayValue);
            displayButton.interactable = !Application.isEditor;
            AddChoice(settingsBodies[1], "미니맵 표시", () =>
            {
                CourseMapPresentation.MinimapVisible = !CourseMapPresentation.MinimapVisible;
                RefreshSettings();
            }, out minimapValue);
            firstFovSlider = AddSlider(settingsBodies[1], "1인칭 FOV", LocalPresentationSettings.MinFirstFov,
                LocalPresentationSettings.MaxFov, value => LocalPresentationSettings.FirstFov = value, "°");
            thirdFovSlider = AddSlider(settingsBodies[1], "3인칭 FOV", LocalPresentationSettings.MinThirdFov,
                LocalPresentationSettings.MaxFov, value => LocalPresentationSettings.ThirdFov = value, "°");
            firstMouseSlider = AddSlider(settingsBodies[2], "1인칭 마우스 감도", LocalPresentationSettings.MinMousePercent,
                LocalPresentationSettings.MaxMousePercent, value => LocalPresentationSettings.FirstMousePercent = value);
            thirdMouseSlider = AddSlider(settingsBodies[2], "3인칭 마우스 감도", LocalPresentationSettings.MinMousePercent,
                LocalPresentationSettings.MaxMousePercent, value => LocalPresentationSettings.ThirdMousePercent = value);
            effectSlider = AddSlider(settingsBodies[2], "연출 효과 강도", 0, 100,
                value => LocalPresentationSettings.EffectPercent = value);
            shakeSlider = AddSlider(settingsBodies[2], "카메라 흔들림 강도", 0, 100,
                value => LocalPresentationSettings.ShakePercent = value);
            BuildGraphicsSettings(settingsBodies[GraphicsTab]);
            SelectSettingsTab(0);
            var buttons = Row(panel, 56);
            ui.Button(buttons, "기본값 복원", ConfirmDefaults);
            settingsBack = ui.Button(buttons, "뒤로 가기", CloseSettings);

            var modal = ui.Modal(root.Modals);
            localDialog = modal.parent.parent.gameObject;
            UiKit.Stack(modal, 16, 8);
            dialogTitle = Label(modal, "", 30, 52, PresentationTheme.PrimaryText);
            dialogMessage = Label(modal, "", 23, 94, PresentationTheme.SecondaryText);
            var actions = Row(modal, 56);
            dialogCancel = ui.Button(actions, "취소", CloseLocalDialog);
            dialogConfirm = ui.Button(actions, "확인", AcceptLocalDialog);
            localDialog.SetActive(false);
        }

        UiButton AddChoice(Transform parent, string title, Action change, out Text value, int height = 56)
        {
            var row = SettingsRow(parent, title, height);
            var button = ui.Button(row, "", change);
            button.name = title;
            var layout = button.GetComponent<LayoutElement>();
            layout.minHeight = height;
            layout.flexibleWidth = 1;
            value = button.GetComponentInChildren<Text>();
            return button;
        }

        RectTransform SettingsRow(Transform parent, string title, int height)
        {
            var row = Row(parent, height);
            row.GetComponent<LayoutElement>().flexibleHeight = 0;
            row.GetComponent<HorizontalLayoutGroup>().childForceExpandWidth = false;
            var label = Label(row, title, 24, height, PresentationTheme.PrimaryText);
            label.GetComponent<LayoutElement>().minWidth = 348;
            return row;
        }

        Slider AddSlider(Transform parent, string title, int min, int max, Action<int> apply, string unit = "%",
            int height = 56, Func<int, int> displayAmount = null)
        {
            var row = SettingsRow(parent, title, height);
            var control = UiKit.Rect(row, title);
            control.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1;
            var hit = UiKit.Surface(control, "Slider hit area", Color.clear, true);
            UiKit.Stretch(hit.rectTransform, 0, 0, 77);
            var track = UiKit.Surface(control, "Track", PresentationTheme.Stone);
            float trackInset = (height - 8) * .5f;
            UiKit.Stretch(track.rectTransform, 15, trackInset, 80, trackInset);
            var fill = UiKit.Surface(track.transform, "Fill", PresentationTheme.Accent);
            UiKit.Stretch(fill.rectTransform);
            var travel = UiKit.Rect(control, "Thumb area");
            UiKit.Stretch(travel, 15, 8, 80, 8);
            var thumb = UiKit.Surface(travel, "Thumb", Color.white, true);
            thumb.rectTransform.sizeDelta = new Vector2(25, 0);
            var value = ui.Text(control, "", 22, PresentationTheme.PrimaryText, TextAnchor.MiddleRight);
            UiKit.Stretch(value.rectTransform);
            value.rectTransform.anchorMin = new Vector2(1, 0);
            value.rectTransform.offsetMin = new Vector2(-77, 0);

            var slider = control.gameObject.AddComponent<Slider>();
            slider.handleRect = thumb.rectTransform;
            slider.fillRect = fill.rectTransform;
            slider.targetGraphic = thumb;
            slider.colors = PresentationTheme.Controls(false);
            slider.minValue = min;
            slider.maxValue = max;
            slider.wholeNumbers = true;
            // Update the label for both selection changes and silent synchronization.
            slider.onValueChanged.AddListener(amount =>
            {
                value.text = $"{displayAmount?.Invoke((int)amount) ?? (int)amount}{unit}";
                if (!syncingSettings) apply((int)amount);
            });
            value.text = $"{slider.value:0}{unit}";
            return slider;
        }

        void SelectSettingsTab(int selected)
        {
            for (int i = 0; i < settingsTabs.Length; i++)
            {
                bool active = i == selected;
                settingsBodies[i].gameObject.SetActive(active);
                var colors = PresentationTheme.Controls(false);
                if (active) colors.normalColor = colors.selectedColor = PresentationTheme.Stone;
                settingsTabs[i].colors = colors;
            }
        }

        bool syncingSettings;
        void RefreshSettings()
        {
            syncingSettings = true;
            for (int i = 0; i < soundSliders.Length; i++)
                soundSliders[i].value = AudioService.GetVolumePercent(soundSettings[i].Bus);
            firstFovSlider.value = LocalPresentationSettings.FirstFov;
            thirdFovSlider.value = LocalPresentationSettings.ThirdFov;
            firstMouseSlider.value = LocalPresentationSettings.FirstMousePercent;
            thirdMouseSlider.value = LocalPresentationSettings.ThirdMousePercent;
            shakeSlider.value = LocalPresentationSettings.ShakePercent;
            effectSlider.value = LocalPresentationSettings.EffectPercent;
            RefreshGraphicsSettings();
            syncingSettings = false;
            displayValue.text = Screen.fullScreen ? "전체화면" : "창모드";
            minimapValue.text = CourseMapPresentation.MinimapVisible ? "켜짐" : "꺼짐";
        }

        void OpenSettings()
        {
            SelectSettingsTab(0);
            RefreshSettings();
            root.ShowScreen(settingsPage, true, settingsBack.gameObject, aboveOverlay: true);
        }

        void CloseSettings()
        {
            LocalGraphicsSettings.Save();
            if (visible == ScreenView.Match) ShowEscapeMenu();
            else root.FadeTo(BasePanel());
        }

        void ShowEscapeMenu() => root.ShowScreen(escapePage, true, resumeButton.gameObject, aboveOverlay: true);

        void ResumeMatch()
        {
            root.ShowScreen(null, false);
            // Root keeps this frame blocked even if capture is restored immediately.
            if (restoreCapture && Application.isFocused)
            {
                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;
            }
        }

        void UpdateLocalMenus(ScreenView view)
        {
            if (settingsPage.activeSelf) RefreshSettings();
            if (displayDeadline > 0)
            {
                float remaining = displayDeadline - Time.unscaledTime;
                if (remaining <= 0)
                {
                    CloseLocalDialog();
                    return;
                }
                dialogMessage.text = $"이 화면 모드를 유지할까요?\n{Mathf.CeilToInt(remaining)}초 후 이전 화면 모드로 돌아갑니다.";
            }

            if (Keyboard.current?.escapeKey.wasPressedThisFrame != true) return;
            if (keypad.activeSelf) CloseKeypad();
            else if (localDialog.activeSelf) CloseLocalDialog();
            else if (gameplay.HasOpenModal) gameplay.CloseModal();
            else if (root.HasModal) root.CloseModal();
            else if (settingsPage.activeSelf) CloseSettings();
            else if (escapePage.activeSelf) ResumeMatch();
            else if (view == ScreenView.Match && !PresentationRoot.BlocksGameplay && game.state.AcceptsGameplay &&
                game.manager.LocalClient?.PlayerObject is { } local && !GameplayUsesEscape(local))
            {
                restoreCapture = Cursor.lockState == CursorLockMode.Locked;
                ShowEscapeMenu();
            }
        }

        static bool GameplayUsesEscape(NetworkObject local)
        {
            ulong owner = local.OwnerClientId;
            if (DoorPuzzleUI.IsPanelVisible ||
                CooperativePole.Current?.IsAttached(owner) == true || BridgeGameplay.Current?.Holds(owner) == true ||
                RiverGameplay.Current?.IsSeated(owner) == true || UndergroundGameplay.Current?.HasParticipant(owner) == true ||
                local.GetComponent<MountainReturnLaunch>()?.HasLaunchInput == true) return true;

            var interaction = local.GetComponent<PlayerInteraction>();
            foreach (var target in FindObjectsByType<NetworkInteractionTarget>(FindObjectsSortMode.None))
                if (target.IsInteracting(interaction)) return true;
            return false;
        }

        void ConfirmLeave()
        {
            if (!session.HasSession || session.IsBusy) return;
            ShowLocalDialog("방에서 나갈까요?", game.manager.IsHost
                ? "방을 종료하면 상대 플레이어의 연결도 종료됩니다."
                : "방을 나가면 진행 중인 경기에서 연결이 종료됩니다.", () => _ = Leave());
        }

        void ConfirmDefaults()
        {
            ShowLocalDialog("기본값을 복원할까요?", "모든 탭의 설정을 기본값으로 되돌립니다.", () =>
            {
                AudioService.ResetVolumes();
                CourseMapPresentation.MinimapVisible = true;
                LocalPresentationSettings.ResetCameraDefaults();
                LocalPresentationSettings.EffectPercent = LocalPresentationSettings.DefaultPercent;
                LocalGraphicsSettings.Reset();
                LocalGraphicsSettings.Save();
                if (!Application.isEditor)
                {
                    if (Screen.fullScreen != LocalPresentationSettings.DefaultFullscreen) ToggleDisplay();
                    else LocalPresentationSettings.ConfirmDisplay(LocalPresentationSettings.DefaultFullscreen);
                }
                RefreshSettings();
            });
        }

        void ToggleDisplay()
        {
            bool previous = Screen.fullScreen;
            FullScreenMode previousMode = Screen.fullScreenMode;
            var previousSize = new Vector2Int(Screen.width, Screen.height);
            if (!previous) LocalPresentationSettings.LastWindowSize = previousSize;
            Vector2Int windowSize = LocalPresentationSettings.LastWindowSize;
            var targetSize = previous && windowSize.x > 0 ? windowSize : previousSize;
            if (!ShowLocalDialog("화면 모드 확인", "이 화면 모드를 유지할까요?", () =>
                {
                    if (Screen.fullScreen == !previous) LocalPresentationSettings.ConfirmDisplay(!previous);
                    else LocalPresentationSettings.ApplyDisplay(previousMode, previousSize);
                },
                () => LocalPresentationSettings.ApplyDisplay(previousMode, previousSize))) return;

            displayDeadline = Time.unscaledTime + DisplayConfirmationSeconds;
            LocalPresentationSettings.ApplyDisplay(LocalPresentationSettings.DisplayMode(!previous), targetSize);
        }

        bool ShowLocalDialog(string title, string message, Action accept, Action cancel = null)
        {
            if (!root.ShowModal(localDialog, dialogCancel.gameObject)) return false;
            dialogTitle.text = title;
            dialogMessage.text = message;
            confirmDialog = accept;
            cancelDialog = cancel;
            return true;
        }

        void AcceptLocalDialog()
        {
            var accept = confirmDialog;
            cancelDialog = null;
            CloseLocalDialog();
            accept?.Invoke();
        }

        void CloseLocalDialog()
        {
            if (!localDialog || !localDialog.activeSelf) return;
            root.CloseModal();
            var cancel = cancelDialog;
            cancelDialog = confirmDialog = null;
            displayDeadline = 0;
            cancel?.Invoke();
        }
    }
}
