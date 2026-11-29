#if UNITY_EDITOR || DEVELOPMENT_BUILD
using System;
using System.Collections.Generic;
using System.Text;
using TwinEdge.Presentation;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace TwinEdge.Gameplay
{
    [DefaultExecutionOrder(-250)]
    internal sealed class V3DeveloperTools : MonoBehaviour
    {
        static readonly Color Accent = new Color32(111, 218, 213, 255);
        static readonly Color Background = new Color32(19, 33, 47, 252);
        static readonly string[] Tabs = { "개요", "이동", "경기", "플레이어", "함정", "네트워크", "성능", "디버그" };
        static readonly string[] Targets = { "자신", "상대", "두 플레이어" };

        V3GameplayBootstrap game;
        UiKit ui;
        V3DeveloperStations stations;
        V3FrameMonitor frames;
        V3DeveloperLink link;
        V3DeveloperDebug debug;
        GameObject menu, overlay;
        RectTransform body, overlayPanel;
        ScrollRect scroll;
        Text output, overlayText, graphCaption, status, permission;
        V3FrameGraph graph;
        UiButton[] tabs;
        readonly List<UiButton> hostButtons = new();
        readonly List<UiButton> sessionButtons = new();
        readonly GameplayCharacter[] players = new GameplayCharacter[2];
        readonly Pose[] destinations = new Pose[2];
        readonly int[] zones = new int[4];
        readonly StringBuilder text = new(2048);
        int tab, target, risk = -1;
        string region = "N/A";
        double nextRefresh;
        CursorLockMode previousLock;
        bool previousVisibility;
        ulong openedMatch;

        internal void Initialize(V3GameplayBootstrap game, UiKit ui)
        {
            this.game = game;
            this.ui = ui;
            game.state.FoundationPhaseChanged += OnPhase;
            game.manager.OnClientDisconnectCallback += OnDisconnect;
        }

        bool IsOpen => menu && menu.activeSelf;
        bool OverlayVisible => overlay && overlay.activeSelf;
        bool CanModify => V3DeveloperSession.CanModify(game.state);
        GameplayCharacter Local => game.manager.LocalClient?.PlayerObject?.GetComponent<GameplayCharacter>();
        string Role => game.manager.IsHost ? "Host" : game.manager.IsClient ? "Client" : "Offline";

        void Update()
        {
            if (!game) return;
            var keys = Keyboard.current;
            if (IsOpen && (!game.SessionUI.AllowsDeveloperMenu || game.state.TransitionBlocksInput ||
                !game.manager.IsConnectedClient || keys?.escapeKey.wasPressedThisFrame == true ||
                keys?.f3Key.wasPressedThisFrame == true))
                CloseMenu();
            else if (!IsOpen && keys?.f3Key.wasPressedThisFrame == true) OpenMenu();
            if (keys?.f4Key.wasPressedThisFrame == true) ToggleOverlay();

            bool record = frames?.Recording == true;
            if (!IsOpen && !OverlayVisible && !record && !(debug && debug.HasViews))
            {
                frames?.SetActive(false);
                return;
            }

            bool sample = OverlayVisible || record || IsOpen && tab == 6;
            frames?.SetActive(sample);
            var player = Local;
            double now = Time.unscaledTimeAsDouble;
            if (now >= nextRefresh)
            {
                nextRefresh = now + .25;
                if (record || OverlayVisible || IsOpen && (tab is 0 or 5 or 6)) link.Poll(game.manager, now);
                region = player ? stations?.Region(player.transform.position) ?? "월드" : "N/A";
                risk = game.Corridor?.DeveloperRisk(zones) ?? -1;
                frames?.RefreshExport();
                if (IsOpen) RefreshMenu(player);
                if (OverlayVisible)
                {
                    text.Clear();
                    text.AppendLine("성능 · F4");
                    AppendPerformance(player);
                    SetText(overlayText, text.ToString());
                    float height = Mathf.Max(490, Mathf.Ceil(overlayText.preferredHeight) + 108);
                    if (overlayPanel.sizeDelta.y != height)
                        overlayPanel.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, height);
                    if (graph.RefreshRange())
                        graphCaption.text = $"최근 300프레임 · 0–{graph.MaximumMs:0} ms";
                    graph.SetVerticesDirty();
                }
            }
            if (sample) frames.Tick(link, player, region, Role, risk);
            if (debug && debug.HasViews) debug.Refresh(player);
        }

        void EnsureServices()
        {
            frames ??= new V3FrameMonitor();
            link ??= new V3DeveloperLink();
            if (stations == null && game.WorldReady && game.state.IsSpawned) stations = new V3DeveloperStations(game);
        }

        void OpenMenu()
        {
            if (!game.SessionUI.AllowsDeveloperMenu || !game.manager.IsConnectedClient ||
                PresentationRoot.BlocksGameplay || DoorPuzzleUI.IsPanelVisible || game.state.TransitionBlocksInput) return;
            EnsureServices();
            if (!menu) BuildMenu();
            previousLock = Cursor.lockState;
            previousVisibility = Cursor.visible;
            openedMatch = game.state.MatchIdentity;
            if (game.Presentation.ShowModal(menu, null)) nextRefresh = 0;
        }

        void CloseMenu()
        {
            game.Presentation.CloseModal();
            if (game.SessionUI.AllowsDeveloperMenu && game.state.MatchIdentity == openedMatch &&
                game.manager.IsConnectedClient && Application.isFocused)
            {
                Cursor.lockState = previousLock;
                Cursor.visible = previousVisibility;
            }
        }

        void ToggleOverlay()
        {
            EnsureServices();
            if (!overlay)
            {
                var layer = UiKit.Rect(transform, "Development Performance");
                UiKit.Stretch(layer);
                var canvas = layer.gameObject.AddComponent<Canvas>();
                canvas.overrideSorting = true;
                canvas.sortingOrder = 19;
                overlay = layer.gameObject;
                overlayText = ui.Text(layer, "", 19, Color.white, TextAnchor.UpperLeft);
                var panel = overlayPanel = UiKit.Surface(layer, "Monitor background", Background).rectTransform;
                panel.SetAsFirstSibling();
                panel.anchorMin = panel.anchorMax = panel.pivot = new Vector2(0, 1);
                panel.anchoredPosition = new Vector2(16, -16);
                panel.sizeDelta = new Vector2(880, 490);
                overlayText.rectTransform.SetParent(panel, false);
                UiKit.Stretch(overlayText.rectTransform, 16, 92, 16, 10);
                graphCaption = ui.Text(panel, "최근 300프레임 · 0–50 ms", 15, Accent, TextAnchor.MiddleLeft);
                graphCaption.rectTransform.anchorMin = Vector2.zero;
                graphCaption.rectTransform.anchorMax = new Vector2(1, 0);
                graphCaption.rectTransform.offsetMin = new Vector2(16, 66);
                graphCaption.rectTransform.offsetMax = new Vector2(-16, 87);
                graph = UiKit.Rect(panel, "300 frame history").gameObject.AddComponent<V3FrameGraph>();
                graph.raycastTarget = false;
                graph.color = Accent;
                graph.Monitor = frames;
                graph.rectTransform.anchorMin = Vector2.zero;
                graph.rectTransform.anchorMax = new Vector2(1, 0);
                graph.rectTransform.offsetMin = new Vector2(16, 12);
                graph.rectTransform.offsetMax = new Vector2(-16, 65);
            }
            else overlay.SetActive(!OverlayVisible);
            nextRefresh = 0;
        }

        void BuildMenu()
        {
            var curtain = UiKit.Surface(game.Presentation.Modals, "Development menu", new Color32(4, 13, 24, 205), true);
            menu = curtain.gameObject;
            UiKit.Stretch(curtain.rectTransform);
            var panel = UiKit.Surface(menu.transform, "Developer tools", Background, true).rectTransform;
            UiKit.Stretch(panel, 205, 100, 205, 88);
            UiKit.Stack(panel, 10, 20);
            var heading = Row(panel, 50);
            heading.GetComponent<HorizontalLayoutGroup>().childForceExpandWidth = false;
            var title = Label(heading, "개발자 도구", 30, Accent);
            title.GetComponent<LayoutElement>().flexibleWidth = 1;
            var close = ui.Button(heading, "닫기 · Esc / F3", CloseMenu, clickSound: false);
            close.GetComponent<LayoutElement>().preferredWidth = 238;
            permission = Label(panel, "", 20, Accent);
            var bar = Row(panel, 55);
            tabs = new UiButton[Tabs.Length];
            for (int i = 0; i < Tabs.Length; i++)
            {
                int page = i;
                tabs[i] = ui.Button(bar, Tabs[i], () => Select(page), clickSound: false);
            }
            status = Label(panel, "", 19, Accent, 54);
            var viewport = UiKit.Surface(panel, "도구 목록", new Color32(8, 19, 28, 255), true).rectTransform;
            viewport.gameObject.AddComponent<RectMask2D>();
            viewport.gameObject.AddComponent<LayoutElement>().flexibleHeight = 1;
            body = UiKit.Rect(viewport, "도구");
            body.anchorMin = new Vector2(0, 1);
            body.anchorMax = body.pivot = Vector2.one;
            UiKit.Stack(body, 6, 10);
            body.gameObject.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            scroll = viewport.gameObject.AddComponent<ScrollRect>();
            scroll.viewport = viewport;
            scroll.content = body;
            scroll.horizontal = false;
            scroll.scrollSensitivity = 48;
            scroll.movementType = ScrollRect.MovementType.Clamped;
            Select(0);
            menu.SetActive(false);
        }

        static RectTransform Row(Transform parent, float height = 52)
        {
            var row = UiKit.Rect(parent, "행");
            UiKit.Measure(row, height);
            // Horizontal groups otherwise report the children's flexible height to the panel.
            row.GetComponent<LayoutElement>().flexibleHeight = 0;
            var layout = row.gameObject.AddComponent<HorizontalLayoutGroup>();
            layout.spacing = 6;
            layout.childControlWidth = layout.childControlHeight = layout.childForceExpandWidth = true;
            return row;
        }

        Text Label(Transform parent, string label, int size, Color color, float height = 30)
        {
            var result = ui.Text(parent, label, size, color, TextAnchor.UpperLeft);
            UiKit.Measure(result.rectTransform, height);
            return result;
        }

        void Select(int next)
        {
            tab = next;
            for (int i = 0; i < tabs.Length; i++) tabs[i].interactable = i != next;
            foreach (Transform child in body)
            {
                child.gameObject.SetActive(false);
                Destroy(child.gameObject);
            }
            hostButtons.Clear();
            sessionButtons.Clear();
            status.text = "";
            output = Label(body, "", 21, Color.white, new[] { 250, 45, 105, 130, 140, 210, 400, 76 }[tab]);
            switch (tab)
            {
                case 1:
                    TargetButtons();
                    foreach (var station in stations.All)
                    {
                        var captured = station;
                        Command(body, captured.Name, () => Place(captured));
                    }
                    break;
                case 2:
                    Command(body, "왕로 준비 · 산기슭 배치", Outbound);
                    Command(body, "성채 퍼즐 시험 해금", () => StageSeal(false, false));
                    Command(body, "지하 봉인 시험 · 두 플레이어 제단 배치", () => StageSeal(false, true));
                    Command(body, "복로 준비 · 봉인 해제 후 실제 E 획득", () => StageSeal(true, true));
                    Command(body, "회랑 시험 스케줄러 시작", () => game.Corridor?.StartDeveloperHall() == true);
                    Command(body, "강 뗏목 초기화 · 탑승 중에는 거부", () => RiverGameplay.Current.ResetDeveloperRiver());
                    TargetButtons();
                    Command(body, "복로 보석 지급 · 선택한 한 명", () =>
                    {
                        int count = SelectPlayers();
                        return count == 1 && GemOwnership.Current.GiveDeveloperGem(players[0]);
                    });
                    Command(body, "현재 보석 드롭 · 기존 보호 시간 적용", DropGem);
                    break;
                case 3:
                    TargetButtons();
                    Command(body, "지정 체크포인트 즉시 부활", () => Players(p =>
                        game.respawns.PlaceDeveloperPlayer(p.GetComponent<PlayerMovement>(), null)));
                    Command(body, "스태미나 채우기", () => Players(p => p.SetDeveloperPlayerRules(restore: true)));
                    Command(body, "무한 스태미나 전환", () => Players(p =>
                        p.SetDeveloperPlayerRules(unlimited: !p.DeveloperUnlimitedStamina)));
                    Command(body, "일반 피해 무적 전환", () => Players(p =>
                        p.SetDeveloperPlayerRules(invulnerable: !p.DeveloperInvulnerable)));
                    break;
                case 4:
                    BuildTrapControls();
                    break;
                case 5:
                    BuildLinkControls();
                    break;
                case 6:
                    ui.Button(body, "기록 시작", () => { frames.Start(); nextRefresh = 0; }, clickSound: false);
                    ui.Button(body, "기록 중지 및 내보내기", () => { frames.Stop(); nextRefresh = 0; }, clickSound: false);
                    break;
                case 7:
                    DebugControls();
                    break;
            }
            scroll.verticalNormalizedPosition = 1;
            nextRefresh = 0;
            RefreshMenu(Local);
        }

        void TargetButtons()
        {
            var row = Row(body);
            for (int i = 0; i < Targets.Length; i++)
            {
                int index = i;
                hostButtons.Add(ui.Button(row, Targets[i], () => { target = index; nextRefresh = 0; }, clickSound: false));
            }
        }

        void Command(Transform parent, string label, Func<bool> action)
        {
            var button = ui.Button(parent, label, () =>
            {
                bool success = CanModify && action();
                status.text = success ? "적용 · 개발 시험" : "거부 · 권한, 단계, 지원 지면 또는 대상 확인";
                if (success) V3DeveloperSession.Audit(game.state, label);
                nextRefresh = 0;
            }, CanModify, clickSound: false);
            hostButtons.Add(button);
        }

        int SelectPlayers(bool both = false)
        {
            int count = 0;
            foreach (var client in game.manager.ConnectedClientsList)
            {
                var player = client.PlayerObject?.GetComponent<GameplayCharacter>();
                if (!player || player.LobbySlot is not (0 or 1)) continue;
                if (!both && target != 2 && (target == 0) != player.IsOwner) continue;
                players[count++] = player;
            }
            return count == (both || target == 2 ? 2 : 1) ? count : 0;
        }

        bool Players(Action<GameplayCharacter> modify)
        {
            int count = SelectPlayers();
            for (int i = 0; i < count; i++) modify(players[i]);
            return count > 0;
        }

        bool Place(V3DeveloperStations.Station station, Func<bool> prepare = null, bool both = false)
        {
            if (station.ReturnOnly && game.state.Phase != FoundationPhase.Return) return false;
            int count = SelectPlayers(both);
            if (count == 0) return false;
            for (int i = 0; i < count; i++)
                if (!V3DeveloperStations.GroundedPose(players[i], station.PoseAt(players[i].LobbySlot), out destinations[i]))
                    return false;
            if (prepare != null && !prepare()) return false;
            for (int i = 0; i < count; i++)
                game.respawns.PlaceDeveloperPlayer(players[i].GetComponent<PlayerMovement>(), destinations[i]);
            return true;
        }

        bool Outbound() => game.state.Phase == FoundationPhase.Outbound && Place(stations.All[0], both: true);

        bool StageSeal(bool unlock, bool place)
        {
            var cave = UndergroundGameplay.Current;
            if (!place) return game.state.Phase == FoundationPhase.Outbound && CastleGameplay.Current.DeveloperUnlockPuzzle();
            return Place(new V3DeveloperStations.Station("제단", slot => cave.DeveloperPose(true, slot)),
                () => cave.StageDeveloperSeal(unlock), both: true);
        }

        bool DropGem()
        {
            foreach (var client in game.manager.ConnectedClientsList)
                if (GemOwnership.Current.Owner == client.ClientId && client.PlayerObject)
                    return GemOwnership.Current.TryDropServer(client.ClientId, client.PlayerObject.transform.position);
            return false;
        }

        void BuildTrapControls()
        {
            var row = Row(body);
            Command(row, "신규 발동 일시 정지", () => Schedule(true, game.Corridor?.DeveloperDensity ?? 1));
            Command(row, "재개", () => Schedule(false, game.Corridor?.DeveloperDensity ?? 1));
            row = Row(body);
            Command(row, "밀도 50%", () => Schedule(game.Corridor?.DeveloperHoldAdmissions == true, .5));
            Command(row, "기본 밀도 복원", () => Schedule(game.Corridor?.DeveloperHoldAdmissions == true, 1));
            Command(row, "밀도 150%", () => Schedule(game.Corridor?.DeveloperHoldAdmissions == true, 1.5));
            var tile = ui.Field(body, "타일 번호 1–200", 3);
            foreach (CorridorTrapKind kind in Enum.GetValues(typeof(CorridorTrapKind)))
            {
                var selected = kind;
                Command(body, $"{kind} 발동", () => int.TryParse(tile.text, out int id) &&
                    game.Corridor?.FireDeveloperTrap(selected, id) == true);
            }
        }

        bool Schedule(bool hold, double density) => game.Corridor?.SetDeveloperSchedule(hold, density) == true;

        void BuildLinkControls()
        {
            Label(body, "이 피어의 송신만 시뮬레이션합니다. A/B/C/D는 양쪽에서 개별로 선택합니다.", 20, Accent);
            var row = Row(body);
            foreach (char profile in "ABCD")
            {
                char selected = profile;
                var options = V3DeveloperLink.Profile(selected);
                sessionButtons.Add(ui.Button(row, selected.ToString(), () => ConfigureLink(options), clickSound: false));
            }
            sessionButtons.Add(ui.Button(row, "원래 설정", () => ConfigureLink(null), clickSound: false));
            row = Row(body);
            var delay = ui.Field(row, "지연 ms", 3);
            var jitter = ui.Field(row, "지터 ms", 3);
            var loss = ui.Field(row, "손실 %", 5);
            sessionButtons.Add(ui.Button(row, "송신 적용", () =>
            {
                if (uint.TryParse(delay.text, out uint d) && uint.TryParse(jitter.text, out uint j) &&
                    float.TryParse(loss.text, out float l) && d <= 500 && j <= d && l is >= 0 and <= 10)
                    ConfigureLink((d, j, l));
                else status.text = "지연 0–500 ms · 지터 ≤ 지연 · 손실 0–10%";
            }, clickSound: false));
        }

        void ConfigureLink((uint, uint, float)? settings)
        {
            status.text = link.Configure(game.manager, settings) ? "이 피어 송신 설정 적용" : "시뮬레이터 사용 불가";
            nextRefresh = 0;
        }

        void DebugControls()
        {
            foreach (V3DeveloperDebug.View view in Enum.GetValues(typeof(V3DeveloperDebug.View)))
            {
                var selected = view;
                hostButtons.Add(ui.Button(body, V3DeveloperDebug.Caption(selected), () =>
                {
                    if (!CanModify) return;
                    if (!debug)
                    {
                        var layer = UiKit.Rect(transform, "Development world bounds");
                        UiKit.Stretch(layer);
                        var canvas = layer.gameObject.AddComponent<Canvas>();
                        canvas.overrideSorting = true;
                        canvas.sortingOrder = 18;
                        debug = layer.gameObject.AddComponent<V3DeveloperDebug>();
                        debug.raycastTarget = false;
                    }
                    debug.Toggle(game, ui, selected);
                    status.text = debug.HasViews ? "로컬 개발 시각화 활성" : "로컬 개발 시각화 꺼짐";
                }, clickSound: false));
            }
        }

        void RefreshMenu(GameplayCharacter player)
        {
            foreach (var button in hostButtons) button.interactable = CanModify;
            foreach (var button in sessionButtons)
                button.interactable = V3DeveloperSession.Explicit && link.Simulator.HasValue;
            permission.text = CanModify ? "개발 시험 세션 · Host 관리자" : V3DeveloperSession.Explicit
                ? "개발 시험 세션 · 읽기 전용" : "Development · 읽기 전용";
            text.Clear();
            var corridor = game.Corridor;
            var gem = GemOwnership.Current;
            switch (tab)
            {
                case 0:
                    text.AppendLine($"{Role} · 슬롯 {player?.LobbySlot.ToString() ?? "N/A"} · {game.state.Phase} · {game.state.ElapsedSeconds:F1}s");
                    if (player) text.AppendLine($"{region} · 위치 {player.transform.position:F2} · 회전 {player.transform.eulerAngles:F1}\n체크포인트 {player.CheckpointName.Value} · 생명 {player.RespawnCount.Value}");
                    text.AppendLine($"보석 {gem?.State} · 소유 슬롯 {GemSlot()}");
                    text.AppendLine($"막대 {game.cooperativePole.Snapshot.phase} · 다리 운반 {BridgeGameplay.Current.CompletedDeliveries} · 뗏목 {RiverGameplay.Current.Read(0).Status}");
                    text.AppendLine($"성채 {CastleGameplay.Current.Stage}단계 · 지하 {UndergroundGameplay.Current.Step}단계 · 봉인 {UndergroundGameplay.Current.Seal}");
                    text.AppendLine($"회랑 {corridor?.State} · Epoch {corridor?.Epoch} · NGO {(game.manager.IsConnectedClient ? "연결" : "미연결")}");
                    break;
                case 1:
                    text.AppendLine($"선택 대상 {Targets[target]} · 시험 배치 · 마지막 승인 체크포인트 유지");
                    break;
                case 2:
                    text.AppendLine($"{game.state.Phase} · 보석 {gem?.State} · 소유 슬롯 {GemSlot()} · 선택 대상 {Targets[target]}");
                    text.AppendLine("복로 준비 후 제단에서 E로 획득합니다. 종료 후 결과 화면에서 기존 재경기를 사용합니다.");
                    break;
                case 3:
                    text.AppendLine($"선택 대상 {Targets[target]} · 무적 범위 PvP 타격 및 회랑 일반 타격/충격 · 추락/잡기 제외");
                    if (player)
                    {
                        var movement = player.GetComponent<PlayerMovement>();
                        var strike = player.CorridorStrike;
                        text.AppendLine($"로컬 {player.StaminaFraction:P0} · 이동 {movement.GroundMoveSpeed(false):F1}m/s · 점프 {movement.DeveloperJumpHeight:F2}m · {player.CheckpointName.Value}");
                        text.AppendLine($"피격 제어 {player.ControlledUntilForTest:F2} · 누적 {strike.Strikes} · 감속 {strike.SlowUntil:F2} · 면역 {strike.ImmuneUntil:F2} (서버 초)");
                    }
                    if (CanModify)
                        foreach (var peer in game.manager.ConnectedClientsList)
                        {
                            var character = peer.PlayerObject?.GetComponent<GameplayCharacter>();
                            if (character) text.AppendLine($"슬롯 {character.LobbySlot} · 무한 {character.DeveloperUnlimitedStamina} · 무적 {character.DeveloperInvulnerable}");
                        }
                    break;
                case 4:
                    text.AppendLine($"{corridor?.State} · Epoch {corridor?.Epoch} · 위험 {risk} · 구간별 {zones[0] * 2}/{zones[1] * 2}/{zones[2] * 2}/{zones[3] * 2}%");
                    if (CanModify && corridor != null)
                        text.AppendLine($"Seed {corridor.MatchSeed} · 후보 {corridor.DeveloperSafety} · 밀도 배율 {corridor.DeveloperDensity:P0} · 신규 발동 보류 {corridor.DeveloperHoldAdmissions}");
                    text.AppendLine("기존 전조와 발동은 진행되며 투사체와 지지 바닥은 원래 수명에 따라 정리됩니다.");
                    break;
                case 5:
                    link.Append(text, game.manager);
                    text.AppendLine($"회랑 배치 {corridor?.DeveloperBatch} · 스냅샷 {(corridor?.DeveloperHasSnapshot == true ? "관측" : "대기")} · 수신 시각 차이 {V3FrameMonitor.Number(corridor?.DeveloperPacketAgeMs ?? double.NaN)} ms");
                    break;
                case 6:
                    AppendPerformance(player);
                    text.AppendLine(frames.Status);
                    break;
                case 7:
                    text.AppendLine("표시는 현재 카메라에서 보이는 로컬 관측 자료입니다.");
                    text.AppendLine("체크포인트 · 회랑 타일 및 지지 · 근거리 Collider/Trigger 경계");
                    break;
            }
            SetText(output, text.ToString());
        }

        string GemSlot()
        {
            var gem = GemOwnership.Current;
            if (!gem || gem.State != GemState.Carried) return "—";
            if (gem.Owner == game.manager.LocalClientId && Local is { } local) return local.LobbySlot.ToString();
            var coordinator = game.manager.GetComponent<NetworkSpawnCoordinator>();
            return game.manager.IsHost && coordinator.TryGetSlot(gem.Owner, out int slot) ?
                slot.ToString() : Local is { } player ? (1 - player.LobbySlot).ToString() : "N/A";
        }

        void AppendPerformance(GameplayCharacter player)
        {
            frames.Append(text, player);
            V3FrameMonitor.AppendNumber(text.Append("RTT "), link.Rtt, true);
            V3FrameMonitor.AppendNumber(text.Append(" ms · TX/RX "), link.Tx);
            V3FrameMonitor.AppendNumber(text.Append('/'), link.Rx);
            text.Append(" B/s · NetworkObject ").AppendLine(game.manager.SpawnManager?.SpawnedObjects.Count.ToString() ?? "N/A");
            text.AppendLine($"위험 타일 {(risk < 0 ? "N/A" : risk.ToString())} · 화살 {game.Corridor?.DeveloperArrows.ToString() ?? "N/A"} · 활성 오디오(서비스) {TwinEdge.Audio.AudioService.DeveloperPlayingSources}");
        }

        static void SetText(Text label, string value)
        {
            if (label.text != value) label.text = value;
        }

        void OnPhase(FoundationPhase previous, FoundationPhase next)
        {
            if (next == FoundationPhase.Finished) ResetDevelopment();
        }

        void OnDisconnect(ulong id)
        {
            if (id == game.manager.LocalClientId || game.manager.IsHost) ResetDevelopment();
        }

        void ResetDevelopment()
        {
            if (IsOpen) CloseMenu();
            if (game.manager.IsHost)
                foreach (var peer in game.manager.ConnectedClientsList)
                    peer.PlayerObject?.GetComponent<GameplayCharacter>()?.ClearDeveloperPlayerRules();
            game.Corridor?.ClearDeveloperSchedule();
            if (debug) debug.Clear();
            link?.Restore(game.manager);
            frames?.Stop();
        }

        void OnDisable()
        {
            if (!game) return;
            game.state.FoundationPhaseChanged -= OnPhase;
            game.manager.OnClientDisconnectCallback -= OnDisconnect;
            ResetDevelopment();
            frames?.Dispose();
        }
    }

    internal sealed class V3FrameGraph : MaskableGraphic
    {
        const float RangeStepMs = 50;
        internal V3FrameMonitor Monitor { get; set; }
        internal float MaximumMs { get; private set; } = RangeStepMs;

        internal bool RefreshRange()
        {
            float peak = RangeStepMs;
            for (int i = 0; i < Monitor.Count; i++)
                peak = Mathf.Max(peak, Monitor.Historical(i));
            float next = Mathf.Ceil(peak / RangeStepMs) * RangeStepMs;
            if (MaximumMs == next) return false;
            MaximumMs = next;
            return true;
        }

        protected override void OnPopulateMesh(VertexHelper mesh)
        {
            mesh.Clear();
            var rect = GetPixelAdjustedRect();
            int count = Monitor?.Count ?? 0;
            float width = rect.width / V3FrameMonitor.HistoryLength;
            for (int i = 0; i < count; i++)
            {
                float left = rect.xMax - (count - i) * width;
                float bottom = rect.yMin;
                float top = bottom + Mathf.Clamp01(Monitor.Historical(i) / MaximumMs) * rect.height;
                int start = mesh.currentVertCount;
                mesh.AddVert(new Vector2(left, bottom), color, Vector2.zero);
                mesh.AddVert(new Vector2(left, top), color, Vector2.zero);
                mesh.AddVert(new Vector2(left + width * .86f, top), color, Vector2.zero);
                mesh.AddVert(new Vector2(left + width * .86f, bottom), color, Vector2.zero);
                mesh.AddTriangle(start, start + 1, start + 2);
                mesh.AddTriangle(start, start + 2, start + 3);
            }
        }
    }
}
#endif
