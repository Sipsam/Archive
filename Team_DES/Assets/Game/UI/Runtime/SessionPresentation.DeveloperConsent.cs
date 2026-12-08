using TwinEdge.Gameplay;
using UnityEngine;
using UnityEngine.UI;

namespace TwinEdge.Presentation
{
    public sealed partial class SessionPresentation
    {
        readonly UiButton[] lobbyDeveloperButtons = new UiButton[2];
        readonly UiButton[] pauseDeveloperButtons = new UiButton[2];
        Text developerRoomBadge;

        void BuildDeveloperRoomControls(GameObject page, UiButton[] buttons)
        {
            var panel = UiKit.Rect(page.transform, "Developer session consent");
            panel.anchorMin = panel.anchorMax = panel.pivot = new Vector2(1, .5f);
            panel.anchoredPosition = new Vector2(-24, 0);
            panel.sizeDelta = new Vector2(350, 172);
            UiKit.Stack(panel, 8);
            for (int slot = 0; slot < buttons.Length; slot++)
            {
                int index = slot;
                buttons[slot] = ui.Button(panel, "", () =>
                {
                    var peer = peers[index];
                    game.state.SetDeveloperConsent(peer, game.state.DeveloperGrant(index) == 0);
                }, clickSound: false);
                buttons[slot].gameObject.SetActive(false);
            }
        }

        void BuildDeveloperRoomBadge()
        {
            developerRoomBadge = ui.Text(root.transform, "", 22, PresentationTheme.Parchment, TextAnchor.UpperRight);
            var rect = developerRoomBadge.rectTransform;
            rect.anchorMin = rect.anchorMax = rect.pivot = Vector2.one;
            rect.anchoredPosition = new Vector2(-32, -22);
            rect.sizeDelta = new Vector2(600, 40);
            developerRoomBadge.raycastTarget = false;
        }

        void RefreshDeveloperRoomControls()
        {
            var state = game.state;
            bool showBadge = session.HasSession && game.manager.IsConnectedClient &&
                (state.DeveloperEnabled || state.DeveloperCommandsUsed);
            developerRoomBadge.enabled = showBadge;
            if (showBadge)
                SetText(developerRoomBadge,
                    state.DeveloperEnabled ? "개발 명령이 허용된 시험 방" : "개발 명령을 사용한 시험 경기");

            for (int slot = 0; slot < peers.Length; slot++)
            {
                var peer = peers[slot];
                bool offer = state.CanOfferDeveloperGrant(peer);
                bool granted = state.DeveloperGrant(slot) != 0;
                var lobbyButton = lobbyDeveloperButtons[slot];
                var pauseButton = pauseDeveloperButtons[slot];
                if (lobbyButton.gameObject.activeSelf != offer) lobbyButton.gameObject.SetActive(offer);
                if (pauseButton.gameObject.activeSelf != offer) pauseButton.gameObject.SetActive(offer);
                if (!offer) continue;
                var who = slot == 0 ? "내" : peer.Nickname;
                var label = granted ? $"{who} 개발 권한 취소" : $"{who} 개발 권한 허용";
                lobbyButton.SetCaption(label);
                pauseButton.SetCaption(label);
            }
        }
    }
}
