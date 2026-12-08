#if UNITY_EDITOR || DEVELOPMENT_BUILD
using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using TwinEdge.Gameplay;
using TwinEdge.Levels;
using TwinEdge.Presentation;
using UnityEngine;
using UnityEngine.InputSystem;
using static TwinEdge.Levels.TrapCorridorLayoutV3;

public sealed partial class V3GameplaySmoke
{
    const ulong CorridorMatch = 31;
    const uint CorridorEpoch = 1;
    const uint CorridorRevision = 1;
    bool CorridorPictures => Environment.GetCommandLineArgs().Contains("-v3CorridorScreenshots");

    IEnumerator RunCorridorMechanics(GameStateManager game, GameplayCharacter remote)
    {
        var layout = FindFirstObjectByType<TrapCorridorLayoutV3>();
        var asset = Resources.FindObjectsOfTypeAll<CorridorTrapAssets>().SingleOrDefault();
        Check(layout && asset && layout.commissioningSeals.All(seal => seal.enabled) &&
              CastleGameplay.Current.IsReady && game.Phase == FoundationPhase.Outbound,
            "TRAP03 isolated layout, preloaded Development palette, closed seals and existing Castle logic");
        var own = player.GetComponent<GameplayCharacter>();
        var clear = layout.tiles[TileId(3, 5) - 1];
        var arrow = layout.tiles[TileId(3, 1) - 1];
        using var presentation = new CorridorTrapPresentation(layout.transform, asset);
        yield return CorridorJumpInputs(layout, own, clear);
        yield return CorridorTraversalInputs(layout, own);
        yield return CorridorArrowPeers(layout, presentation, own, remote, arrow);
        yield return CorridorShockPeers(layout, presentation, own, remote, clear, Vector3.right, clear.worldCenter, "straight");
        yield return CorridorShockPeers(layout, presentation, own, remote, clear, new Vector3(1, 0, 1), clear.worldCenter, "diagonal");
        yield return CorridorShockPeers(layout, presentation, own, remote, arrow, Vector3.left, arrow.worldCenter, "wall");
        var pier = layout.tiles[TileId(2, 2) - 1];
        yield return CorridorShockPeers(layout, presentation, own, remote, pier, Vector3.right,
            new Vector3(pier.worldCenter.x - 1.5f, pier.worldCenter.y, pier.obstacle.bounds.center.z), "pier");
        yield return CorridorShockPeers(layout, presentation, own, remote, clear, Vector3.right, clear.worldCenter, "pit");
        if (CorridorPictures) yield return CaptureCorridorViews(layout, presentation);
        Check(layout.tiles.All(tile => tile.floorSupport.enabled && tile.floorRenderer.enabled),
            "TRAP03 cleanup restored all saved supports on both peers");
        File.WriteAllText(ControlPath("pass", host),
            "PASS TRAP03: live jump input, server arrow sweep, remote-owner shock and fixture-delivered collapse support. Production corridor state sync is outside this case.");
        yield return Until(() => File.Exists(ControlPath("pass", !host)), "TRAP03 both peers reached acceptance", 30);
    }

    IEnumerator CorridorTraversalInputs(TrapCorridorLayoutV3 layout, GameplayCharacter own)
    {
        int row = host ? 3 : 8;
        var tile = layout.tiles[TileId(row, 5) - 1];
        var arrowTile = layout.tiles[TileId(row, 1) - 1];
        var camera = Camera.main.GetComponent<ThirdPersonCamera>();
        camera.FaceInitialSpawn(Quaternion.LookRotation(Vector3.forward));
        var probe = player.GetComponent<CharacterController>();
        var sample = new CorridorTrapTarget[1];

        using (var mechanics = new CorridorTrapMechanics(layout, true, CorridorMatch, CorridorEpoch))
        {
            var arrow = CorridorActivation(CorridorTrapKind.Arrow, arrowTile, 0);
            Check(mechanics.TryActivate(arrow), "TRAP03 strafe arrow setup");
            Vector3 start = arrowTile.arrowAnchor + Vector3.right * 13 - Vector3.up * 1.15f;
            Teleport(start);
            yield return Until(() => player.IsGrounded, "TRAP03 arrow side-stepping capsule grounded");
            bool firstHit = false;
            mechanics.ProjectileChanged += edge => firstHit |= edge.Shot == 0 && edge.EndReason == CorridorProjectileEnd.Player;
            double begin = Time.timeAsDouble;
            Vector3 previous = CorridorCenter(probe);
            SetControlKeys(Key.W);
            while (Time.timeAsDouble - begin < .74)
            {
                SampleCorridorTarget(sample, own, probe, ref previous);
                mechanics.Tick(arrow.ActiveStart + Time.timeAsDouble - begin, sample);
                yield return null;
            }
            SetControlKeys();
            Check(!firstHit && player.transform.position.z - start.z > .7f, "TRAP03 moved sideways out of the center arrow path");
        }

        using (var mechanics = new CorridorTrapMechanics(layout, true, CorridorMatch, CorridorEpoch))
        {
            var blade = CorridorActivation(CorridorTrapKind.Blade, tile, 0);
            Check(mechanics.TryActivate(blade), "TRAP03 blade traverse setup");
            Vector3 start = tile.worldCenter + new Vector3(1.95f, 0, -.3f);
            Teleport(start);
            yield return Until(() => player.IsGrounded, "TRAP03 blade horizontal traverse grounded");
            bool contact = false;
            mechanics.Detected += _ => contact = true;
            double begin = Time.timeAsDouble;
            Vector3 previous = CorridorCenter(probe);
            SetControlKeys(Key.W);
            while (Time.timeAsDouble - begin < .22)
            {
                SampleCorridorTarget(sample, own, probe, ref previous);
                mechanics.Tick(blade.ActiveStart + Time.timeAsDouble - begin, sample);
                yield return null;
            }
            SetControlKeys();
            Check(!contact && player.IsGrounded && player.transform.position.z - start.z > .40f,
                "TRAP03 actual horizontal input through the gap between blades");
        }

        camera.FaceInitialSpawn(Quaternion.LookRotation(Vector3.right));
        foreach (bool sprint in new[] { false, true })
        {
            using var mechanics = new CorridorTrapMechanics(layout, true, CorridorMatch, CorridorEpoch);
            var collapse = CorridorActivation(CorridorTrapKind.Collapse, tile, 0);
            Check(mechanics.TryActivate(collapse), "TRAP03 staged collapse jump");
            Vector3 start = tile.worldCenter - Vector3.right * 4.35f;
            Teleport(start);
            yield return Until(() => player.IsGrounded, "TRAP03 approach support is grounded");
            bool fall = false;
            mechanics.Detected += hit => fall |= hit.EventKind == CorridorTrapEventKind.FallRecovery;
            mechanics.Tick(collapse.ActiveStart, Array.Empty<CorridorTrapTarget>());
            double begin = Time.timeAsDouble;
            Vector3 previous = CorridorCenter(probe);
            SetControlKeys(sprint ? new[] { Key.W, Key.LeftShift } : new[] { Key.W });
            yield return Until(() => player.transform.position.x >= tile.worldCenter.x - 2.81f,
                "TRAP03 reached collapse approach edge from real input", 2);
            Check(player.IsGrounded && (!sprint || own.SprintAllowed), "TRAP03 held before jumping from remaining support");
            SetControlKeys(sprint ? new[] { Key.W, Key.LeftShift, Key.Space } : new[] { Key.W, Key.Space });
            yield return null;
            SetControlKeys(sprint ? new[] { Key.W, Key.LeftShift } : new[] { Key.W });
            float peak = 0;
            while (Time.timeAsDouble - begin < 1.7 && !fall &&
                   !(player.IsGrounded && player.transform.position.x > tile.worldCenter.x + 2.58f))
            {
                peak = Mathf.Max(peak, player.transform.position.y - start.y);
                SampleCorridorTarget(sample, own, probe, ref previous);
                mechanics.Tick(collapse.ActiveStart + Time.timeAsDouble - begin, sample);
                yield return null;
            }
            SetControlKeys();
            Check(peak > 1.2f && (sprint ? !fall && player.IsGrounded &&
                player.transform.position.x > tile.worldCenter.x + 2.58f && player.transform.position.y > 57.9f : fall),
                $"TRAP03 collapse jump sprint={sprint} apex={peak:F3}m fall={fall} feet={player.transform.position:F3}");
            // Test-side recovery places the probe clear before its support is restored.
            Teleport(start);
        }
        yield return ControlBarrier("corridor-traverse");
    }

    IEnumerator CaptureCorridorViews(TrapCorridorLayoutV3 layout, CorridorTrapPresentation presentation)
    {
        var camera = Camera.main.GetComponent<ThirdPersonCamera>();
        string view = host ? "third-person" : "first-person";
        int effects = LocalPresentationSettings.EffectPercent;
        if (!host) LocalPresentationSettings.EffectPercent = 0;
        try
        {
            foreach (var kind in new[] { CorridorTrapKind.Spike, CorridorTrapKind.Flame, CorridorTrapKind.Arrow,
                         CorridorTrapKind.Falling, CorridorTrapKind.Collapse, CorridorTrapKind.Shock, CorridorTrapKind.Blade })
            {
                var tile = kind switch
                {
                    CorridorTrapKind.Arrow => layout.tiles[TileId(host ? 3 : 8, 1) - 1],
                    CorridorTrapKind.Blade => layout.tiles[TileId(host ? 4 : 9, host ? 4 : 6) - 1],
                    _ => layout.tiles[TileId(3, host ? 7 : 4) - 1]
                };
                var eye = tile.worldCenter + Vector3.forward * (host ? 3.9f : 4.8f);
                if (kind == CorridorTrapKind.Arrow)
                    eye = tile.worldCenter + Vector3.right * (host ? 5.1f : 3.9f);
                if (kind == CorridorTrapKind.Collapse) eye.z -= .7f;
                if (kind == CorridorTrapKind.Flame && !host) eye.z += 1.45f;
                Teleport(eye);
                camera.FaceInitialSpawn(Quaternion.LookRotation(kind == CorridorTrapKind.Arrow ? Vector3.left : Vector3.back));
                yield return Until(() => player.IsGrounded && camera.ShowsFirstPerson != host,
                    $"TRAP03 {view} view grounded for {kind}");
                yield return new WaitForSeconds(.14f);
                using var mechanics = new CorridorTrapMechanics(layout, true, CorridorMatch, CorridorEpoch, presentation);
                var activation = CorridorActivation(kind, tile, 0);
                Check(mechanics.TryActivate(activation), $"TRAP03 {view} capture {kind}");
                var empty = Array.Empty<CorridorTrapTarget>();
                mechanics.Tick(activation.WarningStart, empty);
                mechanics.Tick(activation.ActiveStart * (kind == CorridorTrapKind.Spike ? .90 : .60), empty);
                yield return null;
                if (kind == CorridorTrapKind.Arrow)
                {
                    PoleRuntimeCapture.SaveOwnerView(ControlPath("corridor-arrow-warning", host, "png"));
                    continue;
                }
                PoleRuntimeCapture.SaveOwnerView(ControlPath($"corridor-{kind}-warning-{view}", host, "png"));
                mechanics.Tick(activation.ActiveStart + (kind == CorridorTrapKind.Falling ? .023 : .24), empty);
                yield return null;
                PoleRuntimeCapture.SaveOwnerView(ControlPath($"corridor-{kind}-active-{view}", host, "png"));
            }
        }
        finally { LocalPresentationSettings.EffectPercent = effects; }
        Check(FindObjectsByType<Camera>(FindObjectsSortMode.None).Count(c => c.enabled) == 1 &&
              FindObjectsByType<AudioListener>(FindObjectsSortMode.None).Count(l => l.enabled) == 1,
            "TRAP03 single actual gameplay camera/listener after mechanic captures");
    }

    IEnumerator CorridorJumpInputs(TrapCorridorLayoutV3 layout, GameplayCharacter own, Tile tile)
    {
        var probe = player.GetComponent<CharacterController>();
        foreach (var kind in new[] { CorridorTrapKind.Spike, CorridorTrapKind.Flame, CorridorTrapKind.Falling, CorridorTrapKind.Blade })
        {
            using var mechanics = new CorridorTrapMechanics(layout, true, CorridorMatch, CorridorEpoch);
            var activation = CorridorActivation(kind, tile, 0);
            Check(mechanics.TryActivate(activation), $"TRAP03 activate actual jump sample {kind}");
            // Offset the peers longitudinally within the attack on the shared floor.
            Vector3 origin = tile.worldCenter + Vector3.forward * (host ? -.57f : .57f);
            if (kind == CorridorTrapKind.Blade)
                origin = tile.worldCenter + Vector3.forward * (host ? -.48f : .48f);
            Teleport(origin);
            yield return Until(() => player.IsGrounded, $"TRAP03 jump grounded {kind}");
            yield return new WaitForSeconds(.18f);
            Vector3 previous = CorridorCenter(probe);
            var sample = new CorridorTrapTarget[1];
            sample[0] = new CorridorTrapTarget(own.LobbySlot, own.OwnerLife, probe, previous);
            var contact = false;
            mechanics.Detected += result => contact = true;
            mechanics.Tick(activation.ActiveStart - .01, sample);
            Check(!contact, $"TRAP03 {kind} warning during jump setup");
            mechanics.Tick(activation.ActiveStart, sample);
            Check(contact, $"TRAP03 {kind} grounded actual controller");
            float start = Time.time;
            float peak = 0;
            int upper = 0, upperHits = 0, lowAirHits = 0, descendingHits = 0;
            SetControlKeys(Key.Space);
            yield return null;
            SetControlKeys();
            while (Time.time - start < .78f)
            {
                float rise = player.transform.position.y - origin.y;
                bool descent = rise < peak - .08f;
                peak = Mathf.Max(peak, rise);
                contact = false;
                sample[0] = new CorridorTrapTarget(own.LobbySlot, own.OwnerLife, probe, previous);
                mechanics.Tick(activation.ActiveStart + Time.time - start, sample);
                previous = sample[0].Center;
                if (rise > 1.06f && Time.time - start < .48f)
                {
                    upper++;
                    if (contact) upperHits++;
                }
                if (rise > .12f && rise < .5f && contact)
                {
                    if (descent) descendingHits++;
                    else lowAirHits++;
                }
                yield return null;
            }
            bool highEscape = kind is CorridorTrapKind.Spike or CorridorTrapKind.Blade;
            Check(peak > 1.26f && peak < 1.61f && upper >= 2 && lowAirHits > 0 &&
                (highEscape ? upperHits == 0 && descendingHits > 0 : upperHits == upper),
                $"TRAP03 {kind} actual jump peak={peak:F3}m, high contacts={upperHits}/{upper}, low={lowAirHits}, descent={descendingHits}");
            yield return ControlBarrier("corridor-jump-" + kind);
        }
    }

    IEnumerator CorridorArrowPeers(TrapCorridorLayoutV3 layout, CorridorTrapPresentation presentation,
        GameplayCharacter own, GameplayCharacter remote, Tile tile)
    {
        Vector3 feet = tile.worldCenter;
        feet.x = tile.arrowAnchor.x + (host ? 12.5f : 7.5f);
        if (host) feet.z += 3;
        var camera = Camera.main.GetComponent<ThirdPersonCamera>();
        Teleport(feet);
        camera.FaceInitialSpawn(Quaternion.LookRotation(Vector3.left));
        if (host) LocalPresentationSettings.PrefersFirstPerson = false;
        if (!host && !camera.ShowsFirstPerson)
        {
            SetControlKeys(Key.V);
            yield return null;
            SetControlKeys();
        }
        yield return Until(() => camera.ShowsFirstPerson != host, "TRAP03 real first/third person camera mode");
        yield return ControlBarrier("corridor-arrow-stations");
        if (host)
        {
            Vector3 target = tile.worldCenter;
            target.x = tile.arrowAnchor.x + 7.5f;
            yield return Until(() => Vector3.Distance(remote.transform.position, target) < .18f,
                "TRAP03 server has the remote arrow-station capsule");
        }
        string schedule = CorridorSchedule("arrow");
        yield return Until(() => File.Exists(schedule), "TRAP03 arrow server-time fixture edge");
        var activation = CorridorActivation(CorridorTrapKind.Arrow, tile, ReadCorridorTime(schedule));
        using var mechanics = new CorridorTrapMechanics(layout, host, CorridorMatch, CorridorEpoch, presentation);
        Check(mechanics.TryActivate(activation), "TRAP03 peer arrow activation");
        int contacts = 0;
        CorridorProjectile approved = default;
        mechanics.Detected += contact =>
        {
            Check(host && contact.Slot == remote.LobbySlot && contact.Life == remote.RespawnCount.Value &&
                contact.ProjectileId > 0, "TRAP03 server arrow contact identity");
            contacts++;
        };
        mechanics.ProjectileChanged += edge =>
        {
            if (edge.EndReason == CorridorProjectileEnd.Player && edge.Shot == 0) approved = edge;
        };
        var sample = new CorridorTrapTarget[1];
        var probe = (host ? remote : own).GetComponent<CharacterController>();
        Vector3 previous = CorridorCenter(probe);
        double now;
        do
        {
            now = manager.ServerTime.Time;
            SampleCorridorTarget(sample, host ? remote : own, probe, ref previous);
            mechanics.Tick(now, sample);
            yield return null;
        }
        while (now < activation.ActiveEnd + .6);
        if (host)
            Check(contacts > 0 && approved.ApprovedImpact.HasValue && Mathf.Abs(approved.Position.x - feet.x + 5) < .60f &&
                !mechanics.TryGetProjectile(approved.Id, out _),
                $"TRAP03 remote capsule approved impact x={approved.Position.x:F3}, contacts={contacts}");
        else Check(contacts == 0 && approved.EndReason == CorridorProjectileEnd.Flying,
            "TRAP03 replica draws seeded flight and never approves damage");
        yield return ControlBarrier("corridor-arrow-complete");
    }

    IEnumerator CorridorShockPeers(TrapCorridorLayoutV3 layout, CorridorTrapPresentation presentation,
        GameplayCharacter own, GameplayCharacter remote, Tile tile, Vector3 direction, Vector3 feet, string label)
    {
        bool pit = label == "pit";
        bool blocked = label is "wall" or "pier";
        var opening = layout.tiles[tile.id];
        var hostFeet = layout.tiles[TileId(1, 6) - 1].worldCenter;
        Teleport(host ? hostFeet : feet);
        Camera.main.GetComponent<ThirdPersonCamera>().FaceInitialSpawn(Quaternion.LookRotation(Vector3.back));
        yield return Until(() => player.IsGrounded, $"TRAP03 shock {label} fixture grounded");
        yield return ControlBarrier("corridor-shock-stations-" + label);
        string schedule = CorridorSchedule(label);
        yield return Until(() => File.Exists(schedule), $"TRAP03 shock {label} server-time edge");
        double time = ReadCorridorTime(schedule);
        var activation = CorridorActivation(CorridorTrapKind.Shock, tile, time + (pit ? .35 : 0), direction);
        var collapse = CorridorActivation(CorridorTrapKind.Collapse, opening, time);
        using var mechanics = new CorridorTrapMechanics(layout, host, CorridorMatch, CorridorEpoch, presentation);
        if (pit) Check(mechanics.TryActivate(collapse), "TRAP03 activate collapse beside shock");
        Check(mechanics.TryActivate(activation), $"TRAP03 activate shock {label}");
        var sample = new CorridorTrapTarget[1];
        var probe = (host ? remote : own).GetComponent<CharacterController>();
        Vector3 previous = CorridorCenter(probe);
        int approved = 0, fall = 0;
        bool sawOpen = false, sawMotion = false, motionEnded = false, requestedRecovery = false, restored = false;
        float stamina = own.StaminaFraction;
        int life = own.RespawnCount.Value;
        Vector3 motionEnd = feet;
        string recovery = ControlPath("corridor-pit-recovery", true);
        string restore = ControlPath("corridor-pit-restore", true);
        mechanics.Detected += hit =>
        {
            if (hit.EventKind == CorridorTrapEventKind.Shock)
            {
                if (remote.TryApplyCorridorShockServer(hit)) approved++;
            }
            else if (hit.EventKind == CorridorTrapEventKind.FallRecovery)
            {
                fall++;
            }
        };
        double end = pit ? collapse.RestEnd + .2 : activation.ActiveEnd + .45;
        while (manager.ServerTime.Time < end)
        {
            double now = manager.ServerTime.Time;
            SampleCorridorTarget(sample, host ? remote : own, probe, ref previous);
            mechanics.Tick(now, sample);
            if (!host)
            {
                if (own.BlocksContestImpulse && !motionEnded)
                {
                    sawMotion = true;
                    motionEnd = player.transform.position;
                    if (!pit) SetControlKeys(Key.W);
                }
                else if (sawMotion && !motionEnded)
                {
                    motionEnded = true;
                    motionEnd = player.transform.position;
                    if (!pit) SetControlKeys(Key.W);
                }
            }
            if (pit)
            {
                if (!opening.floorSupport.enabled && !sawOpen)
                {
                    Check(!opening.floorRenderer.enabled && tile.floorSupport.enabled, "TRAP03 open edge agrees with renderer and adjacent support");
                    sawOpen = true;
                }
                if (host && fall > 0 && now > collapse.ActiveEnd + .12 && !requestedRecovery)
                {
                    Check(!opening.floorSupport.enabled && remote.transform.position.y < opening.worldCenter.y - .6f,
                        "TRAP03 host defers restore while remote occupies pit");
                    File.WriteAllText(recovery, "recover");
                    requestedRecovery = true;
                }
                if (!host && !requestedRecovery && File.Exists(recovery))
                {
                    Check(player.transform.position.y < 49.2f && !opening.floorSupport.enabled,
                        "TRAP03 owner fell through real support into pit");
                    Teleport(feet);
                    requestedRecovery = true;
                }
                if (host && requestedRecovery && opening.floorSupport.enabled && !restored)
                {
                    File.WriteAllText(restore, "restored");
                    restored = true;
                }
                if (!host && !restored && File.Exists(restore))
                {
                    restored = mechanics.ConfirmReplicaRestoration(opening.id, CorridorRevision);
                }
            }
            yield return null;
        }
        SetControlKeys();
        if (host)
            Check(approved == 1 && (!pit || fall == 1), $"TRAP03 one server-approved owner RPC {label}, fall={fall}");
        else
        {
            Vector3 planar = Vector3.ProjectOnPlane(motionEnd - feet, Vector3.up);
            float budget = direction.magnitude * 5;
            float along = Vector3.Dot(planar, direction.normalized);
            Check(sawMotion && motionEnded && own.RespawnCount.Value == life && Mathf.Abs(own.StaminaFraction - stamina) < .015f &&
                (blocked ? along > 1 && along < budget - .7f : along > budget - .28f && along < budget + .18f) &&
                Vector3.ProjectOnPlane(planar, direction.normalized).magnitude < .20f,
                $"TRAP03 owner {label} displacement={planar:F3}, along={along:F3}/{budget:F3}, same life and stamina");
            if (!pit)
                Check(player.transform.position.z < motionEnd.z - .15f, $"TRAP03 movement resumes after {label} shock");
        }
        if (pit)
            Check(sawOpen && requestedRecovery && restored && opening.floorSupport.enabled && opening.floorRenderer.enabled,
                "TRAP03 synchronized fixture edge and safe restoration on each peer");
        yield return ControlBarrier("corridor-shock-complete-" + label);
    }

    string CorridorSchedule(string id)
    {
        string path = ControlPath("corridor-clock-" + id, true);
        if (host)
        {
            File.WriteAllText(path + ".tmp", (manager.ServerTime.Time + 1.25).ToString("R", CultureInfo.InvariantCulture));
            File.Move(path + ".tmp", path);
        }
        return path;
    }

    static double ReadCorridorTime(string path) => double.Parse(File.ReadAllText(path), CultureInfo.InvariantCulture);

    static CorridorTrapActivation CorridorActivation(CorridorTrapKind kind, Tile tile, double start, Vector3 shock = default)
    {
        uint seed = 0;
        while (true)
        {
            var activation = new CorridorTrapActivation(kind, tile, CorridorMatch, CorridorEpoch, CorridorRevision, start, seed++);
            if (shock == Vector3.zero || activation.ShockDirection == shock) return activation;
        }
    }

    static Vector3 CorridorCenter(CharacterController probe) => probe.transform.TransformPoint(probe.center);

    static void SampleCorridorTarget(CorridorTrapTarget[] sample, GameplayCharacter owner,
        CharacterController probe, ref Vector3 previous)
    {
        var current = CorridorCenter(probe);
        if ((current - previous).sqrMagnitude > 64) previous = current;
        sample[0] = new CorridorTrapTarget(owner.LobbySlot, owner.RespawnCount.Value, probe, previous);
        previous = current;
    }
}
#endif
