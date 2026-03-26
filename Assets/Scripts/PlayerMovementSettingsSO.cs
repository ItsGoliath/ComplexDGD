using UnityEngine;

[CreateAssetMenu(fileName = "PlayerMovementSettings", menuName = "Game/Player Movement Settings")]
public class PlayerMovementSettingsSO : ScriptableObject
{
    [Header("Movement")]
    public float walkSpeed = 4f;
    public float runSpeed = 7f;
    public float acceleration = 12f;
    public float rotationSpeed = 12f;
    public float moveInputDeadZone = 0.1f;
    public bool useRootMotionLocomotion = false;
    public float rootMotionMinDelta = 0.001f;

    [Header("Jump & Gravity")]
    public float jumpHeight = 1.5f;
    public float gravity = -20f;
    public float groundStickForce = -2f;

    [Header("Camera")]
    public Vector3 cameraFollowOffset = new Vector3(0f, 1.6f, 0f);
    public Vector3 cameraShoulderOffset = new Vector3(0.35f, 0f, 0f);
    public float cameraDistance = 3.5f;
    public float cameraMinDistance = 0.8f;
    public float cameraCollisionRadius = 0.2f;
    public float cameraCollisionBuffer = 0.1f;
    public LayerMask cameraCollisionMask = ~0;

    [Tooltip("Mouse delta sensitivity.")]
    public float lookSensitivity = 0.12f;
    [Tooltip("Degrees per second for gamepad right-stick.")]
    public float gamepadLookSensitivity = 180f;

    public float cameraFollowSmoothTime = 0.08f;
    public float cameraDistanceSmoothSpeed = 16f;
    public float minPitch = -35f;
    public float maxPitch = 70f;
}
