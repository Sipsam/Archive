using Unity.Netcode.Components;
using UnityEngine;

[RequireComponent(typeof(Unity.Netcode.NetworkObject))]
public sealed class OwnerNetworkTransform : NetworkTransform
{
    private void Reset()
    {
        AuthorityMode = AuthorityModes.Owner;
    }

    private void OnValidate()
    {
        AuthorityMode = AuthorityModes.Owner;
    }

    protected override bool OnIsServerAuthoritative()
    {
        return false;
    }

    internal uint ReceivedTeleportRevision { get; private set; }
    internal Vector3 ReceivedTeleportPosition { get; private set; }

#if UNITY_EDITOR || DEVELOPMENT_BUILD
    internal int CorridorLastPositionTick { get; private set; }
#endif

    protected override void OnNetworkTransformStateUpdated(ref NetworkTransformState before, ref NetworkTransformState after)
    {
        base.OnNetworkTransformStateUpdated(ref before, ref after);
        if (IsServer && after.IsTeleportingNextFrame && after.HasPositionChange)
        {
            ReceivedTeleportPosition = after.GetPosition();
            ReceivedTeleportRevision++;
        }
#if UNITY_EDITOR || DEVELOPMENT_BUILD
        if (after.HasPositionChange) CorridorLastPositionTick = after.GetNetworkTick();
#endif
    }
}
