using UnityEngine;
using UnityEngine.InputSystem;

public class ThirdPersonCameraController : MonoBehaviour
{
    [Header("Data")]
    [SerializeField] private PlayerMovementSettingsSO settings;

    [Header("References")]
    [SerializeField] private Transform followTarget;
    [SerializeField] private Camera targetCamera;

    [Header("Input")]
    [SerializeField] private InputActionReference lookAction;
    [SerializeField] private bool invertY;

    [Header("Cursor")]
    [SerializeField] private bool lockCursorOnStart = true;

    private Transform camTransform;
    private Vector2 lookInput;

    private float yaw;
    private float pitch;
    private float currentDistance;

    private Vector3 smoothedFollowPosition;
    private Vector3 followVelocity;
    private bool followInitialized;
    private readonly RaycastHit[] hitBuffer = new RaycastHit[8];

    private void Awake()
    {
        if (targetCamera == null)
            targetCamera = Camera.main;

        camTransform = targetCamera != null ? targetCamera.transform : transform;
    }

    private void Start()
    {
        Vector3 startEuler = camTransform.rotation.eulerAngles;
        yaw = startEuler.y;
        pitch = NormalizePitch(startEuler.x);
        currentDistance = settings != null ? settings.cameraDistance : 3.5f;

        if (lockCursorOnStart)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }

    private void OnEnable()
    {
        lookAction?.action.Enable();
    }

    private void OnDisable()
    {
        lookAction?.action.Disable();
    }

    private void LateUpdate()
    {
        if (settings == null || followTarget == null || camTransform == null)
            return;

        ReadInput();
        UpdateRotation();
        UpdateCameraPose();
    }

    private void ReadInput()
    {
        lookInput = lookAction?.action.ReadValue<Vector2>() ?? Vector2.zero;
    }

    private void UpdateRotation()
    {
        float sensitivity = settings.lookSensitivity;
        if (lookAction?.action?.activeControl?.device is Gamepad)
            sensitivity = settings.gamepadLookSensitivity * Time.deltaTime;

        float yInput = invertY ? -lookInput.y : lookInput.y;

        yaw += lookInput.x * sensitivity;
        pitch = Mathf.Clamp(pitch - yInput * sensitivity, settings.minPitch, settings.maxPitch);
    }

    private void UpdateCameraPose()
    {
        Vector3 followPoint = followTarget.position + settings.cameraFollowOffset;
        if (!followInitialized)
        {
            smoothedFollowPosition = followPoint;
            followInitialized = true;
        }

        smoothedFollowPosition = Vector3.SmoothDamp(
            smoothedFollowPosition,
            followPoint,
            ref followVelocity,
            settings.cameraFollowSmoothTime
        );

        Quaternion rotation = Quaternion.Euler(pitch, yaw, 0f);
        Vector3 shoulderPoint = smoothedFollowPosition + rotation * settings.cameraShoulderOffset;
        Vector3 backDirection = -(rotation * Vector3.forward);

        float targetDistance = ResolveCollisionDistance(shoulderPoint, backDirection);

        currentDistance = Mathf.Lerp(
            currentDistance,
            targetDistance,
            settings.cameraDistanceSmoothSpeed * Time.deltaTime
        );

        Vector3 cameraPosition = shoulderPoint + backDirection * currentDistance;
        camTransform.SetPositionAndRotation(cameraPosition, rotation);
    }

    private float ResolveCollisionDistance(Vector3 shoulderPoint, Vector3 backDirection)
    {
        float resolvedDistance = settings.cameraDistance;

        int hitCount = Physics.SphereCastNonAlloc(
            shoulderPoint,
            settings.cameraCollisionRadius,
            backDirection,
            hitBuffer,
            settings.cameraDistance + settings.cameraCollisionBuffer,
            settings.cameraCollisionMask,
            QueryTriggerInteraction.Ignore
        );

        for (int i = 0; i < hitCount; i++)
        {
            RaycastHit hit = hitBuffer[i];
            if (hit.collider == null)
                continue;

            if (followTarget != null && hit.collider.transform.IsChildOf(followTarget))
                continue;

            float candidateDistance = Mathf.Max(
                settings.cameraMinDistance,
                hit.distance - settings.cameraCollisionBuffer
            );

            if (candidateDistance < resolvedDistance)
                resolvedDistance = candidateDistance;
        }

        return resolvedDistance;
    }

    private static float NormalizePitch(float angle)
    {
        if (angle > 180f)
            angle -= 360f;
        return angle;
    }
}
