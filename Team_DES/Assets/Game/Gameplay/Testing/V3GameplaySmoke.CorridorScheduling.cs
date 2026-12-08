#if UNITY_EDITOR || DEVELOPMENT_BUILD
using System;
using System.Collections;
using System.IO;
using System.Linq;
using TwinEdge.Gameplay;
using UnityEngine;
using UnityEngine.InputSystem;

public sealed partial class V3GameplaySmoke
{
    IEnumerator RunCorridorScheduling(GameStateManager game, GameplayCharacter remote)
    {
        yield return Until(() => Bootstrap.Corridor is { Ready: true }, "TRAP04 initial corridor snapshot");
        var controller = Bootstrap.Corridor;
#if DEVELOPMENT_BUILD
        if (RelayNetworkProbe.Current != null) RelayNetworkProbe.Current.Segment = "corridor";
#endif
        var castle = CastleGameplay.Current;
        var camera = Camera.main.GetComponent<ThirdPersonCamera>();
        Check(controller.State == CorridorLifecycle.Inactive && controller.Announced == 0 &&
              controller.Layout.commissioningSeals.All(seal => seal.enabled), "TRAP04 Outbound remains sealed and inactive");

        var gem = GemOwnership.Current;
        Vector3 station = MarkerPoint("Mountain.V3.ReturnFinish") + Vector3.forward * 10;
        ContestPlace(station + Vector3.back * (host ? 1.1f : 5), Quaternion.identity);
        yield return ControlBarrier("schedule-gem-station");
        if (host)
        {
            castle.PrepareCavernProbe();
            Check(game.AdvanceFoundation(FoundationPhase.SealPending), "TRAP04 fixture prepared the seal");
            gem.UnlockServer(V3GameplayBootstrap.SafeGround(station) + Vector3.up);
        }
        yield return Until(() => gem.State == GemState.Available, "TRAP04 seeded altar available");
        yield return ControlBarrier("schedule-gem-available");
        if (host) gem.RequestAcquire();
        yield return Until(() => game.Phase == FoundationPhase.Return && !game.TransitionBlocksInput && castle.Returning,
            "TRAP04 approved first pickup and actual Return");
        Check(controller.State == CorridorLifecycle.Inactive, "TRAP04 Return by itself is inactive");

        if (host)
        {
            Vector3 threshold = castle.CorridorDoorStation;
            ContestPlace(threshold + Vector3.forward * 1.8f, Quaternion.LookRotation(Vector3.back));
            camera.FaceInitialSpawn(Quaternion.LookRotation(Vector3.back));
            yield return Until(() => player.IsGrounded, "TRAP04 fixture grounded on upper side of actual Castle door");
            yield return new WaitForSeconds(.4f);
            Check(controller.State == CorridorLifecycle.Inactive, "TRAP04 spawn at door is not a crossing");
            SetControlKeys(Key.W);
            yield return Until(() => controller.State == CorridorLifecycle.Running, "TRAP04 live door input activates scheduler", 12);
            SetControlKeys();
            ContestPlace(station + Vector3.back * 5, Quaternion.identity);
        }
        yield return Until(() => controller.State == CorridorLifecycle.Running && controller.Epoch == 1 && controller.Announced >= 40,
            "TRAP04 empty hall schedules on both peers");
        yield return ControlBarrier("schedule-empty");

        int slot = host ? 0 : 1;
        Vector3 feet = controller.Layout.respawnSlots[slot].position + Vector3.up * .08f;
        Teleport(feet);
        camera.FaceInitialSpawn(Quaternion.LookRotation(Vector3.back));
        yield return Until(() => player.IsGrounded && camera.ShowsFirstPerson != host, "TRAP04 mixed cameras on saved hall");
        SetControlKeys(Key.W);
        yield return Until(() => player.transform.position.z < feet.z - 3.6f, "TRAP04 both owners walk independently", 8);
        SetControlKeys();
        yield return new WaitForSeconds(5);
        if (CorridorPictures)
            PoleRuntimeCapture.SaveOwnerView(ControlPath("scheduled-hall", host, "png"));
        Check(controller.Launches > 0 && controller.Ends > 0 && controller.Removals > 0 && controller.Restorations > 0,
            "TRAP04 server-approved projectile and support edges");
        if (host) Check(controller.SafetySamples > 0, "TRAP04 safety sampled actual capsules");
        if (!host)
        {
            var own = player.GetComponent<GameplayCharacter>();
            yield return Until(() => !own.BlocksContestImpulse, "TRAP04 client can receive owner shock");
            CorridorTrapActivation shock = default;
            yield return Until(() => controller.TryUpcomingShockForTest(out shock), "TRAP04 selected a real scheduled shock", 30);
            var shockFeet = controller.Layout.tiles[shock.TileId - 1].worldCenter + Vector3.up * .08f;
            Teleport(shockFeet);
            yield return Until(() => own.BlocksContestImpulse, "TRAP04 server shock moved the remote owner", 6);
            yield return Until(() => !own.BlocksContestImpulse, "TRAP04 owner shock motion completed", 5);
            Check(Vector3.Distance(shockFeet, player.transform.position) > .3f, "TRAP04 remote owner displacement observed");
        }
        yield return ControlBarrier("schedule-shock", 45);
        if (host) Check(controller.ShockApprovals > 0, "TRAP04 server approved owner shock");
        Teleport(controller.Layout.respawnSlots[slot].position + Vector3.up * .08f);
        yield return ControlBarrier("schedule-live");

        // Exercise the future server API with an isolated route, with the original seals closed.
        if (host)
        {
            var own = player.GetComponent<GameplayCharacter>();
            CompleteSewer(controller, own);
        }
        yield return Until(() => controller.Completed == 1 && controller.State == CorridorLifecycle.Running,
            "TRAP04 one isolated route completion leaves running");
        yield return ControlBarrier("schedule-one-route");
        if (host) CompleteSewer(controller, remote);
        yield return Until(() => controller.State == CorridorLifecycle.Paused, "TRAP04 two isolated route completions pause");
        yield return ControlBarrier("schedule-paused");
        if (host)
        {
            var gate = controller.Layout.entryBoundary;
            Teleport(gate.position - gate.forward * 1.5f + Vector3.up * .08f);
            camera.FaceInitialSpawn(Quaternion.LookRotation(gate.forward));
            yield return Until(() => player.IsGrounded, "TRAP04 grounded outside hall entrance");
            yield return new WaitForSeconds(.35f);
            SetControlKeys(Key.W);
            yield return Until(() => controller.Epoch == 2, "TRAP04 physical hall reentry gives a new epoch", 10);
            SetControlKeys();
        }
        yield return Until(() => controller.Epoch == 2 && controller.State == CorridorLifecycle.Running,
            "TRAP04 both peers observe resumed epoch");

        yield return new WaitForSeconds(3);
        yield return ControlBarrier("schedule-rejoin-start");
        int priorAdmissions = controller.Announced;
        ulong oldMatch = game.MatchIdentity;
        if (!host)
        {
            manager.Shutdown();
            yield return Until(() => !manager.IsListening && !sessions.HasSession, "TRAP04 Client left", 40);
        }
        else yield return Until(() => !game.IsGameReady, "TRAP04 Host observed disconnect", 40);
        yield return ControlBarrier("schedule-rejoin-disconnected", 65);
        if (!host)
        {
            yield return Until(() => Bootstrap.Corridor == null, "TRAP04 old replica destroyed");
            var join = sessions.JoinRoomAsync(File.ReadAllText(Path.Combine(evidence, "join-code.txt")));
            yield return Until(() => join.IsCompleted && sessions.HasSession, "TRAP04 client manually rejoined", 80);
            player = manager.LocalClient.PlayerObject.GetComponent<PlayerMovement>();
            Cursor.lockState = CursorLockMode.Locked;
            player.GetComponent<GameplayInput>().SimulateCapturedCursor = true;
            yield return Until(() => Bootstrap.Corridor is { Ready: true, Epoch: 2 }, "TRAP04 live epoch snapshot");
            controller = Bootstrap.Corridor;
            Check(controller.SnapshotBytes > 37, "TRAP04 active snapshot carried live payload");
        }
        yield return Until(() => game.IsGameReady && game.MatchIdentity == oldMatch, "TRAP04 same approved match restored", 40);
        if (host) Check(controller.Announced > priorAdmissions && controller.Completed == 2,
            "TRAP04 scheduler continued and disconnect did not count as completion");
        yield return ControlBarrier("schedule-rejoin-done");

        var bridge = BridgeGameplay.Current;
        if (host)
        {
            controller.ReportEpoch();
            SetResultFixture(bridge, "deliveries", bridge.TotalDeliveries);
        }
        yield return Until(() => bridge.ReturnActive, "TRAP04 fixture installed the existing bridge");
        var approach = bridge.EndPoint + bridge.Forward * 4;
        yield return Until(() => Bootstrap.standbyCamera.isActiveAndEnabled && !Bootstrap.Presentation.IsTransitioning,
            "TRAP04 owner view restored after rejoin");
        camera = Bootstrap.standbyCamera.GetComponent<ThirdPersonCamera>();
        ContestPlace(approach + bridge.Forward * 3.8f + Vector3.Cross(Vector3.up, bridge.Forward) * (host ? -1.3f : 1.3f),
            Quaternion.LookRotation(-bridge.Forward));
        camera.FaceInitialSpawn(Quaternion.LookRotation(-bridge.Forward));
        yield return Until(() => player.IsGrounded, "TRAP04 grounded outside bridge checkpoint");
        yield return ControlBarrier("schedule-bridge-approach");
        if (host) SetControlKeys(Key.W);
        yield return Until(() => controller.Bridge == 1 && controller.State == CorridorLifecycle.Running,
            "TRAP04 one real bridge checkpoint approval leaves running");
        SetControlKeys();
        if (!host) SetControlKeys(Key.W);
        yield return Until(() => controller.State == CorridorLifecycle.Stopped && controller.Bridge == 3,
            "TRAP04 both real bridge checkpoint approvals permanently stop");
        SetControlKeys();
        yield return Until(() => controller.Layout.tiles.All(tile => tile.floorSupport.enabled && tile.floorRenderer.enabled),
            "TRAP04 stopped corridor restores supports after occupants clear");
        int stopped = controller.Announced;
        if (host)
        {
            var gate = controller.Layout.entryBoundary;
            Teleport(gate.position - gate.forward * 1.5f + Vector3.up * .08f);
            camera.FaceInitialSpawn(Quaternion.LookRotation(gate.forward));
            yield return Until(() => player.IsGrounded, "TRAP04 grounded at the stopped hall");
            SetControlKeys(Key.W);
            yield return Until(() => Vector3.Dot(player.transform.position - gate.position, gate.forward) > .5f,
                "TRAP04 walked back into the stopped hall");
            SetControlKeys();
        }
        yield return ControlBarrier("schedule-after-stop");
        yield return new WaitForSeconds(1.25f);
        Check(controller.Announced == stopped, "TRAP04 no admissions after final stop");
        if (host)
        {
            if (gem.CanAcquire)
            {
                // TRAP-05 can drop the carrier's gem during the live hall portion.
                // Use the usual pickup before staging the finish station.
                ContestPlace(gem.Position, Quaternion.identity);
                yield return Until(() => player.IsGrounded, "TRAP04 staged next to dropped gem");
                double deadline = Time.realtimeSinceStartupAsDouble + 5;
                while (gem.CanAcquire && Time.realtimeSinceStartupAsDouble < deadline)
                {
                    gem.RequestAcquire();
                    yield return new WaitForSeconds(.2f);
                }
            }
            Check(gem.State == GemState.Carried && gem.Owner == manager.LocalClientId,
                "TRAP04 actual gem ownership before finish");
            ContestPlace(MarkerPoint("Mountain.V3.ReturnFinish"), Quaternion.identity);
        }
        yield return Until(() => game.Phase == FoundationPhase.Finished, "TRAP04 fixture approved match finish", 20);
        game.SetRematchConsentRpc(oldMatch, true);
        yield return Until(() => Bootstrap.state && Bootstrap.state.IsSpawned && Bootstrap.state.MatchIdentity != oldMatch &&
            Bootstrap.Corridor is { Ready: true }, "TRAP04 same room reconstructed a fresh corridor", 75);
        var fresh = Bootstrap.Corridor;
        yield return ControlBarrier("schedule-fresh-ready");
        if (host) fresh.SendRetiredMatchForTest(oldMatch);
        yield return ControlBarrier("schedule-old-match-packet");
        yield return new WaitForSeconds(.7f);
#if DEVELOPMENT_BUILD
        if (RelayNetworkProbe.Current != null)
        {
            RelayNetworkProbe.Current.Automatic = false;
            RelayNetworkProbe.Current.Restore();
        }
#endif
        Check(fresh.State == CorridorLifecycle.Inactive && fresh.Epoch == 0 && fresh.Completed == 0 && fresh.Bridge == 0 &&
              fresh.Announced == 0 && fresh.Layout.tiles.All(tile => tile.floorSupport.enabled), "TRAP04 rematch state clean");
        File.WriteAllText(ControlPath("pass", host), "PASS TRAP04 corridor scheduling. Sewer used the isolated boundary fixture. The Castle door and bridge checkpoints used owner movement.");
        yield return ControlBarrier("schedule-pass");
    }

    static void CompleteSewer(CorridorTrapController controller, GameplayCharacter character)
    {
        controller.SewerBoundary(character, CorridorRouteBoundary.Enter);
        controller.SewerBoundary(character, CorridorRouteBoundary.Endpoint);
        controller.SewerBoundary(character, CorridorRouteBoundary.Merge);
    }
}

namespace TwinEdge.Gameplay
{
    public sealed partial class CastleGameplay
    {
        internal Vector3 CorridorDoorStation => config.origin + config.undergroundDoor;
    }
}
#endif
