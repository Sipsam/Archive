#if UNITY_EDITOR || DEVELOPMENT_BUILD
using System;
using System.Collections;
using System.IO;
using System.Linq;
using TwinEdge.Gameplay;
using TwinEdge.Presentation;
using static TwinEdge.Gameplay.V3DeveloperCommand;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public sealed partial class V3GameplaySmoke
{
    IEnumerator RunDeveloperTools(GameStateManager game, GameplayCharacter remote)
    {
        var root = V3GameplayBootstrap.Current.Presentation;
        var own = player.GetComponent<GameplayCharacter>();
        var input = player.GetComponent<GameplayInput>();
        bool screenshots = Array.IndexOf(Environment.GetCommandLineArgs(), "-v3DeveloperScreenshots") >= 0;
        yield return Until(() => game.AcceptsGameplay && input.AcceptsInput, "Developer smoke starts on real Outbound");
        Check(!game.DeveloperEnabled, "Room defaults to no developer grants");
        yield return ExpectCommand(game, game.MatchIdentity, 0, 1, RestoreStamina, V3DeveloperResult.Unauthorized);
        yield return SyncContest("developer-denied", 90);
        if (host)
        {
            Check(game.SetDeveloperConsent(own, true), "Host explicitly grants self");
            Check(game.SetDeveloperConsent(remote, true), "Host explicitly grants current guest");
        }
        yield return Until(() => game.DeveloperGrant(own.LobbySlot) != 0, "Local grant replicated");
        Check(SystemInfo.graphicsDeviceType == UnityEngine.Rendering.GraphicsDeviceType.Direct3D11, "D3D11 Developer Player");

        yield return SyncContest("developer-metrics", 90);
        yield return new WaitForSecondsRealtime(2);
        yield return PresentationMetrics.Sample(evidence, ContestRole, "devtools-off");
        yield return SyncContest("developer-off", 90);
        yield return DeveloperKey(Key.F4);
        var overlay = root.transform.Find("Development Performance");
        Check(overlay && overlay.gameObject.activeSelf && input.AcceptsInput, "F4 overlay leaves gameplay input active");
        yield return PresentationMetrics.Sample(evidence, ContestRole, "devtools-f4");
        yield return SyncContest("developer-overlay", 90);
        // Exercise frames above the old graph ceiling after the timing sample.
        System.Threading.Thread.Sleep(85);
        yield return null;
        yield return new WaitForSecondsRealtime(.4f);
        var frameGraph = overlay.GetComponentInChildren<V3FrameGraph>();
        Check(frameGraph && frameGraph.MaximumMs >= 100, "F4 graph expands past 50 ms for a slow frame");
        var overlayLabel = overlay.GetComponentsInChildren<Text>().Single(t => t.text.Contains("RTT"));
        Check(overlayLabel.preferredHeight <= overlayLabel.rectTransform.rect.height,
            "F4 panel fits network and performance lines");
        if (screenshots) yield return Capture("overlay");
        yield return DeveloperKey(Key.F4);
        Check(!overlay.gameObject.activeSelf, "F4 hides overlay");

        yield return DeveloperKey(Key.F3, Key.W);
        Check(root.HasModal && Cursor.lockState == CursorLockMode.None && !input.AcceptsInput, "F3 takes same-frame gameplay input");
        yield return PresentationMetrics.Sample(evidence, ContestRole, "devtools-f3");
        yield return SyncContest("developer-menu", 90);
        var menu = root.Modals.Find("Development menu");
        var tabBounds = menu.GetComponentsInChildren<Button>().Single(button => button.name == "이동").GetComponent<RectTransform>();
        var viewport = menu.GetComponentInChildren<ScrollRect>().viewport;
        Check(tabBounds.rect.height < 85 && viewport.rect.height > 425, "Tab row leaves usable height for the scrolling body");
        if (screenshots) yield return Capture("menu");

        Click("성능");
        Click("기록 시작");
        yield return DeveloperKey(Key.Escape);
        Check(!root.HasModal && input.AcceptsInput, "Esc closes the F3 modal and returns gameplay input");
        yield return PresentationMetrics.Sample(evidence, ContestRole, "devtools-recording");
        yield return DeveloperKey(Key.F3);
        Click("기록 중지 및 내보내기");
        yield return Until(() => root.GetComponentsInChildren<Text>().Any(t => t.text.Contains("기록 저장 완료")),
            "CSV and summary export completed", 60);
        yield return null;

        Click("네트워크");
        yield return Until(() => Find("B").interactable, "Development UTP send simulator present");
        Click("B");
        yield return Until(() => root.GetComponentsInChildren<Text>().Any(t => t.text.Contains("50 ms ± 10 ms")),
            "Local profile B observed");
        Click("원래 설정");
        yield return Until(() => root.GetComponentsInChildren<Text>().Any(t => t.text.Contains("0 ms ± 0 ms")),
            "Local impairment settings restored");
        Click("플레이어");
        if (!host)
        {
            own.SetDeveloperPlayerRules(unlimited: true, invulnerable: true);
            Check(!own.DeveloperUnlimitedStamina && !own.DeveloperInvulnerable, "Client direct calls cannot enable server rules");
            Click("무한 스태미나 전환");
            Click("일반 피해 무적 전환");
            yield return Until(() => own.DeveloperUnlimitedStamina && own.DeveloperInvulnerable, "Client commands replicated");
            Click("스태미나 채우기");
            Click("지정 체크포인트 즉시 부활");
            yield return Until(() => own.RespawnCount.Value >= 1 && own.StaminaFraction >= .99f, "Client respawn and stamina");
            Click("이동");
            int opponentLife = remote.RespawnCount.Value;
            Click("상대");
            Click("산기슭 시작");
            yield return Until(() => remote.RespawnCount.Value > opponentLife, "Client teleports opponent");
            int localLife = own.RespawnCount.Value;
            Click("자신");
            Click("산기슭 시작");
            yield return Until(() => own.RespawnCount.Value > localLife, "Client teleports self");
            // First UI command was accepted. Replaying its revision must leave the rules unchanged.
            yield return ExpectCommand(game, game.MatchIdentity, game.DeveloperGrant(own.LobbySlot), 1,
                UnlimitedStamina, V3DeveloperResult.Stale);
            yield return ExpectCommand(game, game.MatchIdentity, game.DeveloperGrant(own.LobbySlot), 99,
                V3DeveloperCommand.Teleport, V3DeveloperResult.Invalid, target: 3);
        }
        yield return SyncContest("developer-client-actions", 90);
        if (host)
        {
            Check(remote.DeveloperInvulnerable && remote.DeveloperUnlimitedStamina, "Host sees client-issued rules");
            Check(game.SetDeveloperConsent(remote, false), "Host revokes the current guest grant");
            Check(!remote.DeveloperInvulnerable && !remote.DeveloperUnlimitedStamina, "Revocation clears developer rules");
            Click("무한 스태미나 전환");
            Click("일반 피해 무적 전환");
            Check(own.DeveloperUnlimitedStamina && own.DeveloperDamageImmune, "Host uses the common command interface");
            Click("지정 체크포인트 즉시 부활");
        }
        else
        {
            yield return Until(() => game.DeveloperGrant(own.LobbySlot) == 0 && !own.DeveloperInvulnerable, "Revocation replicated");
            yield return ExpectCommand(game, game.MatchIdentity, 0, 99, RestoreStamina, V3DeveloperResult.Unauthorized);
        }
        yield return DeveloperKey(Key.F3);
        yield return DeveloperKey(Key.M);
        Check(root.HasModal, "Existing M map opens");
        yield return DeveloperKey(Key.F3);
        Check(root.Modals.Find("Development menu").gameObject.activeSelf == false, "F3 leaves map ownership alone");
        yield return DeveloperKey(Key.M);
        Check(!root.HasModal, "Existing M map closes");
        bool firstPerson = LocalPresentationSettings.PrefersFirstPerson;
        yield return DeveloperKey(Key.V);
        Check(LocalPresentationSettings.PrefersFirstPerson != firstPerson, "Existing V view input works");
        yield return DeveloperKey(Key.V);
        var before = player.transform.position;
        SetControlKeys(Key.W);
        yield return new WaitForSecondsRealtime(.45f);
        SetControlKeys();
        Check(Vector3.ProjectOnPlane(player.transform.position - before, Vector3.up).magnitude > .4f,
            "Owner movement works with developer views closed");
        int originalCanvasCount = root.GetComponentsInChildren<Canvas>(true).Length;
        int originalModalChildren = root.Modals.childCount;
        for (int i = 0; i < 3; i++)
        {
            yield return DeveloperKey(Key.F3);
            yield return DeveloperKey(Key.F4);
            yield return DeveloperKey(Key.F3);
            yield return DeveloperKey(Key.F4);
        }
        Check(root.GetComponentsInChildren<Canvas>(true).Length == originalCanvasCount &&
            root.Modals.childCount == originalModalChildren, "Repeated toggles reuse the menu and overlay canvas");
        yield return SyncContest("developer-movement", 90);
        if (host)
        {
            yield return DeveloperKey(Key.F3);
            Click("이동");
            int ownLife = own.RespawnCount.Value, peerLife = remote.RespawnCount.Value;
            Click("두 플레이어");
            Click("산기슭 시작");
            yield return Until(() => own.RespawnCount.Value > ownLife && remote.RespawnCount.Value > peerLife,
                "Host teleports both using life reset");
            Click("자신");
            Click("성채 B 퍼즐방");
            var castle = CastleGameplay.Current;
            yield return Until(() => castle.RoleForSlot(own.LobbySlot) == CastleRole.B && !castle.RolesLocked,
                "approved Host B-room preset selects B through room admission");
            Click("상대");
            Click("성채 A 퍼즐방");
            yield return Until(() => castle.RoleForSlot(remote.LobbySlot) == CastleRole.A && !castle.RolesLocked,
                "approved Client A-room preset selects A through room admission");
            Click("경기");
            Click("성채 퍼즐 시험 해금");
            yield return Until(() => castle.DoorOpen && castle.Stage == 4 && Enumerable.Range(0, 4).All(i => castle.SolvedCode(i) != 0),
                "authorized Castle test unlock retains all four sewer records");
            Click("이동");
            Click("두 플레이어");
            Click("지하 협동 구간");
            var cave = UndergroundGameplay.Current;
            yield return Until(() => Vector3.Distance(own.transform.position, cave.Entry) < 4 &&
                Vector3.Distance(remote.transform.position, cave.Entry) < 4, "Underground start preset places both at the common approach");
            Check(cave.RoleForSlot(own.LobbySlot) == UndergroundRole.Unassigned &&
                cave.RoleForSlot(remote.LobbySlot) == UndergroundRole.Unassigned, "Common approach does not select a role");

            Click("경기");
            Click("지하 봉인 시험 · 두 플레이어 제단 배치");
            yield return Until(() => cave.Seal == UndergroundSeal.ReadyForCooperation,
                "Seal preset provisions roles and admits both assigned altar positions");
            Check(cave.RolesLocked && cave.RoleForSlot(own.LobbySlot) == UndergroundRole.A &&
                cave.RoleForSlot(remote.LobbySlot) == UndergroundRole.B && GemOwnership.Current.State == GemState.Sealed,
                "Seal preset can stage missing underground roles independently of Castle roles");
            Click("복로 준비 · 봉인 해제 후 실제 E 획득");
        }
        yield return Until(() => game.Phase == FoundationPhase.SealPending && GemOwnership.Current.State == GemState.Available,
            "Replicated staged seal and available gem", 15);
        if (host) yield return DeveloperKey(Key.F3);
        yield return SyncContest("developer-seal", 90);
        if (host)
        {
            yield return Until(() => own.CanContestFinish && Vector3.Distance(own.transform.position, GemOwnership.Current.Position) < 6,
                "Host arrived at staged altar", 15);
            Vector3 gem = GemOwnership.Current.Position;
            player.PlaceAtOwner(V3GameplayBootstrap.SafeGround(gem + Vector3.back * 1.3f), Quaternion.identity);
            yield return Until(() => own.CanContestFinish, "Grounded in the dedicated pickup test station");
            GemOwnership.Current.RequestAcquire();
        }
        yield return Until(() => game.Phase == FoundationPhase.Return && game.AcceptsGameplay,
            "First pickup follows production Return transition", 15);
        if (host)
        {
            yield return new WaitForSecondsRealtime(1);
            yield return DeveloperKey(Key.F3);
            Click("현재 보석 드롭 · 기존 보호 시간 적용");
        }
        yield return Until(() => GemOwnership.Current.State == GemState.Dropped, "Developer gem drop replicated");
        yield return SyncContest("developer-gem-dropped", 90);
        if (host)
        {
            Click("자신");
            Click("복로 보석 지급 · 선택한 한 명");
            Check(GemOwnership.Current.State == GemState.Carried &&
                GemOwnership.Current.Owner == own.OwnerClientId, "Developer gem grant accepted");
            Click("회랑 시험 스케줄러 시작");
            var hall = V3GameplayBootstrap.Current.Corridor;
            yield return Until(() => hall.State == CorridorLifecycle.Running, "Host starts corridor test epoch");
            Click("함정");
            Click("신규 발동 일시 정지");
            Click("밀도 50%");
            Check(hall.DeveloperHoldAdmissions && hall.DeveloperDensity == .5, "Corridor developer hold and density set");
            Click("기본 밀도 복원");
            Check(hall.DeveloperDensity == 1 && hall.DeveloperHoldAdmissions, "Approved density restored while held");
            var field = root.Modals.GetComponentInChildren<InputField>();
            int announced = hall.Announced;
            int tile = 0;
            while (tile < hall.Layout.tiles.Length && hall.DeveloperActivation(tile).Revision != 0) tile++;
            Check(tile < hall.Layout.tiles.Length, "Available test tile");
            field.text = (tile + 1).ToString();
            Click("Spike 발동");
            yield return Until(() => hall.Announced > announced && hall.ObservedTileDanger(tile), "Manual spike uses scheduled warning and active pipeline");
            yield return Until(() => !hall.ObservedTileDanger(tile), "Manual spike expires naturally");
            Click("재개");
            Click("이동");
            Click("자신");
            Click("회랑 입구");
            yield return Until(() => hall.Layout.entrySafeZone.Contains(player.transform.position), "Saved corridor entrance teleport");
            yield return DeveloperKey(Key.F3);
        }
        yield return SyncContest("developer-traps", 90);
        if (!host)
            Check(V3GameplayBootstrap.Current.Corridor.Ready, "Client received existing corridor snapshot or batch stream");
        string code = sessions.CurrentJoinCode;
        if (!host)
        {
            manager.Shutdown();
            yield return Until(() => !manager.IsListening && !sessions.HasSession, "Developer client disconnected", 80);
        }
        else
        {
            yield return Until(() => !game.IsGameReady, "Developer Host observed peer departure", 80);
            Check(!own.DeveloperInvulnerable && !own.DeveloperUnlimitedStamina, "Peer disconnect clears Host rules");
        }
        yield return SyncContest("developer-disconnected", 90);
        if (!host)
        {
            var join = sessions.JoinRoomAsync(code);
            yield return Until(() => join.IsCompleted && sessions.HasSession, "Development client rejoined", 80);
        }
        yield return Until(() => game.IsGameReady && game.Phase == FoundationPhase.Return &&
            V3GameplayBootstrap.Current.Corridor?.Ready == true, "Return and corridor snapshot restored after rejoin", 90);
        player = manager.LocalClient.PlayerObject.GetComponent<PlayerMovement>();
        own = player.GetComponent<GameplayCharacter>();
        Check(!own.DeveloperInvulnerable && !own.DeveloperUnlimitedStamina, "Developer flags reset after rejoin");

        if (host)
        {
            // Result isolation uses the stored finish and existing approval. This is developer test placement.
            Check(game.SetDeveloperConsent(own, true), "Host grants self again after rejoin");
            ContestPlace(MarkerPoint("Mountain.V3.ReturnFinish"), Quaternion.identity);
            yield return Until(() => own.CanContestFinish, "Developer result station supported", 30);
            if (GemOwnership.Current.State != GemState.Carried)
                yield return ExpectCommand(game, game.MatchIdentity, game.DeveloperGrant(own.LobbySlot), 999,
                    GiveGem, V3DeveloperResult.Applied);
        }
        yield return Until(() => game.Phase == FoundationPhase.Finished && game.HasWinner, "Existing finish approval completes the fixture", 45);
        Check(!own.DeveloperInvulnerable && !own.DeveloperUnlimitedStamina, "Finished clears developer flags");
        ulong match = game.MatchIdentity;
        yield return SyncContest("developer-rematch-consent", 90);
        game.SetRematchConsentRpc(match, true);
        yield return Until(() => V3GameplayBootstrap.Current && V3GameplayBootstrap.Current.state != game &&
            V3GameplayBootstrap.Current.state.IsGameReady, "Same-room rematch is ready", 145);
        var next = V3GameplayBootstrap.Current.state;
        var nextPlayer = manager.LocalClient.PlayerObject.GetComponent<GameplayCharacter>();
        Check(next.MatchIdentity != match && next.Phase == FoundationPhase.WaitingForPlayers &&
            GemOwnership.Current.State == GemState.Sealed && !nextPlayer.DeveloperInvulnerable &&
            !nextPlayer.DeveloperUnlimitedStamina, "New match resets gem and developer rules");
        Check(!next.DeveloperEnabled && !next.DeveloperCommandsUsed, "New match clears consent and test status");
        yield return SyncContest("developer-rematch-reset", 90);
        if (host)
        {
            Check(next.SetDeveloperConsent(nextPlayer, true), "Consent can be granted in the rebuilt lobby");
            yield return ExpectCommand(next, match, next.DeveloperGrant(nextPlayer.LobbySlot), 1,
                RestoreStamina, V3DeveloperResult.Stale);
        }
        yield return SyncContest("developer-rematch-ready", 90);
        if (host) yield return Until(() => !next.IsGameReady, "Developer client left", 80);
        var leave = sessions.LeaveRoomAsync();
        yield return Until(() => leave.IsCompleted && !manager.IsListening, "Developer room closed");
        File.WriteAllText(Path.Combine(evidence, ContestRole + "-pass.txt"), "PASS: isolated Development controls and CSV export.");
        Application.Quit(failed ? 2 : 0);

        IEnumerator Capture(string view)
        {
            yield return new WaitForSecondsRealtime(.6f);
            ScreenCapture.CaptureScreenshot(Path.Combine(evidence, ContestRole + "-developer-" + view + ".png"));
            yield return new WaitForEndOfFrame();
            yield return null;
        }

        Button Find(string name) => root.Modals.GetComponentsInChildren<Button>().Single(button => button.name == name);
        void Click(string name)
        {
            var button = Find(name);
            Check(button.interactable, "Action available " + name);
            button.onClick.Invoke();
        }
    }

    IEnumerator ExpectCommand(GameStateManager game, ulong match, uint grant, uint revision,
        V3DeveloperCommand command, V3DeveloperResult expected, int target = 0)
    {
        V3DeveloperResult? actual = null;
        void Receive(uint request, V3DeveloperResult result)
        {
            if (request == revision) actual = result;
        }

        game.DeveloperCommandCompleted += Receive;
        game.RequestDeveloperCommandRpc(match, grant, revision, game.ActionRevision, command, target, 0, 0);
        yield return Until(() => actual.HasValue, $"Developer command response {expected}");
        game.DeveloperCommandCompleted -= Receive;
        Check(actual == expected, $"Developer command response {expected}, received {actual}");
    }

    IEnumerator DeveloperKey(params Key[] keys)
    {
        SetControlKeys(keys);
        yield return null;
        yield return null;
        SetControlKeys();
        yield return null;
        yield return null;
    }
}
#endif
