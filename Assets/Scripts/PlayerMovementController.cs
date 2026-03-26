using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
[RequireComponent(typeof(Animator))]
public class PlayerTPSController : MonoBehaviour
{
    [Header("Data")]
    [SerializeField] private PlayerMovementSettingsSO settings;

    [Header("Input Actions")]
    [SerializeField] private InputActionReference moveAction;
    [SerializeField] private InputActionReference jumpAction;
    [SerializeField] private InputActionReference sprintAction;

    [Header("Movement Reference")]
    [SerializeField] private Transform movementReference;

    private CharacterController controller;
    private Animator animator;

    private Vector2 moveInput;
    private bool isSprinting;

    private float verticalVelocity;
    private Vector3 moveDirection;
    private float currentPlanarSpeed;

    public bool MovementLocked { get; private set; }

    private static readonly int MoveAmountHash = Animator.StringToHash("MoveAmount");
    private static readonly int IsGroundedHash = Animator.StringToHash("IsGrounded");
    private static readonly int JumpHash = Animator.StringToHash("Jump");

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
        animator = GetComponent<Animator>();
        animator.applyRootMotion = true;
    }

    private void OnEnable()
    {
        moveAction?.action.Enable();
        jumpAction?.action.Enable();
        sprintAction?.action.Enable();
    }

    private void OnDisable()
    {
        moveAction?.action.Disable();
        jumpAction?.action.Disable();
        sprintAction?.action.Disable();
    }

    public void SetMovementLocked(bool locked)
    {
        MovementLocked = locked;
    }

    private void Update()
    {
        ReadInput();

        if (MovementLocked)
        {
            animator.SetFloat(MoveAmountHash, 0f);
            moveDirection = Vector3.zero;
            currentPlanarSpeed = 0f;
            return;
        }

        UpdateAnimatorParameters();
        HandleJumpAndGravity();
    }

    private void ReadInput()
    {
        moveInput = moveAction?.action.ReadValue<Vector2>() ?? Vector2.zero;
        if (moveInput.sqrMagnitude < settings.moveInputDeadZone * settings.moveInputDeadZone)
            moveInput = Vector2.zero;

        isSprinting = sprintAction != null && sprintAction.action.IsPressed() && moveInput.sqrMagnitude > 0f;
    }

    private void UpdateAnimatorParameters()
    {
        bool hasMove = moveInput.sqrMagnitude > 0f;
        float inputMagnitude = Mathf.Clamp01(moveInput.magnitude);

        if (hasMove)
        {
            Vector3 dir = GetCameraRelativeMoveDirection(moveInput);
            if (dir.sqrMagnitude > 0.001f)
            {
                moveDirection = dir.normalized;

                Quaternion targetRot = Quaternion.LookRotation(moveDirection);
                transform.rotation = Quaternion.Slerp(
                    transform.rotation,
                    targetRot,
                    settings.rotationSpeed * Time.deltaTime
                );
            }
            else
            {
                moveDirection = Vector3.zero;
            }
        }
        else
        {
            moveDirection = Vector3.zero;
        }

        float targetSpeed = 0f;
        if (moveDirection.sqrMagnitude > 0f)
        {
            float locomotionSpeed = isSprinting ? settings.runSpeed : settings.walkSpeed;
            targetSpeed = locomotionSpeed * inputMagnitude;
        }

        currentPlanarSpeed = Mathf.MoveTowards(
            currentPlanarSpeed,
            targetSpeed,
            settings.acceleration * Time.deltaTime
        );

        float moveAmount = settings.runSpeed > 0f ? currentPlanarSpeed / settings.runSpeed : 0f;
        animator.SetFloat(MoveAmountHash, Mathf.Clamp01(moveAmount), 0.1f, Time.deltaTime);
        animator.SetBool(IsGroundedHash, controller.isGrounded);
    }

    private void HandleJumpAndGravity()
    {
        if (controller.isGrounded && verticalVelocity < 0f)
            verticalVelocity = settings.groundStickForce;

        if (jumpAction != null && jumpAction.action.WasPressedThisFrame() && controller.isGrounded)
        {
            verticalVelocity = Mathf.Sqrt(settings.jumpHeight * -2f * settings.gravity);
            animator.SetTrigger(JumpHash);
        }

        verticalVelocity += settings.gravity * Time.deltaTime;
    }

    private void OnAnimatorMove()
    {
        if (MovementLocked)
            return;

        Vector3 rootMotion = animator.deltaPosition;
        rootMotion.y = 0f;

        Vector3 manualMotion = moveDirection * currentPlanarSpeed * Time.deltaTime;
        bool rootMotionValid = settings.useRootMotionLocomotion &&
                               rootMotion.sqrMagnitude > settings.rootMotionMinDelta * settings.rootMotionMinDelta;
        Vector3 horizontal = rootMotionValid ? rootMotion : manualMotion;

        Vector3 vertical = Vector3.up * verticalVelocity * Time.deltaTime;

        controller.Move(horizontal + vertical);
    }

    private Vector3 GetCameraRelativeMoveDirection(Vector2 input)
    {
        Transform refT = movementReference;
        if (refT == null && Camera.main != null)
            refT = Camera.main.transform;
        if (refT == null)
            refT = transform;

        Vector3 forward = refT.forward;
        Vector3 right = refT.right;

        forward.y = 0f;
        right.y = 0f;

        forward.Normalize();
        right.Normalize();

        Vector3 dir = forward * input.y + right * input.x;
        return dir.sqrMagnitude > 1f ? dir.normalized : dir;
    }

    public void ClearInput()
    {
        moveInput = Vector2.zero;
    }

    public void ResetVelocity()
    {
        verticalVelocity = 0f;
    }
}
