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
    IEnumerator RunCorridorDamage(GameStateManager game)
    {
        yield return Until(() => Bootstrap.Corridor is { Ready: true }, "TRAP05 initial snapshot");
#if DEVELOPMENT_BUILD
        if (RelayNetworkProbe.Current != null) RelayNetworkProbe.Current.Segment = "corridor-damage";
#endif
        var corridor = Bootstrap.Corridor;
        var gem = GemOwnership.Current;
        var character = player.GetComponent<GameplayCharacter>();
        int slot = character.LobbySlot;
        var camera = Camera.main.GetComponent<ThirdPersonCamera>();
        var facing = Quaternion.LookRotation(Vector3.back);
        int Tile(int wave, int peer) => (wave * 2 + peer) * 10;
        Vector3 Station(int wave, int peer) => corridor.Layout.tiles[Tile(wave, peer)].worldCenter + Vector3.up * .12f;
        Vector3 spawn = Station(0, slot);
        player.PlaceAtOwner(spawn, facing);
        camera.FaceInitialSpawn(facing);
        yield return Until(() => player.IsGrounded, "TRAP05 grounded on stored supports");
        yield return ControlBarrier("damage-altar");
        if (host)
        {
            CastleGameplay.Current.PrepareCavernProbe();
            Check(game.AdvanceFoundation(FoundationPhase.SealPending), "TRAP05 prepare focused SealPending");
            gem.UnlockServer(spawn + Vector3.up * .65f);
        }
        yield return Until(() => gem.State == GemState.Available, "TRAP05 available gem");
        yield return ControlBarrier("damage-available");
        if (host) gem.RequestAcquire();
        yield return Until(() => game.Phase == FoundationPhase.Return && !game.TransitionBlocksInput,
            "TRAP05 real pickup and Return");
        if (host) corridor.StartDamageFixture();
        yield return Until(() => corridor.State == CorridorLifecycle.Running, "TRAP05 Running");
        Check(corridor.Layout.commissioningSeals.All(seal => seal.enabled), "TRAP05 live route remains sealed");
        if (host) Check(gem.TryDropServer(gem.Owner, spawn), "TRAP05 prepare actual reacquisition after protection");
        yield return Until(() => gem.State == GemState.Dropped, "TRAP05 staged gem dropped");

        for (int wave = 0; wave < 3; wave++)
        {
            // Reuse wave two's launchers for the lethal strike after their approved rest.
            int rowPair = Math.Min(wave, 1);
            player.PlaceAtOwner(Station(rowPair, slot), facing);
            yield return Until(() => player.IsGrounded, "TRAP05 grounded for arrow wave");
            yield return ControlBarrier("damage-ready-" + wave);
            if (host)
            {
                yield return Until(() => corridor.SampledFixturePosition(0, Station(rowPair, 0)) &&
                    corridor.SampledFixturePosition(1, Station(rowPair, 1)), "TRAP05 approved owner samples");
                var first = ScheduleSingleArrow(corridor, Tile(rowPair, 0));
                ScheduleSingleArrow(corridor, Tile(rowPair, 1));
                if (wave != 1)
                {
                    yield return Until(() => game.MatchServerTime >= first.ActiveStart - .22, "TRAP05 reacquisition during warning");
                    gem.RequestAcquire();
                    yield return Until(() => gem.State == GemState.Carried && gem.Owner == character.OwnerClientId,
                        "TRAP05 owner picked up gem during warning");
                }
            }
            if (wave == 2) break;
            int strikes = wave + 1;
            yield return Until(() => character.CorridorStrike.Strikes == strikes, $"TRAP05 physical arrow strike {strikes}");
            var strike = character.CorridorStrike;
            float expected = wave == 0 ? .85f : .70f;
            Check(strike.LastTrap == CorridorTrapKind.Arrow && Math.Abs(strike.ResetAt - strike.SlowUntil - 5) < .0001 &&
                Math.Abs(strike.SlowUntil - strike.ImmuneUntil - 2.65) < .0001, "TRAP05 replicated arrow deadlines");
            yield return Until(() => Mathf.Abs(character.CorridorSpeedScale - expected) < .001f,
                "TRAP05 owner applied replicated slow");
            Debug.Log($"TRAP05 OWNER_DAMAGE slot={slot} state={strike.Revision} strike={strikes} stamina={character.StaminaFraction:F3} clock={game.MatchServerTime:F6} wall={CorridorTrapController.ProbeWallClock:F6}");

            if (wave == 0)
            {
                yield return Until(() => gem.State == GemState.Dropped, "TRAP05 protection bypass dropped gem");
                Check(gem.IsSpawned && Vector3.Distance(gem.Position, Station(0, 0) + Vector3.up * .65f) < .3f,
                    "TRAP05 supported first strike drop position");
                yield return ControlBarrier("damage-first-drop");
                if (host)
                {
                    gem.RequestAcquire();
                    yield return Until(() => gem.State == GemState.Carried, "TRAP05 actual first drop reacquired");
                }
            }
            // Move away from the arrow line in the direction of the corridor.
            SetControlKeys(Key.W);
            float walk = 3.5f * expected;
            yield return Until(() => Mathf.Abs(HorizontalSpeed() - walk) < .30f,
                $"TRAP05 actual walk at strike {strikes}");
            if (wave == 1)
            {
                SetControlKeys(Key.W, Key.LeftShift);
                yield return Until(() => Mathf.Abs(HorizontalSpeed() - 8.4f * expected) < .45f,
                    "TRAP05 actual sprint at strike two");
                SetControlKeys(Key.W, Key.LeftShift, Key.Space);
                yield return Until(() => player.transform.position.y > spawn.y + .6f &&
                    character.CorridorSpeedScale < .8f, "TRAP05 actual jump while slowed");
                SetControlKeys();
                yield return Until(() => character.CorridorSpeedScale == 1 && character.CorridorStrike.Strikes == 2,
                    "TRAP05 speed restored while second strike retained");
                // Allow rest and reliable arrow completion before reusing the launchers.
                yield return new WaitForSeconds(.8f);
            }
            SetControlKeys();
            yield return ControlBarrier("damage-observed-" + strikes);
        }

        yield return Until(() => character.RespawnCount.Value == 1 && character.OwnerLife == 1 &&
            Vector3.Distance(player.transform.position, corridor.Layout.respawnSlots[slot].position) < .4f,
            "TRAP05 third strike restored owner at its saved anchor");
        yield return Until(() => character.CorridorStrike.Strikes == 0 && character.StaminaFraction >= .99f &&
            gem.State == GemState.Dropped, "TRAP05 clean life, stamina and final stone");
        var finalGem = gem.Position;
        uint finalRevision = gem.Revision;
        Check(Vector3.Distance(finalGem, Station(1, 0) + Vector3.up * .65f) < .3f &&
            Vector3.Distance(finalGem, player.transform.position) > 2,
            "TRAP05 lethal drop remained at contact, separate from entrance");
        yield return new WaitForSeconds(.7f);
        Check(gem.Position == finalGem && gem.Revision == finalRevision && character.RespawnCount.Value == 1,
            "TRAP05 no extra gem revision, relocation or duplicate death");

        var collapse = corridor.Layout.tiles.First(t => t.row == 3 && t.column == 5);
        if (!host)
        {
            player.PlaceAtOwner(finalGem + Vector3.right * 1.2f - Vector3.up * .53f, facing);
            yield return Until(() => player.IsGrounded, "TRAP05 opponent grounded next to gem");
        }
        yield return ControlBarrier("damage-opponent-pickup");
        if (!host)
        {
            double pickupDeadline = Time.realtimeSinceStartupAsDouble + 8;
            while (gem.State == GemState.Dropped && Time.realtimeSinceStartupAsDouble < pickupDeadline)
            {
                gem.RequestAcquire();
                yield return new WaitForSeconds(.25f);
            }
        }
        yield return Until(() => gem.State == GemState.Carried, "TRAP05 opponent acquired the dropped gem", 8);
        if (!host)
        {
            Check(gem.Owner == character.OwnerClientId, "TRAP05 single owner is the opponent");
            player.PlaceAtOwner(collapse.worldCenter + Vector3.up * .12f, facing);
        }
        yield return ControlBarrier("damage-collapse-ready");
        if (host)
        {
            yield return Until(() => corridor.SampledFixturePosition(1, collapse.worldCenter), "TRAP05 collapse server sample");
            corridor.ScheduleDamageFixture(CorridorTrapKind.Collapse, collapse.id - 1, 19);
        }
        yield return Until(() => !collapse.floorSupport.enabled, "TRAP05 observed approved hole");
        if (!host)
            yield return Until(() => character.RespawnCount.Value == 2 && character.OwnerLife == 2 &&
                Vector3.Distance(player.transform.position, corridor.Layout.respawnSlots[slot].position) < .4f,
                "TRAP05 physical fall respawned new life");
        yield return Until(() => gem.State == GemState.Dropped && gem.Position.y is > 58 and < 59 &&
            (gem.Position - collapse.worldCenter).sqrMagnitude < 25,
            "TRAP05 collapse gem recovered to nearby valid floor");
        yield return Until(() => collapse.floorSupport.enabled && collapse.floorRenderer.enabled,
            "TRAP05 support restored by server approval");
        yield return ControlBarrier("damage-collapse-done");

        var shock = corridor.Layout.tiles.First(t => t.row == 5 && t.column == 5);
        if (host)
        {
            player.PlaceAtOwner(shock.worldCenter + Vector3.up * .12f, facing);
            yield return Until(() => corridor.SampledFixturePosition(0, shock.worldCenter), "TRAP05 shock server sample");
            corridor.ScheduleDamageFixture(CorridorTrapKind.Shock, shock.id - 1, 7);
            yield return Until(() => character.BlocksContestImpulse, "TRAP05 pure shock movement");
            yield return Until(() => !character.BlocksContestImpulse, "TRAP05 motion completes");
            Check(character.CorridorStrike.Strikes == 0 && character.StaminaFraction == 1 &&
                Vector3.Distance(player.transform.position, shock.worldCenter) > .5f, "TRAP05 shock spent no damage or stamina");
        }
        yield return ControlBarrier("damage-shock-done");
        if (Environment.GetCommandLineArgs().Contains("-v3CorridorDamageExtended"))
        {
            yield return RunCorridorDamageEdges(game, corridor, character, camera, facing);
            yield return RunCorridorDamageCompetition(game);
        }
#if DEVELOPMENT_BUILD
        if (RelayNetworkProbe.Current != null)
        {
            RelayNetworkProbe.Current.Automatic = false;
            RelayNetworkProbe.Current.Restore();
        }
#endif
        if (CorridorPictures)
            PoleRuntimeCapture.SaveOwnerView(ControlPath("damage-entrance", host, "png"));
        File.WriteAllText(ControlPath("pass", host), "PASS TRAP05 focused live arrows, owner movement, gem pickup/drop, death, collapse and shock.");
        yield return ControlBarrier("damage-pass");
    }

    static CorridorTrapActivation ScheduleSingleArrow(CorridorTrapController corridor, int index)
    {
        var tile = corridor.Layout.tiles[index];
        uint revision = corridor.FixtureNextRevision(index);
        for (uint seed = 1; seed < 100; seed++)
        {
            var activation = new CorridorTrapActivation(CorridorTrapKind.Arrow, tile, 0, 0, revision, 0, seed);
            if (activation.ArrowOrigin(tile, 1).z - tile.worldCenter.z > 1.15f &&
                activation.ArrowOrigin(tile, 2).z - tile.worldCenter.z > 1.15f)
                return corridor.ScheduleDamageFixture(CorridorTrapKind.Arrow, index, seed);
        }
        throw new InvalidOperationException("TRAP05 no separated arrow trajectories");
    }

    IEnumerator RunCorridorDamageEdges(GameStateManager game, CorridorTrapController corridor,
        GameplayCharacter character, ThirdPersonCamera camera, Quaternion facing)
    {
        if (host)
        {
            var flame = corridor.Layout.tiles[74];
            var spike = corridor.Layout.tiles[75];
            var seam = (flame.worldCenter + spike.worldCenter) * .5f;
            player.PlaceAtOwner(seam + Vector3.up * .12f, facing);
            yield return Until(() => corridor.SampledFixturePosition(0, seam), "TRAP05 overlapping attack sample");
            var first = corridor.ScheduleDamageFixture(CorridorTrapKind.Flame, 74, 2);
            double lead = first.ActiveStart - first.WarningStart -
                CorridorTrapDefinition.For(CorridorTrapKind.Spike).WarningSeconds(spike.zone);
            corridor.ScheduleDamageFixture(CorridorTrapKind.Spike, 75, 3, lead);
            int life = character.OwnerLife;
            yield return Until(() => character.CorridorStrike is { Strikes: 1, LastTrap: CorridorTrapKind.Flame },
                "TRAP05 deterministic same-tick contact order");
            yield return Until(() => character.CorridorStrike is { Strikes: 2, LastTrap: CorridorTrapKind.Flame },
                "TRAP05 one activation approved again after immunity");
            yield return Until(() => character.OwnerLife == life + 1 && character.CorridorStrike.Strikes == 0,
                "TRAP05 repeated physical contact killed once");

            var west = corridor.Layout.tiles[0];
            float edge = west.floorBounds.max.z;
            var safe = new Vector3(west.worldCenter.x, west.worldCenter.y + .12f, edge + .08f);
            player.PlaceAtOwner(safe, facing);
            camera.FaceInitialSpawn(facing);
            yield return new WaitForSeconds(.55f);
            Check(character.CorridorStrike.Region == CorridorDamageRegion.Entrance,
                "TRAP05 sampled inside entrance safety");
            corridor.ScheduleDamageFixture(CorridorTrapKind.Arrow, 0, EdgeArrowSeed(corridor, 0));
            corridor.ScheduleDamageFixture(CorridorTrapKind.Arrow, 9, EdgeArrowSeed(corridor, 9));
            yield return Until(() => character.CorridorStrike is { Strikes: 1, Region: CorridorDamageRegion.Entrance },
                "TRAP05 real arrow hit over safe-zone edge");
            yield return Until(() => character.CorridorStrike is { Strikes: 2, Region: CorridorDamageRegion.Entrance },
                "TRAP05 stationary safe-zone resident hit again");
            SetControlKeys(Key.W);
            yield return Until(() => player.transform.position.z < edge - .45f &&
                character.CorridorStrike is { Strikes: 2, Region: CorridorDamageRegion.Hall },
                "TRAP05 leaving safety retained strike record");
            SetControlKeys(Key.S);
            yield return Until(() => character.CorridorStrike is { Strikes: 0, Region: CorridorDamageRegion.Entrance },
                "TRAP05 physical reentry reset the record once");
            SetControlKeys();
        }
        yield return ControlBarrier("damage-entrance-edges");

        var rejoinTile = corridor.Layout.tiles[60];
        if (!host) player.PlaceAtOwner(rejoinTile.worldCenter + Vector3.up * .12f, facing);
        yield return ControlBarrier("damage-rejoin-position");
        if (host)
        {
            yield return Until(() => corridor.SampledFixturePosition(1, rejoinTile.worldCenter), "TRAP05 rejoin server sample");
            ScheduleSingleArrow(corridor, 60);
        }
        ulong match = game.MatchIdentity;
        uint epoch = corridor.Epoch;
        ulong playerId = character.NetworkObjectId;
        if (!host)
            yield return Until(() => character.CorridorStrike.Strikes == 1, "TRAP05 old PlayerObject wounded before rejoin");
        yield return ControlBarrier("damage-rejoin-leave");
        if (!host)
        {
            manager.Shutdown();
            yield return Until(() => !manager.IsListening && !sessions.HasSession && Bootstrap.Corridor == null,
                "TRAP05 previous client replica disposed", 40);
        }
        else yield return Until(() => !game.IsGameReady, "TRAP05 server observed disconnect", 40);
        yield return ControlBarrier("damage-rejoin-disconnected", 50);
        if (!host)
        {
            var join = sessions.JoinRoomAsync(File.ReadAllText(Path.Combine(evidence, "join-code.txt")));
            yield return Until(() => join.IsCompleted && sessions.HasSession &&
                Bootstrap.Corridor is { Ready: true } c && c.Epoch == epoch, "TRAP05 same-epoch live snapshot", 60);
            player = manager.LocalClient.PlayerObject.GetComponent<PlayerMovement>();
            character = player.GetComponent<GameplayCharacter>();
            Cursor.lockState = CursorLockMode.Locked;
            player.GetComponent<GameplayInput>().SimulateCapturedCursor = true;
            yield return Until(() => (player.transform.position - Bootstrap.Corridor.Layout.respawnSlots[1].position)
                .sqrMagnitude < .16f, "TRAP05 real rejoin at stored entrance");
            Check(character.NetworkObjectId != playerId && character.RespawnCount.Value == 0 &&
                character.CorridorStrike.Strikes == 0 && character.CorridorSpeedScale == 1,
                "TRAP05 new PlayerObject rejected previous injury");
        }
        yield return Until(() => game.IsGameReady && game.MatchIdentity == match, "TRAP05 same match ready again", 45);
        yield return ControlBarrier("damage-rejoin-done");
    }

    IEnumerator RunCorridorDamageCompetition(GameStateManager game)
    {
        var corridor = Bootstrap.Corridor;
        var own = player.GetComponent<GameplayCharacter>();
        var other = FindObjectsByType<GameplayCharacter>(FindObjectsSortMode.None).Single(c => !c.IsOwner);
        var hitter = host ? own : other;
        var victim = host ? other : own;
        contestMouse = InputSystem.AddDevice<Mouse>();
        if (host) own.ValidateCorridorStaminaFixture();
        var gem = GemOwnership.Current;
        var oldGem = gem.Position;
        uint oldRevision = gem.Revision;
        var oldSupport = corridor.Layout.tiles.First(t => t.floorBounds.Contains(
            new Vector3(oldGem.x, t.floorBounds.center.y, oldGem.z)));
        yield return ControlBarrier("damage-gem-support-baseline");
        if (host) corridor.ScheduleDamageFixture(CorridorTrapKind.Collapse, oldSupport.id - 1, 43);
        yield return Until(() => !oldSupport.floorSupport.enabled && gem.State == GemState.Dropped &&
            gem.Revision == oldRevision + 1 && gem.Position != oldGem && gem.Position.y is > 58 and < 59,
            "TRAP05 already-dropped gem relocated once when its support opened");
        var newGem = gem.Position;
        yield return Until(() => oldSupport.floorSupport.enabled, "TRAP05 support under old gem restored");
        Check(gem.Revision == oldRevision + 1 && gem.Position == newGem,
            "TRAP05 restoration did not move the gem back");
        yield return ControlBarrier("damage-gem-support-done");

        var lane = corridor.Layout.tiles[0];
        Vector3 safeArena = new(170, lane.worldCenter.y, lane.floorBounds.max.z + .08f);
        yield return PlacePair(safeArena, 1.6f, "damage-contest-safe");
        double before = victim.HitReactAtForTest;
        if (host)
        {
            corridor.ScheduleDamageFixture(CorridorTrapKind.Arrow, 0, EdgeArrowSeed(corridor, 0));
            yield return Until(() => hitter.CorridorStrike.Strikes == 1 && hitter.CorridorSpeedScale == .85f,
                "TRAP05 attacker slowed inside safety");
            yield return Click();
        }
        yield return Until(() => victim.HitReactAtForTest > before, "TRAP05 real attack during first slow");
        Check(victim.CorridorStrike.Strikes == 0, "TRAP05 PvP impact added no trap strike");
        yield return ControlBarrier("damage-contest-hit");
        if (!host) yield return Until(() => !victim.BlocksContestImpulse, "TRAP05 owner completed prior PvP motion");
        yield return ControlBarrier("damage-contest-hit-motion-done");

        var tile = corridor.Layout.tiles[95];
        Vector3 seam = tile.worldCenter - Vector3.right * 2.5f;
        yield return PlacePair(seam - Vector3.right * .16f, 1.55f, "damage-contest-hold");
        if (host) yield return Tap(Key.F);
        yield return Until(() => victim.HolderForTest == hitter.OwnerClientId && victim.transform.position.y > seam.y + .4f,
            "TRAP05 real held capsule on trap seam");
        if (host)
        {
            var falling = corridor.ScheduleDamageFixture(CorridorTrapKind.Falling, 95, 17);
            var nextTile = corridor.Layout.tiles[96];
            double warning = CorridorTrapDefinition.For(CorridorTrapKind.Flame).WarningSeconds(nextTile.zone);
            corridor.ScheduleDamageFixture(CorridorTrapKind.Flame, 96, 5, falling.ActiveStart - falling.WarningStart - warning);
            yield return Until(() => victim.CorridorStrike is { Strikes: 1, LastTrap: CorridorTrapKind.Falling },
                "TRAP05 valid hit while held");
            Check(victim.HolderForTest == hitter.OwnerClientId, "TRAP05 ordinary strike retained carry relation");
            yield return Tap(Key.F);
        }
        yield return Until(() => hitter.HeldForTest == ulong.MaxValue &&
            (victim.CorridorStrike is { Strikes: 2, LastTrap: CorridorTrapKind.Flame } || victim.RespawnCount.Value > 0),
            "TRAP05 real throw carried the victim into flame");
        yield return Until(() => victim.RespawnCount.Value == 1, "TRAP05 thrown victim's third strike killed once");

        yield return Until(() => game.MatchServerTime > hitter.GrabReadyAtForTest + .1 &&
            hitter.StaminaFraction > .65f, "TRAP05 grab and stamina recovered");
        var collapse = corridor.Layout.tiles[104];
        Vector3 nearPit = collapse.worldCenter - Vector3.right * 3.9f;
        if (host)
        {
            player.PlaceAtOwner(nearPit + Vector3.up * .12f, Quaternion.LookRotation(Vector3.right));
        }
        else
        {
            player.PlaceAtOwner(nearPit + Vector3.right * 1.55f + Vector3.up * .12f,
                Quaternion.LookRotation(Vector3.left));
        }
        yield return ControlBarrier("damage-contest-pit");
        yield return new WaitForSeconds(.35f);
        if (host)
        {
            var opening = corridor.ScheduleDamageFixture(CorridorTrapKind.Collapse, 104, 27);
            yield return Until(() => game.MatchServerTime >= opening.ActiveStart - .30,
                "TRAP05 late-warning grab for a short throw");
            yield return Tap(Key.F);
            yield return Until(() => hitter.HeldForTest == victim.OwnerClientId, "TRAP05 grab at collapse edge");
            yield return Until(() => !collapse.floorSupport.enabled, "TRAP05 physical opening before throw");
            yield return Tap(Key.F);
        }
        yield return Until(() => victim.RespawnCount.Value == 2 && victim.CorridorStrike.Strikes == 0 &&
            Vector3.Distance(victim.transform.position, corridor.Layout.respawnSlots[1].position) < .5f,
            "TRAP05 real PvP throw into collapse restored at the entrance");
        yield return Until(() => collapse.floorSupport.enabled, "TRAP05 collapse after throw restored");
        yield return ControlBarrier("damage-contest-done");

        if (host)
        {
            yield return Until(() => hitter.CorridorStrike.Strikes == 0, "TRAP05 live strike-reset deadline");
            var shock = corridor.Layout.tiles[111];
            player.PlaceAtOwner(shock.worldCenter + Vector3.up * .12f, Quaternion.identity);
            yield return Until(() => corridor.SampledFixturePosition(0, shock.worldCenter), "TRAP05 shock and arrow sample");
            var arrow = ScheduleSingleArrow(corridor, 110);
            var origin = corridor.Layout.tiles[110].arrowAnchor;
            double flight = (shock.worldCenter.x - origin.x) / CorridorTrapDefinition.ArrowSpeed;
            double warning = CorridorTrapDefinition.For(CorridorTrapKind.Shock).WarningSeconds(shock.zone);
            corridor.ScheduleDamageFixture(CorridorTrapKind.Shock, 111, 7,
                arrow.ActiveStart - arrow.WarningStart - warning + flight + .09);
            yield return Until(() => hitter.CorridorStrike.Strikes == 1, "TRAP05 arrow before shock");
            var strike = hitter.CorridorStrike;
            float staminaBeforeShock = hitter.StaminaFraction;
            yield return Until(() => hitter.BlocksContestImpulse && game.MatchServerTime < strike.ImmuneUntil,
                "TRAP05 shock approved during general immunity");
            Check(hitter.CorridorStrike.Equals(strike) && hitter.StaminaFraction >= staminaBeforeShock - .001f,
                "TRAP05 shock retained strike state, timers and stamina");
        }
        yield return ControlBarrier("damage-immune-shock");

        yield return Until(() => hitter.CorridorStrike.Strikes == 0 && hitter.StaminaFraction > .97f &&
            game.MatchServerTime > hitter.GrabReadyAtForTest, "TRAP05 exhaustion probe starts at restored pool");
        var exhaustTile = corridor.Layout.tiles[133];
        Vector3 exhaustSeam = exhaustTile.worldCenter + Vector3.right * 2.5f;
        yield return PlacePair(exhaustSeam + Vector3.right * .095f, 1.55f, "damage-contest-exhaustion");
        if (host)
        {
            yield return Tap(Key.F);
            yield return Until(() => hitter.HeldForTest == victim.OwnerClientId && hitter.StaminaFraction < .86f,
                "TRAP05 real hold consumed stamina before trap");
            corridor.ScheduleDamageFixture(CorridorTrapKind.Falling, exhaustTile.id - 1, 21);
        }
        yield return Until(() => hitter.CorridorStrike.Strikes == 2 && hitter.StaminaFraction <= .005f &&
            hitter.HeldForTest == ulong.MaxValue && victim.HolderForTest == ulong.MaxValue,
            "TRAP05 second trap debit exhausted the holder and released the victim");
        yield return new WaitForSeconds(.35f);
        Check(hitter.StaminaFraction <= .005f, "TRAP05 exhaustion kept its recovery delay");
        yield return ControlBarrier("damage-contest-exhausted");
    }

    static uint EdgeArrowSeed(CorridorTrapController corridor, int index)
    {
        var tile = corridor.Layout.tiles[index];
        for (uint seed = 1; seed < 200; seed++)
        {
            var arrow = new CorridorTrapActivation(CorridorTrapKind.Arrow, tile, 0, 0,
                corridor.FixtureNextRevision(index), 0, seed);
            if (arrow.ArrowOrigin(tile, 1).z > tile.floorBounds.max.z - .30f) return seed;
        }
        throw new InvalidOperationException("TRAP05 no trajectory overlapping the safe-zone edge");
    }

    float HorizontalSpeed()
    {
        var velocity = player.Velocity;
        return new Vector2(velocity.x, velocity.z).magnitude;
    }
}

namespace TwinEdge.Gameplay
{
    public sealed partial class GameplayCharacter
    {
        internal void ValidateCorridorStaminaFixture()
        {
            if (!IsServer || !CorridorTrapController.DamageFixture || !contestGame.AcceptsGameplay ||
                held.Value != NoPlayer || strikePending)
                throw new InvalidOperationException("TRAP05 stamina fixture needs the idle server character");
            float prior = stamina.Value;
            var clocks = (recoverAt, spentAt, sprintIntentUntil, sprintUntil.Value, hitReactAt.Value);
            try
            {
                if (maximumStamina != 100) throw new InvalidOperationException("TRAP05 saved Player maximum changed");
                foreach (float value in new[] { 100f, 80f, 60f, 30f, 18f, 0f })
                {
                    stamina.Value = value;
                    ApplyCorridorStrikeStaminaServer(1);
                    ExpectStamina(value * .5f, "half");
                    stamina.Value = value;
                    ApplyCorridorStrikeStaminaServer(2);
                    ExpectStamina(Mathf.Max(0, value - 30), "max-30 clamp");
                    if (value is > 0 and <= 30 && (recoverAt != Now + emptyRecoveryDelay || SprintAllowed))
                        throw new InvalidOperationException("TRAP05 empty recovery and sprint gate");
                }

                stamina.Value = 80;
                SpendStamina(sprintPerSecond * Time.fixedDeltaTime);
                ApplyCorridorStrikeStaminaServer(1);
                ExpectStamina((80 - sprintPerSecond * Time.fixedDeltaTime) * .5f, "sprint before damage");

                stamina.Value = 60;
                recoverAt = 0;
                spentAt = Now - 1;
                sprintIntentUntil = 0;
                FixedUpdate();
                ApplyCorridorStrikeStaminaServer(2);
                ExpectStamina(60 + staminaRecovery * Time.fixedDeltaTime - 30, "recovery before damage");
                FixedUpdate();
                ExpectStamina(60 + staminaRecovery * Time.fixedDeltaTime - 30, "damage postpones same-tick recovery");
                Debug.Log("TRAP05 STAMINA PASS live server pool boundaries 100/80/60/30/18/0, sprint and recovery ordering");
            }
            finally
            {
                stamina.Value = prior;
                (recoverAt, spentAt, sprintIntentUntil, sprintUntil.Value, hitReactAt.Value) = clocks;
            }
        }

        void ExpectStamina(float expected, string label)
        {
            if (Mathf.Abs(stamina.Value - expected) > .001f)
                throw new InvalidOperationException($"TRAP05 stamina {label} expected {expected} got {stamina.Value}");
        }
    }
}
#endif
