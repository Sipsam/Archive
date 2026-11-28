using UnityEngine;
using UnityEngine.Rendering;

namespace TwinEdge.Gameplay
{
    public sealed partial class GameplayCharacter
    {
        // Place the lens inside the helmet silhouette at the rig's eye line.
        static readonly Vector3 EyeOffset = new(.011f, 1.47f, .035f);
        [SerializeField] Mesh firstPersonBodyMesh;
        SkinnedMeshRenderer fullBody, firstPersonBody;
        ShadowCastingMode bodyShadows, capeShadows;
        bool firstPersonVisible;

        internal Vector3 FirstPersonEye => visualRoot.position + transform.TransformVector(EyeOffset);

        internal void ShowFirstPersonBody(bool visible)
        {
            if (firstPersonVisible == visible || (visible && !IsOwner) || !visualRoot || !firstPersonBodyMesh) return;
            if (!firstPersonBody)
            {
                fullBody = visualRoot.GetComponentInChildren<SkinnedMeshRenderer>();
                bodyShadows = fullBody.shadowCastingMode;
                capeShadows = capeRenderer.shadowCastingMode;
                var body = new GameObject("Owner first-person body");
                body.layer = fullBody.gameObject.layer;
                body.transform.SetParent(fullBody.transform, false);
                firstPersonBody = body.AddComponent<SkinnedMeshRenderer>();
                firstPersonBody.sharedMesh = firstPersonBodyMesh;
                firstPersonBody.sharedMaterials = fullBody.sharedMaterials;
                firstPersonBody.bones = fullBody.bones;
                firstPersonBody.rootBone = fullBody.rootBone;
                firstPersonBody.localBounds = fullBody.localBounds;
                firstPersonBody.shadowCastingMode = ShadowCastingMode.Off;
                firstPersonBody.renderingLayerMask = fullBody.renderingLayerMask;
                firstPersonBody.lightProbeUsage = fullBody.lightProbeUsage;
                firstPersonBody.reflectionProbeUsage = fullBody.reflectionProbeUsage;
                firstPersonBody.skinnedMotionVectors = fullBody.skinnedMotionVectors;
            }
            firstPersonVisible = visible;
            firstPersonBody.enabled = visible;
            fullBody.shadowCastingMode = visible ? ShadowCastingMode.ShadowsOnly : bodyShadows;
            capeRenderer.shadowCastingMode = visible ? ShadowCastingMode.ShadowsOnly : capeShadows;
        }
    }
}
