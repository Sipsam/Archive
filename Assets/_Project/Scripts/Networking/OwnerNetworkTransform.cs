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

#if UNITY_EDITOR || DEVELOPMENT_BUILD
    internal int CorridorLastPositionTick { get; private set; }

    protected override void OnNetworkTransformStateUpdated(ref NetworkTransformState before, ref NetworkTransformState after)
    {
        base.OnNetworkTransformStateUpdated(ref before, ref after);
        if (after.HasPositionChange) CorridorLastPositionTick = after.GetNetworkTick();
    }
#endif
}
