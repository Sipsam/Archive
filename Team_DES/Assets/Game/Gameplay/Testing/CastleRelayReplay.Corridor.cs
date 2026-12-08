#if UNITY_EDITOR || DEVELOPMENT_BUILD
using System;
using System.Collections;
using System.Linq;
using TwinEdge.Levels;
using TwinEdge.Presentation;
using UnityEngine;
using UnityEngine.InputSystem;

namespace TwinEdge.Gameplay
{
    public sealed partial class CastleRelayReplay
    {
        IEnumerator ReplayFromReturnStations()
        {
            // Focused setup ends north of the actual basement threshold. Every
            // crossing, glyph press, damage outcome and retry after that uses play.
            var altar = UndergroundGameplay.Current.Altar;
            var gem = GemOwnership.Current;
            var south = Quaternion.LookRotation(Vector3.back);
            player.PlaceAtOwner(V3GameplayBootstrap.SafeGround(altar + Vector3.right * (host ? 1 : -2)), south);
            yield return Rendezvous("focused-altar");
            if (host)
            {
                castle.PrepareSewerRecordsForTest();
                Require(game.AdvanceFoundation(FoundationPhase.SealPending), "staged completed Outbound for focused Return");
                gem.UnlockServer(V3GameplayBootstrap.SafeGround(altar) + Vector3.up);
            }
            yield return Wait(() => gem.State == GemState.Available, "focused altar pickup available");
            yield return Rendezvous("focused-altar-available");
            if (host) gem.RequestAcquire();
            yield return Wait(() => (!host || game.FirstGemPickupApproved) && game.AcceptsGameplay && castle.Returning,
                "actual first pickup approves Return");
            for (int i = 0; i < sewerAnswer.Length; i++) sewerAnswer[i] = castle.SewerGlyphForTest(i);
            player.PlaceAtOwner(V3GameplayBootstrap.SafeGround(castle.World(host ? 2.3f : -2.3f, 0, 247.5f)), south);
            yield return Rendezvous("focused-door-approach");
            yield return new WaitForSeconds(.4f);
            Require(V3GameplayBootstrap.Current.ActiveSewer, "focused replay has production bindings");
            Debug.Log("TRAP07 FIXTURE placement finished before the physical basement crossing");
            yield return Walk(host ? 2.3f : -2.3f, 241.5f);
            yield return CheckReturnBoundary(V3GameplayBootstrap.Current.Corridor.Layout);
            yield return TraverseCommissionedReturn(focusedReturn: true);
            yield return TraverseGate(true);
            Capture("gate-exit");
            yield return TraverseProductionDockLink();
            yield return ApproveProductionBridgeCheckpoints();
        }

        IEnumerator CheckReturnBoundary(TrapCorridorLayoutV3 layout)
        {
            var entry = layout.returnInterface.position;
            float side = host ? -1 : 1;
            Vector3 across = Vector3.forward * side;
            var center = new Vector3(host ? 110 : 122, entry.y, entry.z);

            yield return WalkCorridorPoint(new Vector3(player.transform.position.x, entry.y, entry.z));
            var barrierApproach = new Vector3(host ? 11f : 91.8f, entry.y, entry.z);
            yield return WalkCorridorPoint(barrierApproach);
            yield return Push(Vector3.back, true, false, 1.6f);
            Require(player.transform.position.z - entry.z is < -5f and > -6.5f && player.IsGrounded,
                "former Return barrier stops an owner capsule at the keep wall");
            yield return WalkCorridorPoint(barrierApproach);
            foreach (var (sprint, jump) in new[] { (false, false), (true, false), (false, true), (true, true) })
            {
                yield return WalkCorridorPoint(center);
                yield return Wait(() => character.StaminaFraction >= .95f && player.IsGrounded,
                    "owner ready for east yard boundary input", 14);
                yield return Push(across, sprint, jump, 1.2f);
                Require(player.IsGrounded && Mathf.Abs(player.transform.position.z - entry.z) is > 1.5f and < 2.8f,
                    $"east yard wall stops owner input sprint={sprint} jump={jump}");
            }

            if (Camera.main && Camera.main.TryGetComponent(out ThirdPersonCamera orbit))
            {
                orbit.FaceSpawn(Quaternion.LookRotation(LocalPresentationSettings.PrefersFirstPerson ? across : -across));
                yield return new WaitForSeconds(.35f);
                var lens = Camera.main.transform.position;
                Require(orbit.ShowsFirstPerson == LocalPresentationSettings.PrefersFirstPerson &&
                    (lens.z - entry.z) * side < 2.75f &&
                    (orbit.ShowsFirstPerson || Vector3.Distance(lens, player.transform.position + Vector3.up * 1.55f) < 1.6f),
                    $"owner camera stays on the passage side of the wall, first person={orbit.ShowsFirstPerson}");
                Capture("east-yard-wall");
            }

            // The Client is the carrier because the Host has the first gem.
            // Placement isolates the throw from approach movement and keeps both players in the passage.
            var throwStart = new Vector3(116, entry.y, entry.z + 1.85f);
            var facing = Quaternion.LookRotation(Vector3.back);
            player.PlaceAtOwner(V3GameplayBootstrap.SafeGround(throwStart + Vector3.back * (host ? 1.55f : 0)), facing);
            yield return Rendezvous("east-yard-throw-setup");
            var peer = PlayerForSlot(host ? 1 : 0);
            var carrier = host ? peer : character;
            var victim = host ? character : peer;
            if (!host) yield return Press(Key.F);
            yield return Wait(() => carrier.HeldForTest == victim.OwnerClientId && carrier.ChargeForTest >= .98f,
                "Client reaches full throw charge inside the passage", 8);
            if (!host) yield return Press(Key.F);
            yield return Wait(() => carrier.HeldForTest == ulong.MaxValue, "Client releases the charged throw");
            if (host)
                yield return Wait(() => player.transform.position.z < entry.z - 1.6f && player.IsGrounded,
                    "thrown owner contacted the masonry and landed");
            Require(Mathf.Abs(victim.transform.position.z - entry.z) < 2.8f, "charged throw stays inside the passage");
            yield return Rendezvous("east-yard-throw-complete");
            yield return WalkCorridorPoint(new Vector3(host ? 113 : 119, entry.y, entry.z));

            if (host)
            {
                // Feed an approved shock to the real owner motion path at the connector.
                // There is no trap in this fixture location.
                var cc = player.GetComponent<CharacterController>();
                var target = new CorridorTrapTarget(slot, character.RespawnCount.Value, cc, player.transform.position);
                uint seed = 0;
                CorridorTrapActivation activation;
                do
                {
                    activation = new CorridorTrapActivation(CorridorTrapKind.Shock, layout.tiles[0], 0, 1, 1,
                        manager.ServerTime.Time, seed++);
                } while (activation.ShockDirection != Vector3.back);
                Require(character.TryApplyCorridorShockServer(new CorridorTrapEvent(CorridorTrapEventKind.Shock,
                    activation, target, manager.ServerTime.Time, player.transform.position)), "boundary fixture shock approved");
                yield return new WaitForSeconds(.7f);
                Require(player.IsGrounded && player.transform.position.z - entry.z is < -1.5f and > -2.8f,
                    "owner shock hits the wall and stays inside the passage");
            }
            yield return Rendezvous("east-yard-boundary-complete");

            GameplayCharacter PlayerForSlot(int lobbySlot) => manager.SpawnManager.SpawnedObjectsList
                .Where(item => item.IsPlayerObject).Select(item => item.GetComponent<GameplayCharacter>())
                .Single(item => item && item.LobbySlot == lobbySlot);

            IEnumerator Press(Key key)
            {
                SetKeys(key);
                yield return new WaitForSeconds(.08f);
                SetKeys();
            }

            IEnumerator Push(Vector3 direction, bool sprint, bool jump, float seconds)
            {
                float feet = player.transform.position.y;
                float peak = feet;
                SteerWorld(direction);
                if (jump) SetKeys(sprint ? new[] { Key.Space, Key.LeftShift } : new[] { Key.Space });
                else SetKeys(sprint ? new[] { Key.LeftShift } : Array.Empty<Key>());
                float until = Time.realtimeSinceStartup + seconds;
                do
                {
                    yield return null;
                    peak = Mathf.Max(peak, player.transform.position.y);
                } while (Time.realtimeSinceStartup < until);
                SetKeys();
                SteerWorld(Vector3.zero);
                if (jump) Require(peak - feet > 1, $"east yard boundary jump took off, apex={peak - feet:F2}m");
            }
        }

        IEnumerator TraverseCommissionedReturn(bool focusedReturn = false)
        {
            var bootstrap = V3GameplayBootstrap.Current;
            var corridor = bootstrap.Corridor;
            var layout = corridor.Layout;
            var sewer = bootstrap.ActiveSewer;
            var fork = layout.fork.position;
            var merge = layout.merge.position;
            var turn = layout.courtyardInterface.position;
            bool full = fullMatch?.FullIntegration == true;
            bool trailerSewer = fullMatch?.RequestsTrailerCut("trailer-sewer-final-glyph") == true && !focusedReturn;
            bool hall = trailerSewer || focusedReturn && fullMatch != null ? host : full ? fullMatch.TakesHall :
                fullMatch == null && (host || Environment.GetCommandLineArgs().Contains("-castleBothHall"));
            fullMatch?.MarkStage(hall ? "castle-return-hall-approach" : "castle-return-sewer-approach");
            float lane = host ? -1.1f : 1.1f;
            float worldX = player.transform.position.x;
            yield return WalkCorridorPoint(new Vector3(worldX, fork.y, fork.z + lane));
            yield return WalkCorridorPoint(fork + new Vector3(lane, 0, lane), sprint: true);
            yield return Wait(() => character.CheckpointName.Value.ToString() == CorridorTrapController.EntranceCheckpoint,
                "saved Return corridor checkpoint approved");
            Capture("production-entrance-checkpoint");
            yield return Rendezvous("production-fork");
            Capture("production-fork");
            SetCorridorProbeSegment("production-fork");
            yield return PresentationMetrics.Sample(output, role, "return-fork");
            float started = Time.realtimeSinceStartup;
            float glyphSeconds = 0;
            int deaths = character.RespawnCount.Value;
            var route = new CorridorRouteMeasurement(player.transform.position);
            if (focusedReturn && fullMatch != null) yield return fullMatch.WaitForTrailerRecorder("trailer-corridor");
            StartCoroutine(MeasureCorridorRoute(route));
            if (hall)
            {
                fullMatch?.MarkStage("castle-return-active-hall");
                SetCorridorProbeSegment("production-hall");
                yield return TraverseActiveHall(corridor, lane);
            }
            else
            {
                float sewerX = sewer.channel.center.x + (host ? -2.35f : 2.35f);
                bool solves = full || (fullMatch != null && !focusedReturn && !trailerSewer ? host : !host);
                if (solves)
                {
                    if (fullMatch == null && Environment.GetCommandLineArgs().Contains("-castleReturnStations"))
                    {
                        yield return WalkCorridorPoint(new Vector3(sewerX, fork.y, fork.z - 1));
                        yield return WalkCorridorPoint(new Vector3(sewerX, fork.y, sewer.interior.max.z + 1.5f));
                        SteerWorld(Vector3.back);
                        yield return new WaitForSeconds(1.4f);
                        SteerWorld(Vector3.zero);
                        Require(!castle.SewerOpen && player.IsGrounded &&
                            player.transform.position.z > sewer.interior.max.z,
                            "locked production portcullis stops owner input");
                        yield return WalkCorridorPoint(new Vector3(sewerX, fork.y, fork.z - 1));
                    }
                    float glyphStart = Time.realtimeSinceStartup;
                    var first = Station(CastleGameplay.Action.SewerPad, -1, 4, sewerAnswer[0]);
                    yield return UseAndConfirm(first, () => castle.Progress(slot).SewerLength == 1, "first production glyph");
                    yield return UseAndConfirm(Station(CastleGameplay.Action.ClearSewer, -1, 4),
                        () => castle.Progress(slot).SewerLength == 0, "production glyph Clear");
                    var wrong = Station(CastleGameplay.Action.SewerPad, -1, 4, (sewerAnswer[0] + 1) % 3);
                    yield return Use(wrong);
                    Require(castle.Progress(slot).SewerLength == 0 && !castle.SewerOpen, "wrong glyph leaves both gates locked");
                    yield return EnterSewer(sewerAnswer);
                    glyphSeconds = Time.realtimeSinceStartup - glyphStart;
                }
                yield return Wait(() => castle.SewerOpen && sewer.gates.All(gate => !gate.gameObject.activeInHierarchy),
                    "shared glyph solution opens both production gates", 190);
                if (fullMatch?.RequestsTrailerCut("trailer-sewer-movement") == true)
                    yield return fullMatch.WaitForTrailerRecorder("trailer-sewer-movement", bothPeers: false);
                Capture("production-sewer-unlocked");
                fullMatch?.MarkStage("castle-return-wet-sewer");
                SetCorridorProbeSegment("production-sewer");
                yield return WalkCorridorPoint(new Vector3(sewerX, fork.y, fork.z - 1));
                float wetX = sewer.channel.center.x + lane * .65f;
                float wetStart = sewer.interior.max.z - 20;
                float wetEnd = sewer.interior.max.z - 38;
                yield return WalkCorridorPoint(new Vector3(sewerX, fork.y, wetStart), sprint: true);
                Require(character.SewerSpeedScale == 1, "dry sewer approach has ordinary speed");
                Capture("production-sewer-dry");
                yield return WalkCorridorPoint(new Vector3(wetX, fork.y, wetStart));
                yield return Wait(() => character.SewerSpeedScale == SewerLayoutV3.WetSpeedScale,
                    "production sewer owner receives wet speed after entering water");
                Capture("production-sewer-water");
                float wetStarted = Time.realtimeSinceStartup;
                yield return WalkCorridorPoint(new Vector3(wetX, fork.y, wetEnd), sprint: true);
                Debug.Log($"TRAP07 SEWER slot={slot} wetCentreLineMetres={wetStart - wetEnd:F2} wetSeconds={Time.realtimeSinceStartup - wetStarted:F3}");
                yield return WalkCorridorPoint(new Vector3(sewerX, fork.y, wetEnd));
                yield return Wait(() => character.SewerSpeedScale == 1, "production sewer owner recovers dry speed");
                yield return WalkCorridorPoint(new Vector3(sewerX, merge.y, merge.z + lane), sprint: true);
                yield return WalkCorridorPoint(merge + new Vector3(-2, 0, lane), sprint: true);
            }
            yield return Wait(() => (corridor.Completed & (1 << slot)) != 0, "physical route and common merge approved");
            route.Done = true;
            SetCorridorProbeSegment("production-exit");
            Debug.Log($"TRAP07 ROUTE slot={slot} hall={hall} seed={(host ? corridor.MatchSeed : 0)} " +
                $"deaths={character.RespawnCount.Value - deaths} metres={route.Metres:F3} " +
                $"seconds={Time.realtimeSinceStartup - started:F3} glyphSeconds={glyphSeconds:F3}");
            yield return Rendezvous("production-merged", full ? 330 : 100);
            fullMatch?.MarkStage("castle-return-common-merge");
            Capture("production-common-merge");
            yield return Wait(() => corridor.Completed == 3 && corridor.State == CorridorLifecycle.Paused,
                "both approved trips pause the scheduler");
            yield return WalkCorridorPoint(new Vector3(156 + lane, merge.y, merge.z + lane));
            yield return WalkCorridorPoint(new Vector3(156 + lane, turn.y, turn.z + lane), sprint: true);
            // The keep porch piers reach farther south than the north exit lane.
            // Turn in the open courtyard before crossing their X footprint.
            yield return WalkCorridorPoint(new Vector3(64 + lane, turn.y, turn.z + lane), sprint: true);
            yield return WalkCorridorPoint(new Vector3(64 + lane, turn.y, turn.z - 4 + lane));
            yield return WalkCorridorPoint(new Vector3(50 + lane, turn.y, turn.z - 4 + lane));
        }

        static void SetCorridorProbeSegment(string segment)
        {
#if DEVELOPMENT_BUILD
            if (RelayNetworkProbe.Current is { } probe) probe.Segment = segment;
#endif
        }

        IEnumerator TraverseProductionDockLink()
        {
            var valley = FindObjectsByType<ValleySectionV3>(FindObjectsSortMode.None)
                .First(section => section.part == ValleyPartV3.CastleApproach).config;
            var dock = RiverGameplay.Current.Landing(true, slot).position;
            foreach (var point in FullMatchRelayReplay.CastleApproachPoints(dock, valley, player.transform.position, true))
                yield return WalkCorridorPoint(point, sprint: true);
            Require(player.IsGrounded && Vector3.Distance(player.transform.position, dock) < 1.5f,
                "production Return reaches upstream dock through the saved approach");
            Capture("production-upstream-dock");
        }

        IEnumerator ApproveProductionBridgeCheckpoints()
        {
            var corridor = V3GameplayBootstrap.Current.Corridor;
            var bridge = BridgeGameplay.Current;
            yield return Rendezvous("production-upstream");
            if (host) V3GameplaySmoke.SetResultFixture(bridge, "deliveries", bridge.TotalDeliveries);
            yield return Wait(() => bridge.ReturnActive, "separate bridge fixture has completed outbound delivery");
            var bridgeSide = Vector3.Cross(Vector3.up, bridge.Forward) * (host ? -1.3f : 1.3f);
            var approach = bridge.EndPoint + bridge.Forward * 7.8f + bridgeSide;
            player.PlaceAtOwner(V3GameplayBootstrap.SafeGround(approach), Quaternion.LookRotation(-bridge.Forward));
            yield return Rendezvous("focused-bridge-approach");
            yield return new WaitForSeconds(.4f);
            if (host) yield return WalkCorridorPoint(bridge.EndPoint + bridge.Forward * 4f + bridgeSide);
            yield return Wait(() => corridor.Bridge == 1 && corridor.State != CorridorLifecycle.Stopped,
                "one physical bridge approval leaves this epoch eligible for reentry");
            yield return Rendezvous("focused-first-bridge");
            if (!host) yield return WalkCorridorPoint(bridge.EndPoint + bridge.Forward * 4f + bridgeSide);
            yield return Wait(() => corridor.Bridge == 3 && corridor.State == CorridorLifecycle.Stopped,
                "two physical bridge approvals permanently stop the current match epoch");
        }

        sealed class CorridorRouteMeasurement
        {
            internal Vector3 Previous;
            internal float Metres;
            internal bool Done;

            internal CorridorRouteMeasurement(Vector3 start) => Previous = start;
        }

        IEnumerator MeasureCorridorRoute(CorridorRouteMeasurement route)
        {
            while (!route.Done)
            {
                var current = player.transform.position;
                var distance = Vector3.ProjectOnPlane(current - route.Previous, Vector3.up).magnitude;
                if (distance < 3f) route.Metres += distance;
                route.Previous = current;
                yield return null;
            }
        }

        IEnumerator WalkCorridorPoint(Vector3 point, bool sprint = false)
        {
            var local = point - castle.World(0, 0, 0);
            yield return Walk(local.x, local.z, sprint);
        }

        IEnumerator TraverseActiveHall(CorridorTrapController corridor, float lane)
        {
            var layout = corridor.Layout;
            var entry = layout.entryBoundary.position;
            var exit = layout.exitBoundary.position;
            int centerColumn = lane < 0 ? 4 : 5;
            yield return WalkCorridorPoint(entry + new Vector3(lane, 0, 1));
            float deadline = Time.realtimeSinceStartup + (fullMatch?.FullIntegration == true ? 300 : 180);
            int life = character.RespawnCount.Value;
            int target = centerColumn;
            int hallView = 0;
            var queue = new int[layout.tiles.Length];
            var first = new int[layout.tiles.Length];
            var neighbors = new int[4];
            var gem = GemOwnership.Current;
            bool trailerShock = fullMatch?.RequestsTrailerCut("trailer-corridor-shock") == true;
            bool recoverGem = (fullMatch?.FullIntegration == true || trailerShock) && gem.Owner == player.OwnerClientId;
            int priorShockApprovals = corridor.ShockApprovals;
            CorridorTrapActivation shock = default;
            CorridorTrapActivation approvedShock = default;
            void ObserveTrailerShock(CorridorTrapEvent contact)
            {
                if (contact.Slot == slot && contact.EventKind == CorridorTrapEventKind.Shock &&
                    corridor.ShockApprovals > priorShockApprovals && approvedShock.Revision == 0)
                    approvedShock = contact.Activation;
            }
            if (trailerShock) corridor.Detected += ObserveTrailerShock;
            while (player.transform.position.z > exit.z + 1.25f || recoverGem && gem.CanAcquire)
            {
                Require(Time.realtimeSinceStartup < deadline, $"active hall timed out at {player.transform.position:F2}", log: false);
                Vector3 feet = player.transform.position;
                if (screenshots && hallView < 3 && feet.z < entry.z - (hallView + 1) * 24)
                {
                    var lens = Camera.main;
                    CaptureView($"production-active-hall-{++hallView}", lens.transform.position,
                        lens.transform.position + Vector3.back);
                }
                if (character.RespawnCount.Value != life)
                {
                    life = character.RespawnCount.Value;
                    target = centerColumn;
                    Debug.Log($"TRAP07 HALL retry slot={slot} life={life} checkpoint={character.CheckpointName.Value}");
                }
                bool retrieving = recoverGem && gem.CanAcquire;
                var gemPosition = gem.Position;
                if (trailerShock && approvedShock.Revision != 0)
                {
                    trailerShock = false;
                    SteerWorld(Vector3.zero);
                    SetKeys();
                    Debug.Log($"TRAILER CORRIDOR SHOCK tile={approvedShock.TileId} epoch={approvedShock.Epoch} revision={approvedShock.Revision}");
                    fullMatch.MarkStage("trailer-corridor-shock-approved");
                    yield return new WaitForSeconds(.38f);
                    continue;
                }
                if (retrieving && Vector3.Distance(gemPosition, feet) < 1.5f)
                {
                    SteerWorld(Vector3.zero);
                    SetKeys(Key.E);
                    yield return new WaitForSeconds(.15f);
                    SetKeys();
                    yield return null;
                    continue;
                }
                int goal = retrieving ? HallTile(layout, gemPosition) : layout.tiles.Length - TrapCorridorLayoutV3.Columns + centerColumn;
                int current = HallTile(layout, feet);
                if (retrieving || (layout.tiles[target].worldCenter - feet).sqrMagnitude < .36f ||
                    corridor.ObservedTileDanger(target))
                    target = NextHallTile(corridor, current, goal, queue, first, neighbors);
                bool leaveHall = !retrieving && feet.z <= exit.z + 6.1f && Mathf.Abs(feet.x - exit.x) < 2.85f;
                var destination = leaveHall ? exit + new Vector3(lane, 0, -2) :
                    retrieving && current == goal ? gemPosition : layout.tiles[target].worldCenter;
                if (trailerShock && !retrieving && TryTrailerShockDestination(corridor, feet, ref shock, out var shockPoint))
                    destination = shockPoint;
                Vector3 direction = destination - feet;
                direction.y = 0;
                SteerWorld(Vector3.ClampMagnitude(direction / .55f, 1));
                SetKeys(direction.magnitude > 1.1f ? new[] { Key.LeftShift } : Array.Empty<Key>());
                yield return null;
            }
            corridor.Detected -= ObserveTrailerShock;
            SteerWorld(Vector3.zero);
            SetKeys();
            yield return WalkCorridorPoint(exit + new Vector3(lane, 0, -2));
            yield return WalkCorridorPoint(layout.merge.position + new Vector3(.35f, 0, lane));
            yield return WalkCorridorPoint(layout.merge.position + new Vector3(-2, 0, lane));
        }

        bool TryTrailerShockDestination(CorridorTrapController corridor, Vector3 feet,
            ref CorridorTrapActivation selected, out Vector3 destination)
        {
            var tiles = corridor.Layout.tiles;
            double now = game.MatchServerTime;
            if (selected.Revision != 0 && selected.ActiveEnd > now &&
                corridor.DeveloperActivation(selected.TileId - 1).Revision == selected.Revision)
            {
                destination = tiles[selected.TileId - 1].worldCenter;
                return true;
            }
            selected = default;
            destination = default;
            float nearest = 8f;
            for (int index = 0; index < tiles.Length; index++)
            {
                var tile = tiles[index];
                var activation = corridor.DeveloperActivation(index);
                if (activation.Kind != CorridorTrapKind.Shock || activation.Revision == 0 || tile.obstacle ||
                    !tile.floorSupport.enabled || activation.ActiveStart - now > 1.55 || activation.ActiveEnd - now < .32)
                    continue;
                float distance = Vector3.Distance(feet, tile.worldCenter);
                if (distance >= nearest || activation.ActiveEnd - now < distance / 7f + .12) continue;
                nearest = distance;
                destination = tile.worldCenter;
                selected = activation;
            }
            return selected.Revision != 0;
        }

        static int HallTile(TrapCorridorLayoutV3 layout, Vector3 point)
        {
            int row = Mathf.Clamp(Mathf.FloorToInt((layout.entryBoundary.position.z - 3 - point.z) / 5), 0, TrapCorridorLayoutV3.Rows - 1);
            int column = Mathf.Clamp(Mathf.FloorToInt((point.x - layout.interior.min.x) / 5), 0, TrapCorridorLayoutV3.Columns - 1);
            return row * TrapCorridorLayoutV3.Columns + column;
        }

        static int NextHallTile(CorridorTrapController corridor, int current, int goal,
            int[] queue, int[] first, int[] neighbors)
        {
            const int columns = TrapCorridorLayoutV3.Columns;
            Array.Fill(first, -1);
            first[current] = current;
            queue[0] = current;
            int count = 1, best = current;
            for (int head = 0; head < count; head++)
            {
                int tile = queue[head];
                if (tile == goal) return first[tile];
                if (Mathf.Abs(tile / columns - goal / columns) < Mathf.Abs(best / columns - goal / columns) ||
                    tile / columns == best / columns && Mathf.Abs(tile % columns - goal % columns) < Mathf.Abs(best % columns - goal % columns))
                    best = tile;
                neighbors[0] = tile + columns;
                neighbors[1] = tile % columns > 0 ? tile - 1 : -1;
                neighbors[2] = tile % columns < columns - 1 ? tile + 1 : -1;
                neighbors[3] = tile - columns;
                foreach (int next in neighbors)
                {
                    if ((uint)next >= queue.Length || first[next] != -1 || corridor.ObservedTileDanger(next)) continue;
                    first[next] = tile == current ? next : first[tile];
                    queue[count++] = next;
                }
            }
            return first[best];
        }
    }
}
#endif
