using Unity.Netcode;
using UnityEngine;

namespace TwinEdge.Gameplay
{
    // Only attached characters enter this state. Normal PlayerMovement remains in charge otherwise.
    [DefaultExecutionOrder(10000)]
    public sealed class PoleMotor : MonoBehaviour
    {
        public bool Attached { get; private set; }
        public bool Orbiting => Attached && CooperativePole.Current.Snapshot.Orbit == identity.OwnerClientId;
        NetworkObject identity;
        CharacterController controller;
        PlayerMovement movement;
        GameplayCharacter character;
        bool controllerEnabled;
        bool suspended;
        OwnerNetworkTransform networkTransform;
        uint attachedTeleportRevision;
        bool awaitingReleaseTeleport;
        internal bool AwaitingServerReleasePosition => awaitingReleaseTeleport && networkTransform != null &&
            networkTransform.ReceivedTeleportRevision == attachedTeleportRevision;
        public void SuspendForRespawn() { suspended = true; if (Attached) Release(); Attached = false; }
        void Awake()
        {
            identity = GetComponent<NetworkObject>();
            controller = GetComponent<CharacterController>();
            movement = GetComponent<PlayerMovement>();
            character = GetComponent<GameplayCharacter>();
        }
        void LateUpdate()
        {
            var pole = CooperativePole.Current;
            bool next = identity.IsSpawned && pole != null && pole.IsSpawned && pole.Snapshot.Has(identity.OwnerClientId);
            if (!next) suspended = false;
            next &= !suspended;
            if (next && !Attached)
            {
                controllerEnabled = controller.enabled; controller.enabled = false; movement.ResetVerticalVelocity();
                networkTransform = GetComponent<OwnerNetworkTransform>();
                awaitingReleaseTeleport = false;
                if (networkTransform != null)
                {
                    attachedTeleportRevision = networkTransform.ReceivedTeleportRevision;
                    networkTransform.enabled = false;
                }
            }
            if (next)
            {
                var s = pole.Snapshot;
                Vector3 target = s.left == identity.OwnerClientId ? s.a : s.b;
                transform.position = target;
                Vector3 facing = (s.left == identity.OwnerClientId ? s.b : s.a) - target;
                facing.y = 0;
                if (facing.sqrMagnitude > .001f) transform.rotation = Quaternion.LookRotation(facing);
                character?.RenderPoleGrip(s);
            }
            if (!next && Attached) Release();
            Attached = next;
        }
        void Release()
        {
            var feet = transform.position;
            var facing = transform.rotation;
            controller.enabled = controllerEnabled;
            movement.ResetVerticalVelocity();
            if (networkTransform == null) return;
            awaitingReleaseTeleport = identity.IsSpawned && identity.NetworkManager.IsServer && !identity.IsOwner;
            networkTransform.enabled = true;
            if (identity.IsSpawned && identity.IsOwner)
                networkTransform.Teleport(feet, facing, transform.localScale);
        }
        void OnDisable() { if (Attached) Release(); Attached = false; }
    }
}
