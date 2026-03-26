using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Animator))]
[RequireComponent(typeof(CharacterController))]
public class PlayerVaultController : MonoBehaviour
{
    [Header("Refs")]
    [SerializeField] private PlayerTPSController movementController;
    [SerializeField] private InputActionReference moveAction;

    // ESKÝ DEÐÝÞKENLER GÝTTÝ, YERÝNE TEK BÝR SO GELDÝ!
    [Header("Settings (SO Data)")]
    [SerializeField] private VaultSettingsSO settings;

    [Header("Vault Actions (SO Data Containers)")]
    [SerializeField] private VaultActionSO slideAction;
    [SerializeField] private VaultActionSO centerAction;
    [SerializeField] private VaultActionSO upAction;

    private Animator animator;
    private CharacterController controller;

    private bool isVaulting;
    private VaultActionSO currentAction;
    private Vector3 dynamicMatchPosition;

    private void Awake()
    {
        animator = GetComponent<Animator>();
        controller = GetComponent<CharacterController>();
        animator.applyRootMotion = true;
    }

    private void Update()
    {
        if (!isVaulting)
        {
            TryStartVault();
            return;
        }

        ApplyMatchTarget();
        CheckEnd();
    }

    private void TryStartVault()
    {
        if (!controller.isGrounded) return;

        Vector2 input = moveAction.action.ReadValue<Vector2>();
        if (input.y < 0.5f) return;

        Vector3 origin = transform.position + Vector3.up * 0.4f;

        // Ayarlarý 'settings' üzerinden çekiyoruz
        if (!Physics.Raycast(origin, transform.forward, out RaycastHit hit, settings.detectDistance, settings.vaultMask))
            return;

        Vector3 topRayOrigin = hit.point + (transform.forward * 0.1f) + (Vector3.up * 3f);

        if (!Physics.Raycast(topRayOrigin, Vector3.down, out RaycastHit topHit, 3f, settings.vaultMask))
            return;

        float height = topHit.point.y - transform.position.y;
        if (Physics.Raycast(topHit.point + Vector3.up * 0.1f, Vector3.up, 1.5f))
            return;

        VaultActionSO decidedAction = GetVaultAction(height, transform.forward, hit.normal);

        if (decidedAction == null) return;

        Vector3 edgePoint = hit.point;
        edgePoint.y = topHit.point.y;
        edgePoint += transform.forward * 0.1f;

        StartVault(decidedAction, edgePoint);
    }

    private VaultActionSO GetVaultAction(float height, Vector3 playerForward, Vector3 wallNormal)
    {
        // Yükseklik ve açý ayarlarýný da 'settings' üzerinden çekiyoruz
        if (height > settings.upMaxHeight) return null;

        if (height > settings.vaultMaxHeight) return upAction;

        float approachAngle = Vector3.Angle(playerForward, -wallNormal);

        if (approachAngle >= settings.slideAngleThreshold)
            return slideAction;
        else
            return centerAction;
    }

    private void StartVault(VaultActionSO action, Vector3 matchPoint)
    {
        isVaulting = true;
        currentAction = action;
        dynamicMatchPosition = matchPoint;

        movementController.SetMovementLocked(true);
        controller.enabled = false;

        animator.CrossFadeInFixedTime(action.animationStateName, action.crossFadeDuration);
    }

    private void ApplyMatchTarget()
    {
        if (animator.isMatchingTarget) return;

        var state = animator.GetCurrentAnimatorStateInfo(0);

        if (!state.IsName(currentAction.animationStateName))
            return;

        float time = state.normalizedTime;

        if (time < currentAction.matchStartTime || time > currentAction.matchEndTime)
            return;

        Vector3 matchPosition = dynamicMatchPosition + transform.TransformDirection(currentAction.rootOffset);

        animator.MatchTarget(
            matchPosition,
            transform.rotation,
            AvatarTarget.Root,
            new MatchTargetWeightMask(new Vector3(1, 1, 1), 0),
            currentAction.matchStartTime,
            currentAction.matchEndTime
        );
    }

    private void CheckEnd()
    {
        var state = animator.GetCurrentAnimatorStateInfo(0);

        if (!state.IsName(currentAction.animationStateName))
            return;

        if (state.normalizedTime < 0.95f)
            return;

        EndVault();
    }

    private void EndVault()
    {
        isVaulting = false;
        currentAction = null;

        movementController.SetMovementLocked(false);
        movementController.ClearInput();
        movementController.ResetVelocity();

        animator.SetFloat("MoveAmount", 0f);
        controller.enabled = true;
    }

    private void OnAnimatorMove()
    {
        if (!isVaulting) return;

        transform.position += animator.deltaPosition;
        transform.rotation *= animator.deltaRotation;
    }
}