using UnityEngine;

[CreateAssetMenu(fileName = "NewVaultSettings", menuName = "Parkour/Vault Settings")]
public class VaultSettingsSO : ScriptableObject
{
    [Header("Detection Settings")]
    [Tooltip("Hangi katmanlarýn (Layer) üzerinden atlanabilir?")]
    public LayerMask vaultMask;
    [Tooltip("Karakterin önündeki engeli algýlama mesafesi")]
    public float detectDistance = 1.2f;

    [Header("Vault Thresholds")]
    [Tooltip("Bu yükseklikten alçaksa Slide veya Center yapar")]
    public float vaultMaxHeight = 1.6f;
    [Tooltip("Bu yükseklikten alçaksa Up (Üstüne Çýkma) yapar")]
    public float upMaxHeight = 2.4f;

    [Tooltip("Karakter engele bu açýdan daha çapraz girerse Slide yapar (Örn: 30 derece)")]
    public float slideAngleThreshold = 30f;
}