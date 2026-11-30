#if UNITY_EDITOR || DEVELOPMENT_BUILD
using System.IO;
using System.Collections;
using System.Linq;
using TwinEdge.Gameplay;
using TwinEdge.Presentation;
using UnityEngine;
using UnityEngine.InputSystem;

public sealed partial class V3GameplaySmoke
{
    IEnumerator RunCorridorSewer(GameStateManager game)
    {
        yield return Until(() => Bootstrap.Corridor is { Ready: true } && Bootstrap.ActiveSewer, "TRAP06 physical layout ready");
        var sewer = Bootstrap.ActiveSewer;
        var corridor = Bootstrap.Corridor;
        var castle = CastleGameplay.Current;
        var gem = GemOwnership.Current;
        var own = player.GetComponent<GameplayCharacter>();
        var camera = Camera.main.GetComponent<ThirdPersonCamera>();
        var south = Quaternion.LookRotation(Vector3.back);
        var station = MarkerPoint("Mountain.V3.ReturnFinish") + Vector3.forward * 10;
        ContestPlace(station + Vector3.back * (host ? 1.1f : 5), Quaternion.identity);
        yield return ControlBarrier("sewer-altar");
        if (host)
        {
            castle.PrepareSewerRecordsForTest();
            Check(game.AdvanceFoundation(FoundationPhase.SealPending), "TRAP06 isolated Outbound fixture");
            gem.UnlockServer(V3GameplayBootstrap.SafeGround(station) + Vector3.up);
        }
        yield return Until(() => gem.State == GemState.Available, "TRAP06 altar available");
        yield return ControlBarrier("sewer-available");
        if (host) gem.RequestAcquire();
        yield return Until(() => game.Phase == FoundationPhase.Return && !game.TransitionBlocksInput && castle.Returning,
            "TRAP06 approved first pickup and Return");
        if (host)
        {
            ContestPlace(castle.CorridorDoorStation + Vector3.forward * 1.8f, south);
            camera.FaceInitialSpawn(south);
            yield return Until(() => player.IsGrounded, "TRAP06 Castle door support");
            yield return new WaitForSeconds(.4f);
            SetControlKeys(Key.W);
            yield return Until(() => corridor.State == CorridorLifecycle.Running, "TRAP06 actual Castle door crossing");
            SetControlKeys();
        }
        yield return Until(() => corridor.State == CorridorLifecycle.Running, "TRAP06 live corridor epoch");

        float axis = sewer.channel.center.x;
        float dryX = axis + (host ? -2.25f : 2.25f);
        float north = sewer.interior.max.z;
        float southEnd = sewer.interior.min.z;
        void Place(float x, float y, float z, Quaternion rotation)
        {
            player.PlaceAtOwner(new Vector3(x, y + .09f, z), rotation);
            camera.FaceInitialSpawn(rotation);
        }
        Place(dryX, 57.94f, north + 2.2f, south);
        yield return Until(() => player.IsGrounded, "TRAP06 exterior dry approach support");
        Check(sewer.gates.All(gate => gate.gameObject.activeInHierarchy), "TRAP06 both gates physically present");
        SetControlKeys(Key.W);
        yield return new WaitForSeconds(1.12f);
        SetControlKeys(Key.W, Key.Space);
        yield return new WaitForSeconds(.7f);
        SetControlKeys();
        Check(player.transform.position.z > sewer.entry.position.z, "TRAP06 locked entrance blocks walk and jump");
        yield return ControlBarrier("sewer-locked");

        int slot = own.LobbySlot;
        var pads = castle.RenewalStationsForTest();
        int first = castle.SewerGlyphForTest(0);
        if (!host)
        {
            yield return PressSewerPad(pads[first]);
            yield return Until(() => castle.Progress(slot).SewerLength == 1, "TRAP06 Client approved first glyph");
            yield return PressSewerPad(pads[3]);
            yield return Until(() => castle.Progress(slot).SewerLength == 0, "TRAP06 Client Clear approved");
        }
        yield return ControlBarrier("sewer-client-clear");
        float glyphTime = Time.time;
        if (host)
        {
            yield return LocateSewerPad(pads[first]);
            castle.SubmitEarlierMatchSewerInputForTest(pads[first], slot);
            yield return new WaitForSeconds(.35f);
            Check(castle.Progress(slot).SewerLength == 0, "TRAP06 previous-match station command rejected");
            glyphTime = Time.time;
            yield return PressSewerPad(pads[first]);
            yield return Until(() => castle.Progress(slot).SewerLength == 1, "TRAP06 Host approved first glyph");
            int expected = castle.SewerGlyphForTest(1);
            var progress = castle.Progress(slot);
            yield return PressSewerPad(pads[(expected + 1) % 3]);
            Check(castle.Progress(slot).Equals(progress), "TRAP06 wrong glyph retains progress");
            for (int step = 1; step < 12; step++)
            {
                yield return PressSewerPad(pads[castle.SewerGlyphForTest(step)]);
                yield return Until(() => castle.Progress(slot).SewerLength == step + 1, $"TRAP06 approved glyph {step + 1}");
                Check(castle.SewerOpen == (step == 11), "TRAP06 unlock follows the full sequence");
            }
            Debug.Log($"TRAP06 GLYPH fixture_input_seconds={Time.time - glyphTime:F3}");
            if (CorridorPictures) PoleRuntimeCapture.SaveOwnerView(ControlPath("sewer-glyphs-open", host, "png"));
        }
        yield return Until(() => castle.SewerOpen && sewer.gates.All(gate => !gate.gameObject.activeInHierarchy),
            "TRAP06 shared approval opens both solid gate colliders", 65);
        yield return ControlBarrier("sewer-open");

        // Real continuous movement through entry, sample lanes, endpoint and the common merge.
        Place(dryX, 57.94f, north + 2.2f, south);
        yield return Until(() => player.IsGrounded, "TRAP06 live entrance support");
        yield return new WaitForSeconds(.5f);
        SetControlKeys(Key.W);
        yield return Until(() => player.transform.position.z < north - 4.1f, "TRAP06 physical entrance crossed");
        SetControlKeys();
        yield return MeasureSewerSpeed(false, 3.5f);
        yield return MeasureSewerSpeed(true, 8.4f);
        SetControlKeys(host ? Key.A : Key.D);
        yield return Until(() => Mathf.Abs(player.transform.position.x - axis) < 1.05f, "TRAP06 enters water");
        SetControlKeys();
        yield return Until(() => own.SewerSpeedScale < 1f, "TRAP06 receives server wet scale");
        yield return MeasureSewerSpeed(false, 2.975f);
        yield return MeasureSewerSpeed(true, 7.14f);
        int life = own.RespawnCount.Value;
        SetControlKeys(Key.Space);
        yield return Until(() => own.SewerSpeedScale == 1f && player.transform.position.y > sewer.waterHeight + .08f,
            "TRAP06 jump above the water exits wet state");
        SetControlKeys();
        yield return Until(() => own.SewerSpeedScale < 1 && player.IsGrounded, "TRAP06 landing restores wet state");
        Check(own.RespawnCount.Value == life, "TRAP06 water has no trap or death");
        if (CorridorPictures) PoleRuntimeCapture.SaveOwnerView(ControlPath("sewer-water-owner", host, "png"));
        SetControlKeys(host ? Key.D : Key.A);
        yield return Until(() => Mathf.Abs(player.transform.position.x - axis) > 2.20f,
            "TRAP06 channel lip can be stepped onto from water");
        SetControlKeys();
        yield return Until(() => own.SewerSpeedScale == 1, "TRAP06 receives server dry scale");
        if (CorridorPictures) PoleRuntimeCapture.SaveOwnerView(ControlPath("sewer-dry-owner", host, "png"));

        float routeTime = Time.time;
        float laneStart = player.transform.position.z;
        SetControlKeys(Key.W);
        float galleryZ = 2240 + (host ? -1f : 1f);
        yield return Until(() => player.transform.position.z < galleryZ, "TRAP06 physical endpoint crossed", 75);
        SetControlKeys();
        float laneMetres = laneStart - player.transform.position.z;
        float laneSeconds = Time.time - routeTime;
        yield return ControlBarrier("sewer-endpoint", 80);
        Check(corridor.Completed == 0, "TRAP06 endpoint alone is incomplete");
        camera.FaceInitialSpawn(Quaternion.LookRotation(Vector3.left));
        float galleryStart = player.transform.position.x;
        float galleryTime = Time.time;
        float galleryMetres = 0, gallerySeconds = 0;
        if (host)
        {
            SetControlKeys(Key.W);
            yield return Until(() => corridor.Completed == 1, "TRAP06 Host crossed common merge");
            SetControlKeys();
            galleryMetres = galleryStart - player.transform.position.x;
            gallerySeconds = Time.time - galleryTime;
        }
        yield return Until(() => corridor.Completed == 1, "TRAP06 one completed slot leaves corridor running");
        Check(corridor.State == CorridorLifecycle.Running, "TRAP06 only one route complete");
        if (!host)
        {
            galleryTime = Time.time;
            SetControlKeys(Key.W);
        }
        yield return Until(() => corridor.Completed == 3 && corridor.State == CorridorLifecycle.Paused,
            "TRAP06 both physical trips completed and paused the hall");
        SetControlKeys();
        if (!host)
        {
            galleryMetres = galleryStart - player.transform.position.x;
            gallerySeconds = Time.time - galleryTime;
        }
        Debug.Log($"TRAP06 ROUTE measured_dry_leg={laneMetres:F3}m lane_seconds={laneSeconds:F3} " +
                  $"measured_gallery_leg={galleryMetres:F3}m gallery_seconds={gallerySeconds:F3}");
        yield return ControlBarrier("sewer-complete");

        yield return RunSewerContest(own, camera, axis, sewer.bedHeight);
        yield return ControlBarrier("sewer-contest-complete");

        // Physical reentry resumes the scheduler. A second sewer trip and a hall trip
        // must independently cross the same merge before pausing again.
        if (host)
        {
            // The initial epoch ran its ordinary scheduler. Isolate the mixed-route
            // geometry and lifecycle here from random lethal contacts.
            corridor.HoldAdmissionsForSewerPathTest();
            Place(176, 57.94f, north + 3.3f, south);
            yield return new WaitForSeconds(.5f);
            SetControlKeys(Key.W);
            yield return Until(() => corridor.State == CorridorLifecycle.Running && corridor.Epoch == 2,
                "TRAP06 physical hall reentry resumes a new epoch");
            yield return Until(() => player.transform.position.z < north - 1.2f, "TRAP06 host inside hall entry");
            SetControlKeys(Key.D);
            yield return Until(() => player.transform.position.x < 173.55f, "TRAP06 host reached clear hall lane");
            SetControlKeys(Key.W, Key.LeftShift);
            yield return Until(() => player.transform.position.z < southEnd + 1.5f, "TRAP06 actual hall length", 75);
            SetControlKeys(Key.A);
            yield return Until(() => player.transform.position.x > 175.92f, "TRAP06 host reached hall exit lane");
            SetControlKeys(Key.W);
            yield return Until(() => player.transform.position.z < 2240.85f, "TRAP06 host crosses physical hall endpoint");
            SetControlKeys();
            camera.FaceInitialSpawn(Quaternion.LookRotation(Vector3.left));
            SetControlKeys(Key.W);
            yield return Until(() => corridor.Completed == 3 && corridor.State == CorridorLifecycle.Paused,
                "TRAP06 mixed paths completed after common merge", 75);
            SetControlKeys();
        }
        else
        {
            yield return Until(() => corridor.State == CorridorLifecycle.Running && corridor.Epoch == 2,
                "TRAP06 remote observes new epoch");
            Place(dryX, 57.94f, north + 3.3f, south);
            yield return new WaitForSeconds(.5f);
            SetControlKeys(Key.W, Key.LeftShift);
            yield return Until(() => player.transform.position.z < 2239.1f, "TRAP06 client physical sewer endpoint", 75);
            SetControlKeys();
            camera.FaceInitialSpawn(Quaternion.LookRotation(Vector3.left));
            SetControlKeys(Key.W, Key.LeftShift);
            yield return Until(() => player.transform.position.x < 174.7f, "TRAP06 client crosses mixed common merge");
            SetControlKeys();
            yield return Until(() => corridor.Completed == 3 && corridor.State == CorridorLifecycle.Paused,
                "TRAP06 remote observes both mixed paths complete", 90);
        }
        yield return ControlBarrier("sewer-mixed");
        ulong match = game.MatchIdentity;
        if (!host)
        {
            Place(axis, 57.94f, north + 3.3f, south);
            yield return new WaitForSeconds(.5f);
            SetControlKeys(Key.W);
            yield return Until(() => own.SewerSpeedScale < 1 && player.transform.position.z < north - 2,
                "TRAP06 partial sewer trip before disconnect");
            SetControlKeys();
        }
        yield return Until(() => corridor.Completed == 1, "TRAP06 reentry cleared the old slot completion");
        yield return ControlBarrier("sewer-rejoin-start");
        if (!host)
        {
            manager.Shutdown();
            yield return Until(() => !manager.IsListening && !sessions.HasSession, "TRAP06 client disconnected");
        }
        else yield return Until(() => !game.IsGameReady, "TRAP06 host observes disconnected slot");
        yield return ControlBarrier("sewer-rejoin-left", 55);
        if (!host)
        {
            yield return Until(() => Bootstrap.Corridor == null, "TRAP06 previous replica disposed");
            var join = sessions.JoinRoomAsync(File.ReadAllText(Path.Combine(evidence, "join-code.txt")));
            yield return Until(() => join.IsCompleted && sessions.HasSession, "TRAP06 client rejoined same room", 70);
            player = manager.LocalClient.PlayerObject.GetComponent<PlayerMovement>();
            own = player.GetComponent<GameplayCharacter>();
            Cursor.lockState = CursorLockMode.Locked;
            player.GetComponent<GameplayInput>().SimulateCapturedCursor = true;
            yield return Until(() => Bootstrap.Corridor is { Ready: true }, "TRAP06 renewed rejoin snapshot");
            corridor = Bootstrap.Corridor;
            sewer = Bootstrap.ActiveSewer;
            castle = CastleGameplay.Current;
        }
        yield return Until(() => game.IsGameReady && game.MatchIdentity == match &&
            castle.SewerOpen && sewer.gates.All(gate => !gate.gameObject.activeInHierarchy),
            "TRAP06 rejoin restores current match and common gate");
        Check(corridor.Completed == 1 && own.SewerSpeedScale == 1, "TRAP06 reconnect did not finish or persist wet movement");
        yield return ControlBarrier("sewer-rejoin-open", 65);

        var bridge = BridgeGameplay.Current;
        if (host) SetResultFixture(bridge, "deliveries", bridge.TotalDeliveries);
        yield return Until(() => bridge.ReturnActive, "TRAP06 staged existing bridge");
        var approach = bridge.EndPoint + bridge.Forward * 7.8f;
        var towardBridge = Quaternion.LookRotation(-bridge.Forward);
        yield return Until(() => Bootstrap.standbyCamera.isActiveAndEnabled && !Bootstrap.Presentation.IsTransitioning,
            "TRAP06 owner view restored after rejoin");
        camera = Bootstrap.standbyCamera.GetComponent<ThirdPersonCamera>();
        ContestPlace(approach + Vector3.Cross(Vector3.up, bridge.Forward) * (host ? -1.3f : 1.3f), towardBridge);
        camera.FaceInitialSpawn(towardBridge);
        yield return Until(() => player.IsGrounded, "TRAP06 bridge checkpoint approach has support");
        yield return ControlBarrier("sewer-bridge-approach");
        yield return new WaitForSeconds(.35f);
        if (host) SetControlKeys(Key.W);
        yield return Until(() => corridor.Bridge == 1 && corridor.State != CorridorLifecycle.Stopped,
            "TRAP06 one real bridge approval is insufficient");
        SetControlKeys();
        if (!host) SetControlKeys(Key.W);
        yield return Until(() => corridor.Bridge == 3 && corridor.State == CorridorLifecycle.Stopped,
            "TRAP06 both actual bridge approvals terminate the epoch");
        SetControlKeys();
        yield return ControlBarrier("sewer-done");
        File.WriteAllText(ControlPath("pass", host), "PASS TRAP06 physical sewer, contest, mixed bypass and rejoin.");
    }

    IEnumerator RunSewerContest(GameplayCharacter own, ThirdPersonCamera camera, float axis, float bed)
    {
        var remote = FindObjectsByType<GameplayCharacter>(FindObjectsSortMode.None).Single(p => !p.IsOwner && p.IsSpawned);
        var holder = host ? own : remote;
        var victim = host ? remote : own;
        var gem = GemOwnership.Current;
        contestMouse = InputSystem.AddDevice<Mouse>();
        float z = 2300;
        if (host)
            Check(gem.TryDropServer(gem.Owner, new Vector3(axis, bed + .08f, z + .85f)),
                "TRAP06 stage gem on the bed before exercising grab without gem");
        yield return Until(() => gem.State == GemState.Dropped, "TRAP06 neither peer holding gem for grab");
        void Place(Vector3 feet, Vector3 facing)
        {
            var rotation = Quaternion.LookRotation(facing);
            player.PlaceAtOwner(feet, rotation);
            camera.FaceInitialSpawn(rotation);
        }
        Place(new Vector3(axis - 2.55f, 58.08f, z + (host ? .74f : -.74f)), host ? Vector3.back : Vector3.forward);
        yield return ControlBarrier("sewer-dry-contest");
        yield return new WaitForSeconds(.55f);
        if (host) yield return Tap(Key.F);
        yield return Until(() => holder.HeldForTest == victim.OwnerClientId, "TRAP06 grab accepted on dry walk");
        if (!host)
        {
            yield return Until(() => !camera.ShowsFirstPerson, "TRAP06 grab uses third person in vault");
            for (int i = 0; i < 8; i++) yield return Tap(Key.F);
        }
        yield return Until(() => holder.HeldForTest == ulong.MaxValue, "TRAP06 resistance releases victim");
        if (!host && LocalPresentationSettings.PrefersFirstPerson)
            yield return Until(() => camera.ShowsFirstPerson, "TRAP06 preferred perspective returns");

        Vector3 throwFrom = new(axis - 2.7f, 58.08f, z + 4.69f);
        Vector3 throwTarget = new(axis - 2.22f, 58.08f, z + 3.31f);
        Vector3 throwDirection = throwTarget - throwFrom;
        yield return Until(() => manager.ServerTime.Time > holder.GrabReadyAtForTest + .1, "TRAP06 grab cooldown elapsed");
        Place(host ? throwFrom : throwTarget, host ? throwDirection : -throwDirection);
        yield return ControlBarrier("sewer-throw-dry");
        yield return new WaitForSeconds(.55f);
        if (host) yield return Tap(Key.F);
        yield return Until(() => holder.HeldForTest == victim.OwnerClientId, "TRAP06 grab for dry-to-water throw");
        if (!host) Check(own.SewerSpeedScale == 1, "TRAP06 carried capsule is above the water");
        if (host) yield return Tap(Key.F);
        yield return Until(() => holder.HeldForTest == ulong.MaxValue, "TRAP06 throw release replicated");
        if (!host)
            yield return Until(() => own.SewerSpeedScale < 1 && player.IsGrounded,
                "TRAP06 thrown owner lands inside the water");
        yield return ControlBarrier("sewer-throw-water");

        int life = own.RespawnCount.Value;
        Place(new Vector3(axis, bed + .08f, z + (host ? .85f : -.85f)), host ? Vector3.back : Vector3.forward);
        yield return ControlBarrier("sewer-wet-contest");
        yield return Until(() => own.SewerSpeedScale < 1f && manager.ServerTime.Time >= own.ControlledUntilForTest,
            "TRAP06 both owners in water for PvP");
        if (host) yield return Tap(Key.E);
        yield return Until(() => gem.State == GemState.Carried && gem.Owner == holder.OwnerClientId,
            "TRAP06 Host picks up staged gem from the channel");
        uint gemRevision = gem.Revision;
        yield return new WaitForSeconds(2.1f);
        if (!host) yield return Click();
        yield return Until(() => gem.State == GemState.Dropped && gem.Revision > gemRevision,
            "TRAP06 water combat drops the gem after existing pickup protection expires");
        Check(Mathf.Abs(gem.Position.x - axis) < 1f && Mathf.Abs(gem.Position.y - (bed + .65f)) < .15f &&
            Mathf.Abs(gem.Position.z - z) < 5, "TRAP06 dropped gem stays on the channel support");
        Check(own.RespawnCount.Value == life, "TRAP06 PvP and water preserve life");
        if (!host)
        {
            SetControlKeys(Key.W);
            yield return Until(() => Mathf.Abs(gem.Position.z - player.transform.position.z) < 1.45f,
                "TRAP06 client reaches dropped gem");
            SetControlKeys();
            yield return Tap(Key.E);
        }
        yield return Until(() => gem.State == GemState.Carried && gem.Revision > gemRevision + 1,
            "TRAP06 other owner reacquires the shallow-water gem");
    }

    IEnumerator LocateSewerPad(CastleStation pad)
    {
        var target = pad.transform.position;
        player.PlaceAtOwner(new Vector3(target.x, 58.06f, target.z + .16f), Quaternion.LookRotation(Vector3.back));
        yield return Until(() => player.GetComponent<PlayerInteraction>().CurrentTarget is CastleStation closest && closest == pad,
            $"TRAP06 E targets {pad.Kind} {pad.Value}");
        yield return new WaitForSeconds(.35f);
    }

    IEnumerator PressSewerPad(CastleStation pad)
    {
        yield return LocateSewerPad(pad);
        SetControlKeys(Key.E);
        yield return new WaitForSeconds(.13f);
        SetControlKeys();
        yield return new WaitForSeconds(.18f);
    }

    IEnumerator MeasureSewerSpeed(bool sprint, float expected)
    {
        SetControlKeys(sprint ? new[] { Key.W, Key.LeftShift } : new[] { Key.W });
        yield return new WaitForSeconds(.75f);
        float start = Time.time;
        float position = player.transform.position.z;
        yield return new WaitForSeconds(.8f);
        float elapsed = Time.time - start;
        float metres = position - player.transform.position.z;
        float speed = metres / elapsed;
        SetControlKeys();
        Debug.Log($"TRAP06 SPEED expected={expected:F3} measured={speed:F3} distance={metres:F3} seconds={elapsed:F3}");
        Check(Mathf.Abs(speed - expected) < .24f, $"TRAP06 measured input speed {expected:F3}");
    }
}

namespace TwinEdge.Gameplay
{
    public sealed partial class CastleGameplay
    {
        internal void PrepareSewerRecordsForTest()
        {
            RecordSolvedPuzzle(crossBridge: true);
        }

        internal int SewerGlyphForTest(int index) => ((SolvedCode(index / 3) >> (index % 3 * 2)) & 3) - 1;
        internal CastleStation[] RenewalStationsForTest() => stations.Skip(firstRenewalStation).ToArray();
        internal void SubmitEarlierMatchSewerInputForTest(CastleStation station, int slot) =>
            RequestStationUseRpc(station.Id, Stage, Progress(slot).Revision,
                NetworkManager.LocalClient.PlayerObject.GetComponent<GameplayCharacter>().RespawnCount.Value,
                Selection(slot).Revision, game.MatchIdentity - 1, game.ActionRevision);
    }
}
#endif
