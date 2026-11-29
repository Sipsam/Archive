using TwinEdge.Gameplay;
using TwinEdge.Presentation;
using UnityEngine;
using UnityEngine.InputSystem;

[DefaultExecutionOrder(9100)]
[RequireComponent(typeof(Camera))]
public sealed class ThirdPersonCamera : MonoBehaviour
{
    internal const float PerspectiveSeconds = .15f;
    private const float EyeNearClip = .035f;
    private const float ShakeSeconds = .22f;
    [Header("Target")]
    [SerializeField] private Transform target;
    [SerializeField, Min(0f)] private float distance = 5f;
    [SerializeField] private float height;

    [Header("Look")]
    [SerializeField, Min(0f)] private float sensitivity = 0.15f;
    [SerializeField] private float minimumPitch = -25f;
    [SerializeField] private float maximumPitch = 65f;
    [SerializeField] private float initialSpawnPitch = 15f;
    [SerializeField, Min(0f)] private float positionSmoothTime = 0.05f;

    private float yaw;
    private float pitch = 15f;
    private Vector3 positionVelocity;
    private bool hasInitializedPosition;
    private GameplayCharacter v3Target;
    private GameplayInput input;
    private Camera lens;
    private float originalFov, originalNearClip;
    private bool firstPerson, perspectiveInitialized;
    private float blend, blendStart, blendStartedAt;
    private float shakeStart = float.NegativeInfinity, shakeAmplitude;
    private readonly RaycastHit[] occlusionHits = new RaycastHit[16];

    internal Quaternion IntentRotation => Quaternion.Euler(pitch, yaw, 0);
    internal float IntentYaw => yaw;
    internal bool ShowsFirstPerson => isActiveAndEnabled && lens.enabled && firstPerson && blend >= .8f;

    private void Awake()
    {
        lens = GetComponent<Camera>();
        originalFov = lens.fieldOfView;
        originalNearClip = lens.nearClipPlane;
        yaw = transform.eulerAngles.y;
        pitch = Mathf.Clamp(pitch, minimumPitch, maximumPitch);
    }

    private void OnEnable()
    {
        if (!v3Target)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }

    private void OnDisable()
    {
        RestorePresentation();
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    private void Update()
    {
        if (PresentationRoot.BlocksGameplay || DoorPuzzleUI.IsPanelVisible) return;

        HandleCursor();

        var state = V3GameplayBootstrap.Current?.state;
        if (v3Target && (state?.TransitionBlocksInput == true || state?.Phase == FoundationPhase.Finished)) return;

        if (v3Target && lens.enabled)
        {
            bool held = v3Target.IsHeldForCamera;
            if (!held && state?.AcceptsGameplay == true && input.AcceptsInput &&
                input.TogglePerspective?.WasPressedThisFrame() == true)
                LocalPresentationSettings.PrefersFirstPerson = !LocalPresentationSettings.PrefersFirstPerson;
            UpdatePerspective(!held && LocalPresentationSettings.PrefersFirstPerson);
        }

        if (target == null || (input ? !input.CapturedCursor : Cursor.lockState != CursorLockMode.Locked) || Mouse.current == null)
        {
            return;
        }

        Vector2 mouseDelta = Mouse.current.delta.ReadValue();
        float lookSensitivity = sensitivity * ((firstPerson
            ? LocalPresentationSettings.FirstMousePercent : LocalPresentationSettings.ThirdMousePercent) / 100f);
        yaw += mouseDelta.x * lookSensitivity;
        // A return to third person retains angles reached in first person. Subsequent
        // mouse motion may approach the third-person range without a discontinuity.
        float min = firstPerson ? -85f : Mathf.Min(minimumPitch, pitch);
        float max = firstPerson ? 85f : Mathf.Max(maximumPitch, pitch);
        pitch = Mathf.Clamp(pitch - mouseDelta.y * lookSensitivity, min, max);
    }

    private void LateUpdate()
    {
        if (target == null)
        {
            return;
        }

        bool finished = v3Target && V3GameplayBootstrap.Current?.state?.Phase == FoundationPhase.Finished;
        if (v3Target)
        {
            UpdatePerspective(!finished && !v3Target.IsHeldForCamera && LocalPresentationSettings.PrefersFirstPerson);
            lens.fieldOfView = finished ? originalFov :
                Mathf.Lerp(LocalPresentationSettings.ThirdFov, LocalPresentationSettings.FirstFov, blend);
            lens.nearClipPlane = Mathf.Lerp(originalNearClip, EyeNearClip, blend);
        }

        var carried = v3Target ? v3Target.CarriedOpponent : null;
        Vector3 anchor = target.position + Vector3.up * height;
        Vector3 lookPoint = anchor;
        // Frame above the lifted character while preserving the owner's yaw and ground axes.
        if (carried != null) lookPoint += Vector3.up * ClearDistance(lookPoint, Vector3.up, 1.3f, carried);
        float orbitPitch = carried != null ? Mathf.Max(22f, pitch) : pitch;
        Quaternion orbitRotation = Quaternion.Euler(orbitPitch, yaw, 0f);
        Vector3 desiredPosition = lookPoint - orbitRotation * Vector3.forward * distance;
        if (v3Target != null)
        {
            Vector3 eye = blend > 0 ? v3Target.FirstPersonEye : anchor;
            Vector3 direction = orbitRotation * Vector3.back;
            float radius = Mathf.Max(.22f, .22f * Mathf.Tan(lens.fieldOfView * .5f * Mathf.Deg2Rad) /
                Mathf.Tan(30f * Mathf.Deg2Rad) * lens.nearClipPlane / originalNearClip);
            if (blend < 1)
                desiredPosition = lookPoint + direction * Mathf.Max(.15f,
                    ClearDistance(lookPoint, direction, distance, carried, radius));
            if (blend > 0)
                desiredPosition = Vector3.Lerp(desiredPosition, eye, blend);

            float shake = finished || PresentationRoot.BlocksGameplay || DoorPuzzleUI.IsPanelVisible ||
                V3GameplayBootstrap.Current?.state?.TransitionBlocksInput == true ? 0 : ShakeOffset();
            if (blend > 0 || shake != 0)
            {
                Vector3 origin = blend > 0 ? anchor : lookPoint;
                Vector3 offset = desiredPosition + Vector3.up * shake - origin;
                float length = offset.magnitude;
                if (length > .0001f)
                    desiredPosition = origin + offset / length * ClearDistance(origin, offset / length, length, carried, radius);
            }
            v3Target.ShowFirstPersonBody(lens.enabled && !finished &&
                (blend >= .8f || (blend > 0 && (desiredPosition - eye).sqrMagnitude < .36f)));
            // Resolve immediately against walls; smoothing can otherwise leave the lens inside geometry.
            hasInitializedPosition = false;
        }

        if (!hasInitializedPosition || positionSmoothTime <= 0f)
        {
            transform.position = desiredPosition;
            hasInitializedPosition = true;
        }
        else
        {
            transform.position = Vector3.SmoothDamp(
                transform.position,
                desiredPosition,
                ref positionVelocity,
                positionSmoothTime);
        }

        transform.rotation = carried == null || blend == 0 ? orbitRotation :
            Quaternion.Euler(Mathf.Lerp(orbitPitch, pitch, blend), yaw, 0);
    }

    private void UpdatePerspective(bool requestedFirstPerson)
    {
        if (!perspectiveInitialized)
        {
            firstPerson = requestedFirstPerson;
            blendStart = blend = firstPerson ? 1 : 0;
            blendStartedAt = Time.unscaledTime - PerspectiveSeconds;
            perspectiveInitialized = true;
        }
        blend = Mathf.Lerp(blendStart, firstPerson ? 1 : 0,
            Mathf.SmoothStep(0, 1, (Time.unscaledTime - blendStartedAt) / PerspectiveSeconds));
        if (firstPerson != requestedFirstPerson)
        {
            firstPerson = requestedFirstPerson;
            blendStart = blend;
            blendStartedAt = Time.unscaledTime;
        }
    }

    internal void PlayImpact(GameplayCharacter owner, float amplitude)
    {
        if (owner != v3Target || !isActiveAndEnabled || !lens.enabled) return;
        shakeAmplitude = amplitude;
        shakeStart = Time.unscaledTime;
    }

    private float ShakeOffset() => SampleShake((Time.unscaledTime - shakeStart) / ShakeSeconds);

    internal float SampleShake(float phase)
    {
        if (phase >= 1f) return 0;
        float strength = (LocalPresentationSettings.EffectPercent / 100f) * (LocalPresentationSettings.ShakePercent / 100f);
        return Mathf.Sin(phase * 2 * Mathf.PI) * (1 - phase) * shakeAmplitude * strength *
            Mathf.Lerp(1, .35f, blend);
    }

    private float ClearDistance(Vector3 origin, Vector3 direction, float length, Transform carried, float radius = .22f)
    {
        int count = Physics.SphereCastNonAlloc(origin, radius, direction, occlusionHits,
            length, ~0, QueryTriggerInteraction.Ignore);
        // A full buffer can omit a closer wall.
        var hits = count == occlusionHits.Length
            ? Physics.SphereCastAll(origin, radius, direction, length, ~0, QueryTriggerInteraction.Ignore)
            : occlusionHits;
        Transform ownRoot = target.root;
        float clear = length;
        for (int i = 0; i < (hits == occlusionHits ? count : hits.Length); i++)
        {
            var hit = hits[i];
            if (!hit.transform.IsChildOf(ownRoot) && (carried == null || !hit.transform.IsChildOf(carried)))
                clear = Mathf.Min(clear, Mathf.Max(0, hit.distance - .1f));
        }
        return clear;
    }

    internal bool IsInitializedFor(Transform expected) =>
        isActiveAndEnabled && hasInitializedPosition && target == expected;

    internal void FaceSpawn(Quaternion rotation)
    {
        yaw = rotation.eulerAngles.y;
        hasInitializedPosition = false;
    }

    internal void FaceInitialSpawn(Quaternion rotation)
    {
        FaceSpawn(rotation);
        pitch = Mathf.Clamp(initialSpawnPitch, minimumPitch, maximumPitch);
    }

    public void SetTarget(Transform newTarget)
    {
        if (target != newTarget) RestorePresentation();
        target = newTarget;
        v3Target = target ? target.GetComponentInParent<GameplayCharacter>() : null;
        input = v3Target ? v3Target.GetComponent<GameplayInput>() : null;
        hasInitializedPosition = false;
        if (target != null && !enabled)
        {
            enabled = true;
        }
    }

    public void ClearTarget(Transform expectedTarget)
    {
        if (target != expectedTarget)
        {
            return;
        }

        target = null;
        enabled = false;
        v3Target = null;
        input = null;
    }

    private void RestorePresentation()
    {
        if (v3Target) v3Target.ShowFirstPersonBody(false);
        if (lens)
        {
            lens.fieldOfView = originalFov;
            lens.nearClipPlane = originalNearClip;
        }
        firstPerson = perspectiveInitialized = false;
        blend = 0;
        shakeStart = float.NegativeInfinity;
    }

#if UNITY_EDITOR || DEVELOPMENT_BUILD
    internal string DeveloperPerspective => !v3Target ? "Standby" : blend >= .99f ? "1P" :
        blend <= .01f ? "3P" : "Blend";
#endif

    private void HandleCursor()
    {
        Keyboard keyboard = Keyboard.current;
        Mouse mouse = Mouse.current;
        if (keyboard != null && keyboard.escapeKey.wasPressedThisFrame)
        {
            if (!v3Target)
            {
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
            }
        }
        else if (mouse != null && mouse.leftButton.wasPressedThisFrame &&
                 !NetworkDebugUI.IsPointerOverMenu(mouse.position.ReadValue()) &&
                 !DoorPuzzleUI.IsPointerOverPanel(mouse.position.ReadValue()))
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }
}
