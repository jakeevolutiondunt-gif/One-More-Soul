using UnityEngine;


using UnityEngine;

[CreateAssetMenu(
    fileName = "NewUpgrade",
    menuName = "Roguelike/Upgrade"
)]
public class UpgradeData : ScriptableObject
{
    [Header("Info")]
    public string upgradeId;
    public string upgradeName;
    [TextArea(2, 5)]
    public string description;

    [Header("Classification")]
    public UpgradeCategory category;
    public UpgradeRarity rarity;

    [Header("Requirement")]
    public UpgradeData[] prerequisites;

    [Header("Icon")]
    public Sprite icon;

    [Header("Roll Effects")]
    public float rollDistanceBonus;
    public float rollCooldownReduction;
}
