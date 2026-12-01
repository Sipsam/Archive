#if UNITY_EDITOR || DEVELOPMENT_BUILD
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using TwinEdge.Levels;
using TwinEdge.Presentation;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using Unity.Profiling;
using UnityEngine.Profiling;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

namespace TwinEdge.Gameplay
{
    // One session from the ordinary start spawn. Isolated fixtures have their own entry points.
    public sealed class FullMatchRelayReplay : MonoBehaviour
    {
        public bool Host => Role == "host";
        public string Role { get; private set; }
        public string Output { get; private set; }
        public NetworkManager Manager { get; private set; }
        public GameStateManager Game { get; private set; }
        public PlayerMovement Player { get; private set; }
        public Keyboard Keyboard { get; private set; }
        internal string Scenario { get; private set; }
        internal bool FullIntegration => isolatedLink == null;
        internal bool TakesHall => Scenario == "Full2" || Host;
        internal int CastleLane => Host == (Scenario == "Full1") ? 0 : 1;
        internal int UndergroundLane => 1 - CastleLane;
        internal bool FirstGemAttempt => Scenario == "Full1" ? !TakesHall : UndergroundLane == 0;

        string Partner => Host ? "client" : "host";
        string polePlan, returnPlan, stage, isolatedLink;
        bool screenshots, failed;
        Gamepad gamepad;
        GameplayCharacter character;
        bool started;
        float nextSample, peakFrame;
        double frameSeconds;
        int frames;
        long totalGcBytes, peakGcBytes;
        ProfilerRecorder gcBytes, drawCalls;
        readonly V3DeveloperLink link = new();
        StreamWriter frameLog;
        readonly FrameTiming[] frameTiming = new FrameTiming[1];
        ValleyConfigV3 valley;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Install()
        {
            var args = Environment.GetCommandLineArgs();
            string role = Arg(args, "-fullMatchRelay");
            if (role == null) return;
            string output = Arg(args, "-fullMatchEvidence");
            string pole = Arg(args, "-mountainPolePlan");
            string back = Arg(args, "-returnPlan");
            string link = Arg(args, "-fullMatchLink");
            string scenario = Arg(args, "-fullScenario") ?? "Full1";
            if (role is not ("host" or "client") || string.IsNullOrWhiteSpace(output) ||
                scenario is not ("Full1" or "Full2") ||
                !Path.IsPathFullyQualified(output) || (link != "mountainEntry" && (!File.Exists(pole) || !File.Exists(back))))
            {
                Debug.LogError("Use -fullMatchRelay host|client, -fullMatchEvidence <absolute directory>, -mountainPolePlan <plan>, and -returnPlan <plan>.");
                Application.Quit(2);
                return;
            }
            Directory.CreateDirectory(output);
            var replay = new GameObject(nameof(FullMatchRelayReplay)).AddComponent<FullMatchRelayReplay>();
            replay.Role = role;
            replay.Scenario = scenario;
            replay.Output = output;
            replay.polePlan = pole;
            replay.returnPlan = back;
            replay.isolatedLink = link;
            replay.screenshots = args.Contains("-fullMatchScreenshots");
        }

        static string Arg(string[] args, string key)
        {
            int index = Array.IndexOf(args, key);
            return index >= 0 && index + 1 < args.Length ? args[index + 1] : null;
        }

        IEnumerator Start()
        {
            Application.runInBackground = true;
            if (FullIntegration || isolatedLink == "finish") LocalGraphicsSettings.ApplyFullReplayGraphics();
            else Application.targetFrameRate = 60;
            Application.logMessageReceived += ObserveLog;
            InputSystem.settings = Instantiate(InputSystem.settings);
            InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
            gamepad = InputSystem.AddDevice<Gamepad>();
            Keyboard = InputSystem.AddDevice<Keyboard>();
            var bootstrap = FindFirstObjectByType<V3GameplayBootstrap>();
            Manager = bootstrap.manager;
            Game = bootstrap.state;
            stage = "load V3";
            File.WriteAllText(Evidence("environment.txt"),
                $"{Application.unityVersion} | {SystemInfo.operatingSystem} | {SystemInfo.processorType} | " +
                $"{SystemInfo.graphicsDeviceType} {SystemInfo.graphicsDeviceName} | {Screen.width}x{Screen.height} | " +
                $"scenario={Scenario} quality={LocalGraphicsSettings.Quality} cap={Application.targetFrameRate} " +
                $"vsync={QualitySettings.vSyncCount}\n");
            var finishObject = default(GameObject);
            yield return Until(() => (finishObject = GameObject.Find("V3 Summit Finish")) != null, "level loaded", 90);
            var finish = finishObject.GetComponent<BoxCollider>();
            valley = FindObjectsByType<ValleySectionV3>(FindObjectsSortMode.None).First(s => s.part == ValleyPartV3.Bridge).config;

            stage = "Relay room";
            string roomFile = Path.Combine(Output, "room.txt");
            if (Host)
            {
                var task = bootstrap.sessions.CreateRoomAsync();
                yield return Until(() => task.IsCompleted, "Relay create request completed", 90);
                Require(bootstrap.sessions.HasSession && Game.Phase == FoundationPhase.WaitingForPlayers,
                    "Host relay lobby is waiting for the second player");
                File.WriteAllText(roomFile + ".tmp", bootstrap.sessions.CurrentJoinCode);
                File.Move(roomFile + ".tmp", roomFile);
            }
            else
            {
                yield return Until(() => File.Exists(roomFile), "Host published room code", 105);
                var task = bootstrap.sessions.JoinRoomAsync(File.ReadAllText(roomFile));
                yield return Until(() => task.IsCompleted, "Relay join request completed", 90);
                Require(bootstrap.sessions.HasSession, "Client joined Relay");
            }

            if (FullIntegration) yield return StartFromLobby(bootstrap);
            else yield return RelayMatchStart.Run(Game);
            yield return Until(() => Manager.LocalClient?.PlayerObject != null && Game.CanPlay &&
                Game.Phase == FoundationPhase.Outbound && CooperativePole.Current != null, "both peers ready and the host started the match", 90);
            Player = Manager.LocalClient.PlayerObject.GetComponent<PlayerMovement>();
            character = Player.GetComponent<GameplayCharacter>();
            Player.GetComponent<GameplayInput>().SimulateCapturedCursor = true;
            var trail = FindFirstObjectByType<MountainSectionV3>().config.entryTrail;
            Require(Vector3.Distance(Player.transform.position, trail[1]) < 3f, "player spawned at the trailhead");
            Require(!finish.bounds.Contains(Player.transform.position + Vector3.up * .3f), "initial spawn is outside the finish");
            Require(character.RespawnCount.Value == 0, "ordinary spawn required no respawn");
            yield return Barrier("normal-spawns");
            bool isolatedMountain = isolatedLink is "mountain" or "mountainEntry";
            if (isolatedMountain && Camera.main is Camera spawnCamera)
                File.WriteAllText(Evidence("spawn-camera.txt"),
                    $"feet={Player.transform.position:F3} position={spawnCamera.transform.position:F3} " +
                    $"forward={spawnCamera.transform.forward:F3} verticalFov={spawnCamera.fieldOfView:F1}");
            Capture("normal-spawn");
            gcBytes = ProfilerRecorder.StartNew(ProfilerCategory.Memory, "GC Allocated In Frame");
            drawCalls = ProfilerRecorder.StartNew(ProfilerCategory.Render, "Draw Calls Count");
            if (FullIntegration)
            {
                frameLog = new StreamWriter(Evidence("frame-times.csv"));
                frameLog.WriteLine("stage,frameMs");
            }
            started = true;

            if (isolatedLink != null && !isolatedMountain)
            {
                yield return ReplayLink(finish);
                yield return CompleteIsolatedLink();
                yield break;
            }

            stage = "mountain-entry-trail";
            Record("begin");
            var trailLane = Vector3.right * (Host ? -1.5f : 1.5f);
            if (isolatedMountain)
            {
                yield return Until(() => Player.IsGrounded && Camera.main != null, "grounded at the trailhead with an owner camera");
                Keys(Key.W, Key.LeftShift);
                yield return Until(() => character.SprintAllowed && Vector3.ProjectOnPlane(Player.Velocity, Vector3.up).magnitude > 4.7f,
                    "sprint input accelerated on the foothill", 3);
                Keys();
                yield return Walk(trail[1] + trailLane * 8, .6f, false);
                float jumpStart = Player.transform.position.y;
                yield return Tap(Key.Space);
                yield return Until(() => Player.transform.position.y > jumpStart + .25f, "jump lifted off the foothill", 2);
                yield return Until(() => Player.IsGrounded, "jump landed at the side of the approach", 4);
                yield return Walk(trail[1] + trailLane, .55f, false);
                Require(character.RespawnCount.Value == 0, "walking off and rejoining the approach kept the player on terrain");
                yield return Barrier("foothill-sprint-jump-rejoin");
            }
            for (int i = 2; i < trail.Length; i++)
            {
                Vector3 from = trail[i - 1], to = trail[i];
                // Keep each leg short so players stay in their lane on the steep, curved approach.
                int steps = Mathf.CeilToInt(Vector3.Distance(from, to) / 3f);
                for (int step = 1; step <= steps; step++)
                    yield return Walk(Vector3.Lerp(from, to, step / (float)steps) + trailLane, .55f, false);
                if (i == trail.Length / 2) Capture("mountain-uphill");
            }
            Require(Game.Phase == FoundationPhase.Outbound && !Game.HasWinner, "passing the finish on the outbound trail cannot end the match");
            Record("end");
            if (isolatedLink == "mountainEntry")
            {
                yield return CompleteIsolatedLink();
                yield break;
            }
            yield return Segment("mountain-outbound", CreateDriver<MountainPoleRelayReplay>().ReplayFromSpawn(this, polePlan));
            Require(character.CheckpointName.Value.ToString().EndsWith("Big summit", StringComparison.Ordinal),
                "summit checkpoint captured");
            if (isolatedLink == "mountain")
            {
                yield return CompleteIsolatedLink();
                yield break;
            }
            var bridge = CreateDriver<BridgeRelaySmoke>();
            yield return Segment("bridge-outbound", bridge.ReplayOutbound(this));
            var installedBridge = BridgeGameplay.Current;
            Require(installedBridge.CompletedDeliveries == 13 && installedBridge.InstalledCount == installedBridge.PlankCount,
                "all thirteen timbers installed by normal interaction");
            yield return ReplayMiddleCourse();
            yield return ReplayBridgeReturn(bridge, "bridge-return");
            yield return ReplayFinish(finish);
            started = false;
            File.WriteAllText(Evidence("full-match-pass.txt"), State());
            yield return Barrier("both-pass");
            Application.Quit(0);
        }

        IEnumerator StartFromLobby(V3GameplayBootstrap bootstrap)
        {
            var action = bootstrap.Presentation.GetComponentsInChildren<Button>(true).Single(button => button.name == "준비");
            yield return Until(() => Game.IsSpawned && Game.Phase == FoundationPhase.WaitingForPlayers &&
                Game.ConnectedPlayerCount == 2 && action.isActiveAndEnabled && action.IsInteractable() &&
                (!Host || Game.HostCanStart), Host ? "Host Start button available" : "Client Ready button available", 90);
            var mouse = InputSystem.AddDevice<Mouse>();
            try { yield return Click(action, mouse); }
            finally { InputSystem.RemoveDevice(mouse); }
            if (!Host)
                yield return Until(() => Game.ClientReady || Game.Phase >= FoundationPhase.Preparing,
                    "server accepted the Client Ready input");
            yield return Until(() => Game.Phase >= FoundationPhase.Preparing, "server accepted the Host Start input");
        }

        internal static IEnumerator Click(Button button, Mouse mouse)
        {
            var rect = (RectTransform)button.transform;
            var point = RectTransformUtility.WorldToScreenPoint(null, rect.TransformPoint(rect.rect.center));
            InputSystem.QueueStateEvent(mouse, new MouseState { position = point });
            yield return null;
            InputSystem.QueueStateEvent(mouse, new MouseState { position = point }.WithButton(MouseButton.Left));
            yield return null;
            InputSystem.QueueStateEvent(mouse, new MouseState { position = point });
            yield return null;
        }

        IEnumerator ReplayFinish(BoxCollider finish)
        {
            bool carrier = GemOwnership.Current.Owner == Player.OwnerClientId;
            if (carrier) yield return Until(() => File.Exists(Path.Combine(Output, Partner + "-noncarrier-in-finish.txt")),
                "non-carrier entered finish first", 450);
            stage = "mountain-return";
            Record("begin");
            yield return CreateDriver<MountainReturnRelaySmoke>().ReplayFromSummit(this, returnPlan);
            Record("end", true);

            stage = "summit-finish";
            // Clear the development interaction cube before turning toward the finish.
            var sample = V3GameplayBootstrap.Current.interactionSample.GetComponent<Collider>().bounds;
            float side = carrier ? -1 : 1;
            float laneX = sample.center.x + side * (sample.extents.x + 2.5f);
            yield return Walk(new Vector3(laneX, finish.transform.position.y, sample.max.z + 3), .35f, false);
            yield return Walk(new Vector3(laneX, finish.transform.position.y, sample.min.z - 3), .35f, false);
            Require(Player.IsGrounded, "grounded past the interaction sample");
            Vector3 finishApproach = finish.transform.position + Vector3.right * (side * 3);
            yield return Walk(finishApproach, .35f, false);
            yield return Walk(finish.transform.position, .45f, false,
                () => finish.bounds.Contains(Player.transform.position + Vector3.up * .3f));
            Require(finish.bounds.Contains(Player.transform.position + Vector3.up * .3f), "actual feet in finish volume");
            if (!carrier)
            {
                yield return new WaitForSeconds(.8f);
                Require(!Game.HasWinner && Game.Phase == FoundationPhase.Return, "finish denied without gem");
                File.WriteAllText(Evidence("noncarrier-in-finish.txt"), "Return");
                yield return Walk(finishApproach);
            }
            yield return Until(() => Game.Phase == FoundationPhase.Finished && Game.HasWinner, "server finalized winner", 465);
            var elapsed = Game.ElapsedSeconds;
            var winner = Game.WinnerClientId;
            Require(winner == GemOwnership.Current.Owner && !Game.CanPlay, "winner is the gem owner and play is closed");
            // The river's two-second hull rebuild must complete without moving either finalist.
            yield return new WaitForSeconds(3);
            Require(Game.Phase == FoundationPhase.Finished && Game.CurrentState == GameState.Finished &&
                Game.ElapsedSeconds == elapsed && Game.WinnerClientId == winner, "phase, timer and winner stable after Finished");
            Record("finish", true);
            File.WriteAllText(Evidence("result.txt"), FormattableString.Invariant($"{winner},{elapsed:R}"));
            File.WriteAllText(Evidence("outcome.txt"), $"player={Player.OwnerClientId} outcome={(winner == Player.OwnerClientId ? "Victory" : "Defeat")}");
            yield return Barrier("winner-replicated");
            Require(File.ReadAllText(Evidence("result.txt")) == File.ReadAllText(Path.Combine(Output, Partner + "-result.txt")),
                "same winner and final timer on both peers");
            started = false;
            yield return Barrier("finish-verified");
        }

        IEnumerator Segment(string label, IEnumerator action, float timeout = 140)
        {
            MarkStage(label);
            yield return action;
            yield return Barrier(label, timeout);
            Record("end", true);
        }

        internal void MarkStage(string label)
        {
            stage = label;
            Record("begin");
        }

        T CreateDriver<T>() where T : MonoBehaviour
        {
            var driver = gameObject.AddComponent<T>();
            // The coordinator runs these coroutines. On their own, Start opens an isolated Relay room.
            driver.enabled = false;
            return driver;
        }

        IEnumerator ReplayMiddleCourse(bool fromDock = false)
        {
            Vector3 lower = RiverGameplay.Current.Landing(false, Host ? 0 : 1).position;
            Vector3 upper = RiverGameplay.Current.Landing(true, Host ? 0 : 1).position;
            var river = CreateDriver<RiverRelayReplay>();
            if (!fromDock) yield return Segment("canyon-descent", Canyon(false, lower));
            yield return Segment("river-outbound", river.ReplayCrossing(this, false));

            var castle = CastleGameplay.Current;
            yield return Segment("upper-dock-to-castle", CastleApproach(upper, castle, false));
            yield return Segment("castle-and-underground", CreateDriver<CastleRelayReplay>().ReplayFromGate(this));
            Require(Game.Phase == FoundationPhase.Return && GemOwnership.Current.State == GemState.Carried, "normal Return with a carrier");

            yield return Segment("castle-to-upper-dock", CastleApproach(upper, castle, true));
            yield return Segment("river-return", river.ReplayCrossing(this, true));
            yield return Segment("canyon-ascent", Canyon(true, lower));
            if (FullIntegration)
            {
                var corridor = V3GameplayBootstrap.Current.Corridor;
                yield return Until(() => corridor.Bridge == 3 && corridor.State == CorridorLifecycle.Stopped,
                    "both physical bridge checkpoints stop the traps for the match");
            }
        }

        IEnumerator ReplayLink(BoxCollider finish)
        {
            int slot = Host ? 0 : 1;
            var river = RiverGameplay.Current;
            var bridge = BridgeGameplay.Current;
            var castle = CastleGameplay.Current;
            Vector3 side = Vector3.right * (Host ? -1.2f : 1.2f);
            stage = "isolated-" + isolatedLink;
            Pose setup;
            switch (isolatedLink)
            {
                case "canyon":
                case "middle":
                    setup = new Pose(V3GameplayBootstrap.SafeGround(bridge.EndPoint + Vector3.forward * 3 + side),
                        Quaternion.identity);
                    break;
                case "approach":
                    setup = river.Landing(true, slot);
                    break;
                case "river":
                case "riverDownstream":
                    setup = river.Landing(false, slot);
                    break;
                case "summit":
                case "finish":
                    var plan = JsonUtility.FromJson<MountainPolePlan>(File.ReadAllText(polePlan));
                    var final = plan.actions.Last(action => action.kind == "Rotate");
                    bool hostPivot = plan.actions.Count(action => action.kind == "Swap") % 2 == 0;
                    Vector3 landing = Host == hostPivot ? final.pivot :
                        PoleGeometry.Endpoint(final.pivot, CooperativePole.Current.length, final.yaw, final.pitch);
                    setup = new Pose(V3GameplayBootstrap.SafeGround(landing), Quaternion.identity);
                    break;
                case "castle":
                case "castleWalk":
                    setup = new Pose(V3GameplayBootstrap.SafeGround(castle.World(Host ? -1 : 2, 0, -19)),
                        Quaternion.identity);
                    break;
                default:
                    throw new ArgumentException($"Unknown isolated link: {isolatedLink}");
            }
            // Explicit isolated setup. The normal match never enters this code path.
            Player.PlaceAtOwner(setup.position, setup.rotation);
            yield return Barrier("isolated-placement");
            switch (isolatedLink)
            {
                case "canyon":
                    var lower = river.Landing(false, slot).position;
                    yield return Segment("isolated-canyon-descent", Canyon(false, lower, sprint: !Host));
                    Require(Mathf.Abs(Player.transform.position.y - lower.y) < .4f && Player.IsGrounded, "stood on lower dock");
                    yield return Barrier("stair-descent");
                    if (Host)
                    {
                        Require(Game.AdvanceFoundation(FoundationPhase.SealPending), "stair fixture seal");
                        Require(Game.AdvanceFoundation(FoundationPhase.Return), "stair fixture Return phase");
                    }
                    yield return Until(() => Game.Phase == FoundationPhase.Return, "stair Return phase");
                    yield return Segment("isolated-canyon-ascent", Canyon(true, lower, sprint: Host));
                    Require(Mathf.Abs(Player.transform.position.y - bridge.EndPoint.y) < .4f && Player.IsGrounded,
                        "stood at canyon end of bridge");
                    break;
                case "approach":
                    var upper = river.Landing(true, slot).position;
                    yield return Segment("isolated-upper-to-castle", CastleApproach(upper, castle, false));
                    Require(Mathf.Abs(Player.transform.position.y - castle.World(0, 0, -19).y) < 1 && Player.IsGrounded,
                        "stood near the castle gate");
                    yield return Segment("isolated-castle-to-upper", CastleApproach(upper, castle, true));
                    Require(Mathf.Abs(Player.transform.position.y - upper.y) < .4f && Player.IsGrounded, "stood on upper dock");
                    break;
                case "summit":
                    yield return Segment("isolated-summit-through-bridge", CreateDriver<BridgeRelaySmoke>().ReplayOutbound(this));
                    break;
                case "finish":
                    yield return ReplayIsolatedFinish(finish);
                    break;
                case "castle":
                    yield return Segment("isolated-castle-and-underground", CreateDriver<CastleRelayReplay>().ReplayFromGate(this));
                    Require(Game.Phase == FoundationPhase.Return && GemOwnership.Current.State == GemState.Carried,
                        "real seal, pickup and castle exit");
                    break;
                case "castleWalk":
                    // Exercise different camera headings without rotating or moving the player.
                    var orbit = V3GameplayBootstrap.Current.standbyCamera.GetComponent<ThirdPersonCamera>();
                    orbit.FaceSpawn(Quaternion.Euler(0, Host ? 33 : 137, 0));
                    yield return null;
                    yield return Segment("isolated-castle-walk", CreateDriver<CastleRelayReplay>().ReplayFromGate(this, walkOnly: true));
                    Require(Game.Phase == FoundationPhase.Outbound && castle.Crossed == 3,
                        "both peers walked through the basement door");
                    break;
                case "middle":
                case "river":
                    yield return ReplayMiddleCourse(isolatedLink == "river");
                    break;
                case "riverDownstream":
                    var riverReplay = CreateDriver<RiverRelayReplay>();
                    yield return Segment("isolated-river-outbound", riverReplay.ReplayCrossing(this, false));
                    var gem = GemOwnership.Current;
                    if (Host)
                    {
                        Require(Game.AdvanceFoundation(FoundationPhase.SealPending), "isolated downstream seal setup");
                        gem.UnlockServer(Player.transform.position + Vector3.forward * .7f + Vector3.up * .65f);
                    }
                    yield return Until(() => gem.State == GemState.Available, "isolated dock gem available");
                    yield return Barrier("isolated-dock-gem");
                    if (Host) yield return Tap(Key.E);
                    yield return Until(() => Game.Phase == FoundationPhase.Return && Game.AcceptsGameplay,
                        "E pickup starts downstream fixture");
                    yield return Segment("isolated-river-return", riverReplay.ReplayCrossing(this, true));
                    yield return Segment("isolated-canyon-ascent", Canyon(true, river.Landing(false, slot).position));
                    break;
            }
        }

        IEnumerator ReplayIsolatedFinish(BoxCollider finish)
        {
            var bridge = CreateDriver<BridgeRelaySmoke>();
            yield return Segment("isolated-bridge-outbound", bridge.ReplayOutbound(this));
            stage = "isolated-gem-setup";
            var gem = GemOwnership.Current;
            if (Host)
            {
                Require(Game.AdvanceFoundation(FoundationPhase.SealPending), "isolated seal setup");
                gem.UnlockServer(Player.transform.position + Vector3.forward * .8f + Vector3.up * .65f);
                yield return new WaitForSeconds(.25f);
                yield return Tap(Key.E);
            }
            yield return Until(() => Game.Phase == FoundationPhase.Return && gem.State == GemState.Carried,
                "E took the fixture gem at Canyon");
            yield return Until(() => Game.AcceptsGameplay, "Return presentation releases play");
            yield return ReplayBridgeReturn(bridge, "isolated-bridge-return");
            yield return ReplayFinish(finish);
        }

        IEnumerator ReplayBridgeReturn(BridgeRelaySmoke driver, string label)
        {
            var gem = GemOwnership.Current;
            ulong carrierBeforeCrossing = gem.Owner;
            yield return Segment(label, driver.ReplayReturn(), 400);
            if (gem.CanAcquire && carrierBeforeCrossing == Player.OwnerClientId)
            {
                MarkStage("summit-gem-recovery");
                var bridge = BridgeGameplay.Current;
                var mountain = CooperativePole.Current.mountain;
                var summit = mountain.destination;
                var center = new Vector3(summit.position.x, summit.height, summit.position.y);
                Require(Vector3.Distance(center, gem.Position) < 60, "relocated gem is on the summit");
                var side = Vector3.right * (Host ? -bridge.GripHalfWidth : bridge.GripHalfWidth);
                yield return Walk(mountain.bridgeAnchor - bridge.Forward * 1.8f + side, .15f, false);
                yield return Walk(center + side, .35f, false);
                yield return Walk(gem.Position, .35f, false);
                yield return Tap(Key.E);
            }
            yield return Until(() => gem.State == GemState.Carried, "gem held or recovered at the summit");
        }

        IEnumerator Canyon(bool returning, Vector3 dock, bool sprint = true)
        {
            Vector3 lane = Vector3.right * (Host ? -1.2f : 1.2f);
            var start = valley.bridgeEnd + Vector3.forward * 3 + lane;
            var top = valley.UpperStairTread + lane;
            var bottom = valley.LowerStairLanding + lane;
            var joint = valley.LowerStairLanding + Vector3.forward * 2 + lane;
            var character = Player.GetComponent<GameplayCharacter>();
            int respawns = character.RespawnCount.Value;
            if (returning)
            {
                yield return Walk(dock, sprint: false);
                yield return Walk(joint, sprint: false);
                yield return Walk(bottom, sprint: false);
            }
            else
                yield return Walk(top, sprint: false);

            float peak = 0;
            float heightError = 0;
            bool capturedStairs = false;
            void Observe()
            {
                Vector3 feet = Player.transform.position;
                heightError = Mathf.Max(heightError, Mathf.Abs(feet.y - valley.CanyonStairProfile(feet.z).y));
                peak = Mathf.Max(peak, Vector3.ProjectOnPlane(Player.Velocity, Vector3.up).magnitude);
                Require(heightError < .7f && character.RespawnCount.Value == respawns, $"stair route at {feet:F2}");
                if (isolatedLink == "canyon" && GameplayEffects.Trace &&
                    feet.z > top.z + 2 && feet.z < bottom.z - 2 && character.LandingPoseForTest)
                    Require(false, $"no false landing animation while traversing supported treads at {feet:F2}");
                if (!capturedStairs && isolatedLink == "canyon" && screenshots &&
                    Mathf.Abs(feet.z - (top.z + bottom.z) * .5f) < 2)
                {
                    Capture(returning ? "stairs-up" : "stairs-down");
                    capturedStairs = true;
                }
            }
            Vector3 target = returning ? top : bottom;
            yield return Walk(target, .2f, sprint, () =>
            {
                Observe();
                return Vector3.ProjectOnPlane(target - Player.transform.position, Vector3.up).magnitude <= .2f;
            });
            if (isolatedLink == "canyon")
                Require(peak >= Player.GroundMoveSpeed(sprint) * .9f &&
                    peak <= Player.GroundMoveSpeed(sprint) * 1.15f, $"stair speed {peak:F2}");
            Debug.Log($"CANYON_STAIRS_PASS returning={returning} sprint={sprint} peak={peak:F2} maxHeightError={heightError:F3}");
            if (returning)
                yield return Walk(start, sprint: false);
            else
            {
                yield return Walk(joint, sprint: false);
                yield return Walk(dock, sprint: false);
                Require(Player.IsGrounded && Mathf.Abs(Player.transform.position.y - dock.y) < .4f, "stood on lower dock");
            }
            Require(character.RespawnCount.Value == respawns, "stair joints with no respawn");
        }

        IEnumerator CastleApproach(Vector3 dock, CastleGameplay castle, bool returning)
        {
            Vector3 gate = castle.World(Host ? -1 : 2, 0, -19);
            foreach (var point in CastleApproachPoints(dock, valley, gate, returning))
                yield return Walk(point);
        }

        internal static Vector3[] CastleApproachPoints(Vector3 dock, ValleyConfigV3 valley, Vector3 gate, bool returning)
        {
            Vector3 bank = new(dock.x + 9, dock.y, dock.z);
            Vector3 rim = new(dock.x + 9, dock.y, valley.river.Last().z + 6);
            Vector3 approach = new(valley.castleEntry.x, valley.castleEntry.y, 1980);
            return returning ? new[] { approach, rim, bank, dock } : new[] { bank, rim, approach, gate };
        }

        internal IEnumerator Walk(Vector3 target, float tolerance = .28f, bool sprint = true, Func<bool> arrived = null)
        {
            float deadline = Time.realtimeSinceStartup + 20 +
                Vector3.ProjectOnPlane(target - Player.transform.position, Vector3.up).magnitude / 2;
            do
            {
                var delta = Vector3.ProjectOnPlane(target - Player.transform.position, Vector3.up);
                if (arrived?.Invoke() ?? delta.magnitude <= tolerance) break;
                Require(Time.realtimeSinceStartup < deadline, $"walk to {target:F2}");
                SteerWorld(Vector3.ClampMagnitude(delta / .45f, 1));
                if (sprint && delta.sqrMagnitude > 4) Keys(Key.LeftShift);
                else Keys();
                yield return null;
            } while (true);
            SteerWorld(Vector3.zero);
            Keys();
            yield return new WaitForSeconds(.08f);
        }

        internal void SteerPole(Vector2 direction)
        {
            var pose = CooperativePole.Current.Snapshot;
            if (pose.Pivot == Player.OwnerClientId)
                direction = CameraRelativeStick(Player, new Vector3(direction.x, 0, direction.y));
            else
            {
                // Invert the live input mapping so camera-right can change during a planned arc.
                Player.GetMovementAxes(out _, out var right);
                var tangent = Quaternion.Euler(0, pose.yaw, 0) * Vector3.right;
                if (Vector3.Dot(right, tangent) < -.001f) direction.x = -direction.x;
            }
            SteerStick(gamepad, direction);
        }

        internal void SteerWorld(Vector3 direction) => SteerStick(gamepad, CameraRelativeStick(Player, direction));

        internal static Vector2 CameraRelativeStick(PlayerMovement player, Vector3 direction)
        {
            player.GetMovementAxes(out var forward, out var right);
            return new Vector2(Vector3.Dot(direction, right), Vector3.Dot(direction, forward));
        }

        internal static void SteerStick(Gamepad input, Vector2 direction)
        {
            // Invert the stick's Input System dead zone so small landing corrections remain expressible.
            var settings = InputSystem.settings;
            var stick = direction.normalized * Mathf.Lerp(settings.defaultDeadzoneMin, settings.defaultDeadzoneMax, direction.magnitude);
            InputSystem.QueueStateEvent(input, new GamepadState { leftStick = stick });
        }

        internal IEnumerator Tap(Key key)
        {
            Keys(key);
            yield return new WaitForSeconds(.12f);
            Keys();
            yield return new WaitForSeconds(.12f);
        }

        internal void Keys(params Key[] keys) => InputSystem.QueueStateEvent(Keyboard, new KeyboardState(keys));

        internal IEnumerator Barrier(string label, float timeout = 140)
        {
            File.WriteAllText(Evidence(label + "-ready.txt"), State());
            yield return Until(() => File.Exists(Path.Combine(Output, Partner + "-" + label + "-ready.txt")), label + " peer barrier", timeout);
        }

        IEnumerator Until(Func<bool> condition, string label, float timeout = 20)
        {
            float deadline = Time.realtimeSinceStartup + timeout;
            while (!condition())
            {
                Require(Time.realtimeSinceStartup < deadline, label);
                yield return null;
            }
        }

        void Update()
        {
            if (!started || failed) return;
            if (FullIntegration)
                Require(!Game.DeveloperEnabled && !Game.DeveloperCommandsUsed &&
                    !Game.DeveloperHoldAdmissions && Game.DeveloperDensityPercent == 100,
                    "full replay uses default production rules throughout");
            Require(Game.Phase == FoundationPhase.Finished || Manager.IsConnectedClient && Game.IsGameReady,
                "both participants remain connected");
            float seconds = Time.unscaledDeltaTime;
            frameLog?.WriteLine(FormattableString.Invariant($"{stage},{seconds * 1000:F3}"));
            frameSeconds += seconds;
            frames++;
            peakFrame = Mathf.Max(peakFrame, seconds);
            if (gcBytes.Valid)
            {
                totalGcBytes += gcBytes.LastValue;
                peakGcBytes = Math.Max(peakGcBytes, gcBytes.LastValue);
            }
            if (Time.realtimeSinceStartup < nextSample) return;
            nextSample = Time.realtimeSinceStartup + 5;
            Record("sample");
        }

        string State()
        {
            var peers = Manager != null && Manager.SpawnManager != null
                ? string.Join(" | ", Manager.SpawnManager.SpawnedObjectsList.Where(p => p.IsPlayerObject)
                    .OrderBy(p => p.OwnerClientId).Select(p => $"{p.OwnerClientId}={p.transform.position:F2}"))
                : "";
            var gem = GemOwnership.Current;
            return FormattableString.Invariant(
                $"{Time.realtimeSinceStartup:F2} {stage} phase={Game?.Phase} gameTime={Game?.ElapsedSeconds:F3} winner={Game?.WinnerClientId} gem={gem?.State}/{gem?.Owner} checkpoint={character?.CheckpointName.Value} respawns={character?.RespawnCount.Value} peers={peers}");
        }

        void Record(string moment, bool capture = false)
        {
            frameLog?.Flush();
            link.Poll(Manager, Time.realtimeSinceStartupAsDouble);
            bool timingAvailable = FrameTimingManager.GetLatestTimings(1, frameTiming) != 0;
            var corridor = V3GameplayBootstrap.Current.Corridor;
            string pacing = FormattableString.Invariant(
                $"frames={frames} meanFps={(frameSeconds > 0 ? frames / frameSeconds : 0):F1} minFps={(peakFrame > 0 ? 1 / peakFrame : 0):F1} cpuMs={(timingAvailable ? frameTiming[0].cpuFrameTime : -1):F2} gpuMs={(timingAvailable && frameTiming[0].gpuFrameTime > 0 ? frameTiming[0].gpuFrameTime : -1):F2} presentWaitMs={(timingAvailable ? frameTiming[0].cpuMainThreadPresentWaitTime : -1):F2}");
            string memory = $"allocatedBytes={Profiler.GetTotalAllocatedMemoryLong()} reservedBytes={Profiler.GetTotalReservedMemoryLong()} managedUsedBytes={Profiler.GetMonoUsedSizeLong()} gcBytes={(gcBytes.Valid ? totalGcBytes : -1)} gcCollections={GC.CollectionCount(0)} peakGcFrame={(gcBytes.Valid ? peakGcBytes : -1)}";
            string network = FormattableString.Invariant(
                $"networkObjects={Manager.SpawnManager.SpawnedObjectsList.Count} rttMs={link.Rtt} txBps={link.Tx:F1} rxBps={link.Rx:F1} reliableResent={(link.Connected ? (long)link.Peer.Reliable.PacketsResent : -1)}");
            string world = $"draws={(drawCalls.Valid ? drawCalls.LastValue : -1)} corridorRisk={(corridor != null ? corridor.DeveloperRisk(null) : -1)} corridorProjectiles={(corridor?.DeveloperArrows ?? -1)}";
            File.AppendAllText(Evidence("timeline.txt"), $"{moment} {State()} {pacing} {memory} {network} {world}\n");
            FrameTimingManager.CaptureFrameTimings();
            if (capture) Capture(stage);
        }

        IEnumerator CompleteIsolatedLink()
        {
            started = false;
            File.WriteAllText(Evidence("isolated-link-pass.txt"), State());
            yield return Barrier("isolated-pass");
            Application.Quit(0);
        }

        internal void Capture(string label)
        {
            if (!screenshots || Camera.main == null || SystemInfo.graphicsDeviceType == GraphicsDeviceType.Null) return;
            // Rendering the bound camera to a texture also works for an unfocused player on Windows.
            var target = RenderTexture.GetTemporary(1024, 720, 24, RenderTextureFormat.ARGB32);
            var previous = RenderTexture.active;
            var image = new Texture2D(target.width, target.height, TextureFormat.RGB24, false);
            try
            {
                RenderPipeline.SubmitRenderRequest(Camera.main, new UniversalRenderPipeline.SingleCameraRequest { destination = target });
                RenderTexture.active = target;
                image.ReadPixels(new Rect(0, 0, target.width, target.height), 0, 0, false);
                File.WriteAllBytes(Evidence(label + ".png"), image.EncodeToPNG());
            }
            finally
            {
                RenderTexture.active = previous;
                RenderTexture.ReleaseTemporary(target);
                Destroy(image);
            }
        }

        string Evidence(string name) => Path.Combine(Output, Role + "-" + name);

        void Require(bool condition, string label)
        {
            if (!condition) throw new InvalidOperationException($"FULL_MATCH {label} | {State()}");
        }

        void ObserveLog(string message, string stack, LogType type)
        {
            if (failed || type is not (LogType.Exception or LogType.Assert)) return;
            failed = true;
            if (Keyboard != null) Keys();
            File.WriteAllText(Evidence("full-match-failure.txt"), $"{State()}\n{message}\n{stack}");
            Capture("failure");
            StartCoroutine(QuitAfterCapture());
        }

        IEnumerator QuitAfterCapture()
        {
            yield return new WaitForSecondsRealtime(.5f);
            Application.Quit(2);
        }

        void OnDestroy()
        {
            Application.logMessageReceived -= ObserveLog;
            frameLog?.Dispose();
            gcBytes.Dispose();
            drawCalls.Dispose();
        }
    }
}
#endif
