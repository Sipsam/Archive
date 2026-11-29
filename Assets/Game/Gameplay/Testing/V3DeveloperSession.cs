#if UNITY_EDITOR || DEVELOPMENT_BUILD
using System;
using System.Text;
using Unity.Netcode;
using UnityEngine;

namespace TwinEdge.Gameplay
{
    internal static class V3DeveloperSession
    {
        // The Host validates the NGO protocol hash before approving any remote player.
        const ushort DeveloperProtocol = 0xD301;
        const ushort AuthorizedProtocol = 0xD302;
        internal static readonly bool Explicit = Array.IndexOf(Environment.GetCommandLineArgs(), "-v3DeveloperSession") >= 0;
        static byte[] buildIdentity;

        static byte[] BuildIdentity => buildIdentity ??=
            Encoding.ASCII.GetBytes(Application.isEditor ? "editor-devtools-1/" : Application.buildGUID + "/");

        internal static void Configure(NetworkConfig config) =>
            config.ProtocolVersion = Explicit ? AuthorizedProtocol : DeveloperProtocol;

        internal static byte[] EncodeNickname(byte[] nickname)
        {
            if (!Explicit) return nickname;
            var identity = BuildIdentity;
            var payload = new byte[identity.Length + nickname.Length];
            identity.CopyTo(payload, 0);
            nickname.CopyTo(payload, identity.Length);
            return payload;
        }

        internal static bool TryReadNickname(ref byte[] payload)
        {
            if (!Explicit) return true;
            var identity = BuildIdentity;
            if (payload == null || !payload.AsSpan().StartsWith(identity)) return false;
            payload = payload.AsSpan(identity.Length).ToArray();
            return true;
        }

        internal static bool CanModify(GameStateManager game) =>
            Explicit && game && game.IsSpawned && game.IsHost && game.AcceptsGameplay &&
            game.NetworkManager.NetworkConfig.ProtocolVersion == AuthorizedProtocol;

        internal static void Audit(GameStateManager game, string operation)
        {
            Debug.Log($"V3_DEVELOPER_TEST match={game.MatchIdentity} phase={game.Phase} operation={operation}");
        }
    }
}
#endif
