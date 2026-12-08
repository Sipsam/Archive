using System;
using TwinEdge.Gameplay;
using Unity.Netcode;
using UnityEngine;
using NetworkManagerType = Unity.Netcode.NetworkManager;

public sealed partial class GameStateManager
{
    sealed class DeveloperPeer
    {
        internal NetworkObject Player;
        internal uint LastRevision;
        internal double LastRequest;
        internal double Tokens = 8;

        internal bool TakeRequest()
        {
            double now = Time.realtimeSinceStartupAsDouble;
            Tokens = Math.Min(8, Tokens + (now - LastRequest) * 4);
            LastRequest = now;
            if (Tokens < 1) return false;
            Tokens--;
            return true;
        }
    }

    readonly DeveloperPeer[] developerPeers = { new(), new() };
    readonly GameplayCharacter[] developerTargets = new GameplayCharacter[2];
    readonly Pose[] developerDestinations = new Pose[2];
    readonly NetworkVariable<uint> hostDeveloperGrant = new();
    readonly NetworkVariable<uint> guestDeveloperGrant = new();
    readonly NetworkVariable<bool> developerCommandsUsed = new();
    readonly NetworkVariable<bool> developerHold = new();
    readonly NetworkVariable<byte> developerDensity = new(100);
    uint nextDeveloperGrant;
    V3DeveloperStations developerStations;
    internal bool ExecutingDeveloperCommand { get; private set; }

    internal bool DeveloperEnabled => IsSpawned && (hostDeveloperGrant.Value != 0 || guestDeveloperGrant.Value != 0);
    internal bool DeveloperCommandsUsed => IsSpawned && developerCommandsUsed.Value;
    internal bool DeveloperHoldAdmissions => developerHold.Value;
    internal byte DeveloperDensityPercent => developerDensity.Value;
    internal uint DeveloperGrant(int slot) => IsSpawned ? slot switch
    {
        0 => hostDeveloperGrant.Value,
        1 => guestDeveloperGrant.Value,
        _ => 0
    } : 0;

    internal event Action<uint, V3DeveloperResult> DeveloperCommandCompleted;

    void InitializeDeveloperPermissions()
    {
        nextDeveloperGrant = 0;
        developerStations = null;
        ResetDeveloperPermissions();
        developerCommandsUsed.Value = false;
    }

    void ResetDeveloperPermissions()
    {
        if (DeveloperEnabled) ClearDeveloperEffects();
        hostDeveloperGrant.Value = guestDeveloperGrant.Value = 0;
        foreach (var peer in developerPeers)
        {
            peer.Player = null;
            peer.LastRevision = 0;
        }
    }

    void ClearDeveloperEffects()
    {
        foreach (var client in NetworkManager.ConnectedClientsList)
            client.PlayerObject?.GetComponent<GameplayCharacter>()?.ClearDeveloperPlayerRules();
        V3GameplayBootstrap.Current?.Corridor?.ClearDeveloperSchedule();
        SetDeveloperScheduleState(false, 100);
    }

    internal void SetDeveloperScheduleState(bool hold, byte density)
    {
        developerHold.Value = hold;
        developerDensity.Value = density;
    }

    internal bool CanOfferDeveloperGrant(GameplayCharacter player) =>
        IsHost && IsSpawned && foundationMode && Phase != FoundationPhase.Finished && player &&
        TryGetDeveloperSlot(player.OwnerClientId, out var current, out int slot) && current == player &&
        (slot == 0 ? player.OwnerClientId == NetworkManagerType.ServerClientId :
            player.OwnerClientId != NetworkManagerType.ServerClientId) &&
        NetworkManager.GetComponent<NetworkSpawnCoordinator>().RequestsDeveloperAccess(player.OwnerClientId);

    // Entry point for the local Host's room controls. There is no remote consent RPC.
    internal bool SetDeveloperConsent(GameplayCharacter player, bool allow)
    {
        if (!CanOfferDeveloperGrant(player) || NetworkManager.ShutdownInProgress ||
            NetworkManager.GetComponent<MultiplayerSessionManager>().IsClosingRoom) return false;

        int slot = player.LobbySlot;
        var grant = slot == 0 ? hostDeveloperGrant : guestDeveloperGrant;
        if ((grant.Value != 0) == allow) return false;
        var peer = developerPeers[slot];
        peer.Player = allow ? player.NetworkObject : null;
        peer.LastRevision = 0;
        grant.Value = allow ? ++nextDeveloperGrant : 0;
        if (!allow) ClearDeveloperEffects();
        Debug.Log($"V3_DEVELOPER_CONSENT match={MatchIdentity} slot={slot} granted={allow}");
        return true;
    }

    bool TryGetDeveloperSlot(ulong id, out GameplayCharacter player, out int slot)
    {
        player = null;
        slot = -1;
        return NetworkManager.GetComponent<NetworkSpawnCoordinator>().TryGetSlot(id, out slot) &&
            slot is 0 or 1 && IsConnectedSlot(id, slot) &&
            NetworkManager.ConnectedClients[id].PlayerObject.TryGetComponent(out player) &&
            player.OwnerClientId == id && player.LobbySlot == slot;
    }

    [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Everyone)]
    internal void RequestDeveloperCommandRpc(ulong match, uint grant, uint revision, uint action,
        V3DeveloperCommand command, int target, int argument, int detail, RpcParams rpc = default)
    {
        if (!IsServer || !IsSpawned) return;
        ulong sender = rpc.Receive.SenderClientId;
        if (!NetworkManager.ConnectedClients.ContainsKey(sender)) return;
        var result = AuthorizeDeveloperCommand(sender, match, grant, revision, action, out int slot);
        if (result == V3DeveloperResult.Applied)
        {
            ExecutingDeveloperCommand = true;
            try
            {
                result = ExecuteDeveloperCommand(sender, command, target, argument, detail);
                if (result == V3DeveloperResult.Applied)
                {
                    developerCommandsUsed.Value = true;
                    V3DeveloperSession.Audit(this, command, slot);
                }
            }
            finally
            {
                ExecutingDeveloperCommand = false;
            }
        }
        DeveloperCommandResultRpc(revision, result, RpcTarget.Single(sender, RpcTargetUse.Temp));
    }

    V3DeveloperResult AuthorizeDeveloperCommand(ulong sender, ulong match, uint grant, uint revision, uint action, out int slot)
    {
        if (!TryGetDeveloperSlot(sender, out var player, out slot)) return V3DeveloperResult.Unauthorized;
        var peer = developerPeers[slot];
        if (!peer.TakeRequest()) return V3DeveloperResult.RateLimited;
        if (!foundationMode || NetworkManager.ShutdownInProgress ||
            NetworkManager.GetComponent<MultiplayerSessionManager>().IsClosingRoom ||
            grant == 0 || DeveloperGrant(slot) != grant || peer.Player != player.NetworkObject)
            return V3DeveloperResult.Unauthorized;
        if (match != MatchIdentity || revision <= peer.LastRevision) return V3DeveloperResult.Stale;

        peer.LastRevision = revision;
        if (action != ActionRevision) return V3DeveloperResult.Stale;
        return AcceptsGameplay && V3GameplayBootstrap.Current is { ReadyForNetworkPlay: true } world && world.state == this
            ? V3DeveloperResult.Applied : V3DeveloperResult.Unavailable;
    }

    [Rpc(SendTo.SpecifiedInParams, InvokePermission = RpcInvokePermission.Server)]
    void DeveloperCommandResultRpc(uint revision, V3DeveloperResult result, RpcParams rpc = default) =>
        DeveloperCommandCompleted?.Invoke(revision, result);

    V3DeveloperResult ExecuteDeveloperCommand(ulong sender, V3DeveloperCommand command, int target, int argument, int detail)
    {
        var world = V3GameplayBootstrap.Current;
        developerStations ??= new V3DeveloperStations(world);
        if (target is < 0 or > 2 || !Enum.IsDefined(typeof(V3DeveloperCommand), command) ||
            command == V3DeveloperCommand.Teleport && (uint)argument >= developerStations.All.Count ||
            command == V3DeveloperCommand.GiveGem && target == 2 ||
            command == V3DeveloperCommand.TrapDensity && argument is not (50 or 100 or 150) ||
            command == V3DeveloperCommand.FireTrap && (world.Corridor == null || argument <= 0 ||
                argument > world.Corridor.Layout.tiles.Length ||
                !Enum.IsDefined(typeof(CorridorTrapKind), (CorridorTrapKind)detail)))
            return V3DeveloperResult.Invalid;

        if (command is V3DeveloperCommand.Outbound or V3DeveloperCommand.StageSeal or V3DeveloperCommand.PrepareReturn)
            target = 2;
        int count = SelectDeveloperTargets(sender, target);
        if (count == 0) return V3DeveloperResult.Unavailable;
        bool applied = command switch
        {
            V3DeveloperCommand.Teleport => PlaceDeveloperTargets(world, developerStations.All[argument], count),
            V3DeveloperCommand.Outbound => Phase == FoundationPhase.Outbound &&
                PlaceDeveloperTargets(world, developerStations.All[0], count),
            V3DeveloperCommand.UnlockPuzzle => CastleGameplay.Current.DeveloperUnlockPuzzle(),
            V3DeveloperCommand.StageSeal or V3DeveloperCommand.PrepareReturn => PlaceDeveloperTargets(world,
                new V3DeveloperStations.Station("Altar", slot => UndergroundGameplay.Current.DeveloperPose(true, slot)),
                count, () => UndergroundGameplay.Current.StageDeveloperSeal(command == V3DeveloperCommand.PrepareReturn)),
            V3DeveloperCommand.StartHall => world.Corridor?.StartDeveloperHall() == true,
            V3DeveloperCommand.ResetRiver => RiverGameplay.Current.ResetDeveloperRiver(),
            V3DeveloperCommand.GiveGem => GemOwnership.Current.GiveDeveloperGem(developerTargets[0]),
            V3DeveloperCommand.DropGem => DropDeveloperGem(),
            V3DeveloperCommand.HoldTraps or V3DeveloperCommand.ResumeTraps =>
                world.Corridor?.SetDeveloperSchedule(command == V3DeveloperCommand.HoldTraps, DeveloperDensityPercent) == true,
            V3DeveloperCommand.TrapDensity => world.Corridor?.SetDeveloperSchedule(DeveloperHoldAdmissions, (byte)argument) == true,
            V3DeveloperCommand.FireTrap => world.Corridor?.FireDeveloperTrap((CorridorTrapKind)detail, argument) == true,
            _ => ApplyDeveloperPlayerRules(world, command, count)
        };
        return applied ? V3DeveloperResult.Applied : V3DeveloperResult.Unavailable;
    }

    int SelectDeveloperTargets(ulong sender, int target)
    {
        int count = 0;
        foreach (var client in NetworkManager.ConnectedClientsList)
        {
            if (target != 2 && (target == 0) != (client.ClientId == sender)) continue;
            if (TryGetDeveloperSlot(client.ClientId, out var player, out _)) developerTargets[count++] = player;
        }
        return count == (target == 2 ? 2 : 1) ? count : 0;
    }

    bool PlaceDeveloperTargets(V3GameplayBootstrap world, V3DeveloperStations.Station station, int count, Func<bool> prepare = null)
    {
        if (station.ReturnOnly && Phase != FoundationPhase.Return) return false;
        for (int i = 0; i < count; i++)
            if (!V3DeveloperStations.GroundedPose(developerTargets[i], station.PoseAt(developerTargets[i].LobbySlot),
                    out developerDestinations[i])) return false;
        if (prepare != null && !prepare()) return false;
        for (int i = 0; i < count; i++)
            world.respawns.PlaceDeveloperPlayer(developerTargets[i].GetComponent<PlayerMovement>(), developerDestinations[i]);
        return true;
    }

    bool DropDeveloperGem()
    {
        var gem = GemOwnership.Current;
        return TryGetDeveloperSlot(gem.Owner, out var carrier, out _) &&
            gem.TryDropServer(carrier.OwnerClientId, carrier.transform.position);
    }

    bool ApplyDeveloperPlayerRules(V3GameplayBootstrap world, V3DeveloperCommand command, int count)
    {
        for (int i = 0; i < count; i++)
        {
            var player = developerTargets[i];
            switch (command)
            {
                case V3DeveloperCommand.Respawn:
                    world.respawns.PlaceDeveloperPlayer(player.GetComponent<PlayerMovement>(), null);
                    break;
                case V3DeveloperCommand.RestoreStamina:
                    player.SetDeveloperPlayerRules(restore: true);
                    break;
                case V3DeveloperCommand.UnlimitedStamina:
                    player.SetDeveloperPlayerRules(unlimited: !player.DeveloperUnlimitedStamina);
                    break;
                case V3DeveloperCommand.Invulnerability:
                    player.SetDeveloperPlayerRules(invulnerable: !player.DeveloperInvulnerable);
                    break;
                default:
                    return false;
            }
        }
        return true;
    }
}
