using UnityEngine;

[CreateAssetMenu(fileName = "NewVaultAction", menuName = "Parkour/Vault Action SO")]
public class VaultActionSO : ScriptableObject
{
    [Header("Animation Data")]
    public string animationStateName;
    public float crossFadeDuration = 0.08f;

    [Header("Match Target Data")]
    public float matchStartTime;
    public float matchEndTime;

    public Vector3 rootOffset;
}