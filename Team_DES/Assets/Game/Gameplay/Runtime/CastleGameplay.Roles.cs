using System;
using TwinEdge.Levels;
using Unity.Netcode;
using UnityEngine;

namespace TwinEdge.Gameplay
{
    internal enum CastleRole : byte { Unassigned, A, B }

    public sealed partial class CastleGameplay
    {
        struct RoleSelection : INetworkSerializable, IEquatable<RoleSelection>
        {
            public CastleRole Role;
            public uint Revision;

            public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
            {
                serializer.SerializeValue(ref Role);
                serializer.SerializeValue(ref Revision);
            }

            public bool Equals(RoleSelection other) => Role == other.Role && Revision == other.Revision;
        }

        struct PuzzleContext : INetworkSerializable, IEquatable<PuzzleContext>
        {
            public ulong Client, Match;
            public uint Action, RoleRevision;
            public int Life, Slot;
            public CastleRole Role;

            public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
            {
                serializer.SerializeValue(ref Client);
                serializer.SerializeValue(ref Match);
                serializer.SerializeValue(ref Action);
                serializer.SerializeValue(ref RoleRevision);
                serializer.SerializeValue(ref Life);
                serializer.SerializeValue(ref Slot);
                serializer.SerializeValue(ref Role);
            }

            public bool Equals(PuzzleContext other) => Client == other.Client && Match == other.Match &&
                Action == other.Action && RoleRevision == other.RoleRevision && Life == other.Life &&
                Slot == other.Slot && Role == other.Role;
        }

        readonly NetworkVariable<bool> rolesLocked = new();
        NetworkList<RoleSelection> selections;
        readonly FortressRoomV3[,] puzzleRooms = new FortressRoomV3[Stages, 2];

        PuzzleContext hintContext, numberContext, keypadContext;
        int hintStage = -1, hintCode, localNumber = -1;

        internal bool RolesLocked => IsSpawned && rolesLocked.Value;
        internal bool IsKeypadOpen => IsLocalContext(keypadContext);
        internal CastleRole RoleForSlot(int slot) => Selection(slot).Role;
        internal static int RoleIndex(CastleRole role) => (int)role - 1;
        internal static CastleRole RoleForLane(int lane) => (CastleRole)(lane + 1);

        RoleSelection Selection(int slot) => IsSpawned && (uint)slot < selections.Count ? selections[slot] : default;

        void SetRole(int slot, CastleRole role)
        {
            var selection = selections[slot];
            if (selection.Role == role) return;
            selection.Role = role;
            selection.Revision++;
            selections[slot] = selection;
        }

        bool TryCurrentCharacter(ulong client, int slot, out GameplayCharacter character)
        {
            character = null;
            return (uint)slot < 2 && spawns.TryGetSlot(client, out int approved) && approved == slot &&
                NetworkManager.ConnectedClients.TryGetValue(client, out var peer) &&
                peer.PlayerObject is { IsSpawned: true } player && player.OwnerClientId == client &&
                player.TryGetComponent(out character) && character.LobbySlot == slot;
        }

        bool RoomContains(Vector3 position, int index, CastleRole role)
        {
            var room = puzzleRooms[index, RoleIndex(role)];
            Vector3 local = position - config.origin;
            return local.y >= -.25f && local.y < room.height &&
                room.plan.Contains(new Vector2(local.x, local.z));
        }

        CastleRole EntryRoom(Vector3 position)
        {
            if (RoomContains(position, 0, CastleRole.A)) return CastleRole.A;
            return RoomContains(position, 0, CastleRole.B) ? CastleRole.B : CastleRole.Unassigned;
        }

        CastleRole CurrentRoomForSlot(ulong client, int slot)
        {
            return TryCurrentCharacter(client, slot, out var character) && !character.BlocksServerInteraction
                ? EntryRoom(character.transform.position) : CastleRole.Unassigned;
        }

        void UpdateRoleSelections()
        {
            if (Stage != 0 || !game.AcceptsGameplay || game.Phase != FoundationPhase.Outbound) return;

            CastleRole room0 = CurrentRoomForSlot(clientSlot0.Value, 0);
            CastleRole room1 = CurrentRoomForSlot(clientSlot1.Value, 1);

            // Release both departures first. Existing occupants keep priority, and same-update
            // arrivals at a vacant room are considered in approved participant-slot order.
            if (!rolesLocked.Value)
            {
                if (RoleForSlot(0) != room0) SetRole(0, CastleRole.Unassigned);
                if (RoleForSlot(1) != room1) SetRole(1, CastleRole.Unassigned);
            }
            TryClaimRole(0, room0);
            TryClaimRole(1, room1);
        }

        void TryClaimRole(int slot, CastleRole room)
        {
            if (room != CastleRole.Unassigned && RoleForSlot(slot) == CastleRole.Unassigned && RoleForSlot(1 - slot) != room)
                SetRole(slot, room);
        }

        bool TryLocalCharacter(out GameplayCharacter character, out int slot)
        {
            character = null;
            slot = -1;
            if (!IsSpawned || NetworkManager.LocalClient?.PlayerObject is not { IsSpawned: true, IsOwner: true } player ||
                !player.TryGetComponent(out character)) return false;
            slot = ParticipantSlot(player.OwnerClientId);
            return slot >= 0 && slot == character.LobbySlot;
        }

        PuzzleContext PrivateContext(GameplayCharacter character, int slot)
        {
            var selection = Selection(slot);
            return new PuzzleContext
            {
                Client = character.OwnerClientId,
                Match = game.MatchIdentity,
                Action = game.ActionRevision,
                Slot = slot,
                Life = character.RespawnCount.Value,
                Role = selection.Role,
                RoleRevision = selection.Revision
            };
        }

        bool IsLocalContext(PuzzleContext context) => context.Role != CastleRole.Unassigned && game.AcceptsAction(context.Action) &&
            TryLocalCharacter(out var character, out int slot) && PrivateContext(character, slot).Equals(context);

        int PrivateNumber => IsLocalContext(numberContext) ? localNumber : -1;
        int PrivateHint(int index) => Stage == index && hintStage == index && IsLocalContext(hintContext) ? hintCode : 0;

        void ClearLocalPrivateState()
        {
            hintContext = numberContext = keypadContext = default;
            hintStage = localNumber = -1;
        }

        internal void CloseLocalKeypad() => keypadContext = default;

        [Rpc(SendTo.SpecifiedInParams, InvokePermission = RpcInvokePermission.Server)]
        void ShowHintRpc(PuzzleContext context, int index, int code, RpcParams rpc = default)
        {
            if (!IsLocalContext(context) || Stage != index) return;
            hintContext = context;
            hintStage = index;
            hintCode = code;
        }

        [Rpc(SendTo.SpecifiedInParams, InvokePermission = RpcInvokePermission.Server)]
        void ShowNumberRpc(PuzzleContext context, int number, RpcParams rpc = default)
        {
            if (!IsLocalContext(context)) return;
            numberContext = context;
            localNumber = number;
        }

        [Rpc(SendTo.SpecifiedInParams, InvokePermission = RpcInvokePermission.Server)]
        void OpenKeypadRpc(PuzzleContext context, RpcParams rpc = default)
        {
            if (IsLocalContext(context)) keypadContext = context;
        }
    }
}
