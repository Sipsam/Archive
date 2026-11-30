using System;
using UnityEngine;

namespace TwinEdge.Gameplay
{
    internal enum V3DeveloperCommand : byte
    {
        Teleport, Outbound, UnlockPuzzle, StageSeal, PrepareReturn, StartHall, ResetRiver,
        GiveGem, DropGem, Respawn, RestoreStamina, UnlimitedStamina, Invulnerability,
        HoldTraps, ResumeTraps, TrapDensity, FireTrap
    }

    internal enum V3DeveloperResult : byte
    {
        Applied, Unauthorized, Stale, RateLimited, Invalid, Unavailable
    }

    internal static class V3DeveloperSession
    {
        // Bump when the production V3 wire schema changes. Both Player editions use it.
        internal const ushort GameProtocol = 2;

        internal const bool OffersTools =
#if UNITY_EDITOR || DEVELOPMENT_BUILD
            true;
#else
            false;
#endif

        internal static byte[] Encode(string nickname)
        {
            var name = PlayerNickname.Encode(nickname);
            var payload = new byte[name.Length + 1];
            payload[0] = OffersTools ? (byte)1 : (byte)0;
            name.CopyTo(payload, 1);
            return payload;
        }

        internal static bool TryDecode(byte[] payload, out string nickname, out bool requestsAccess)
        {
            nickname = null;
            requestsAccess = false;
            if (payload == null || payload.Length is < 2 or > 65 || payload[0] > 1) return false;
            requestsAccess = payload[0] == 1;
            return PlayerNickname.TryDecode(payload.AsSpan(1).ToArray(), out nickname);
        }

        internal static bool CanModify(GameStateManager game) => game && game.ExecutingDeveloperCommand;

        internal static void Audit(GameStateManager game, V3DeveloperCommand operation, int slot) =>
            Debug.Log($"V3_DEVELOPER_TEST match={game.MatchIdentity} phase={game.Phase} slot={slot} operation={operation}");
    }
}
