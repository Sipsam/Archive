#if UNITY_EDITOR || DEVELOPMENT_BUILD
using System;
using System.Collections;
using System.IO;
using System.Linq;
using TwinEdge.Gameplay;
using TwinEdge.Presentation;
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
        Check(V3DeveloperSession.Explicit && V3DeveloperSession.CanModify(game) == host, "Developer room authority matches role");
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
        Check(Find("무한 스태미나 전환").interactable == host, "Client cannot use Host-only buttons");
        if (!host)
        {
            Find("무한 스태미나 전환").onClick.Invoke();
            own.SetDeveloperPlayerRules(unlimited: true, invulnerable: true);
            Check(!own.DeveloperUnlimitedStamina && !own.DeveloperInvulnerable, "Client-side calls cannot enable server rules");
        }
        else
        {
            Click("무한 스태미나 전환");
            Click("일반 피해 무적 전환");
            Check(own.DeveloperUnlimitedStamina && own.DeveloperDamageImmune, "Host rules toggled");
            Click("지정 체크포인트 즉시 부활");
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
            Click("두 플레이어");
            Click("산기슭 시작");
            yield return Until(() => own.RespawnCount.Value >= 2 && remote.RespawnCount.Value >= 1, "Host teleports both using life reset");
            Click("경기");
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
            yield return DeveloperKey(Key.F3);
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
            own.SetDeveloperPlayerRules(unlimited: true, invulnerable: true);
            ContestPlace(MarkerPoint("Mountain.V3.ReturnFinish"), Quaternion.identity);
            yield return Until(() => own.CanContestFinish, "Developer result station supported", 30);
            if (GemOwnership.Current.State != GemState.Carried)
                Check(GemOwnership.Current.GiveDeveloperGem(own), "Developer Return gem grant");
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
