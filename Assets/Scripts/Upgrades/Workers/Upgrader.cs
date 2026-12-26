using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class Upgrader : MonoBehaviour
{
    public static Upgrader Instance { get; private set; }

    public const int MaxUpgrades = 14;

    [Header("Все игровые улучшения")]
    [SerializeField]
    private List<UpgradeData> allUpgrades = new List<UpgradeData>();

    [Header("Полученные улучшения")]
    [SerializeField]
    private List<UpgradeData> ownedUpgrades = new List<UpgradeData>();

    public IReadOnlyList<UpgradeData> OwnedUpgrades => ownedUpgrades;

    public int OwnedCount => ownedUpgrades.Count;

    public int FreeSlots => MaxUpgrades - ownedUpgrades.Count;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }


    public List<UpgradeData> GetFirstChoice()
    {
        List<UpgradeData> available = allUpgrades
            .Where(upgrade =>
                upgrade != null &&
                upgrade.rarity == UpgradeRarity.Common &&
                CanAddUpgrade(upgrade, out _))
            .ToList();

        for (int i = available.Count - 1; i > 0; i--)
        {
            int randomIndex = Random.Range(0, i + 1);

            UpgradeData temp = available[i];
            available[i] = available[randomIndex];
            available[randomIndex] = temp;
        }

        return available.Take(15).ToList();
    }


    public List<UpgradeData> GetNextChoices()
    {
        List<UpgradeData> available = GetAvailableUpgrades();

        for (int i = available.Count - 1; i > 0; i--)
        {
            int randomIndex = Random.Range(0, i + 1);

            UpgradeData temp = available[i];
            available[i] = available[randomIndex];
            available[randomIndex] = temp;
        }

        return available.Take(5).ToList();
    }

    public bool IsOwned(UpgradeData upgrade)
    {
        if (upgrade == null)
            return false;

        foreach (UpgradeData owned in ownedUpgrades)
        {
            if (owned == null)
                continue;

            if (owned == upgrade ||
                (!string.IsNullOrEmpty(upgrade.upgradeId) &&
                 owned.upgradeId == upgrade.upgradeId))
            {
                return true;
            }
        }

        return false;
    }

    public bool ArePrerequisitesMet(UpgradeData upgrade)
    {
        if (upgrade == null)
            return false;

        if (upgrade.prerequisites == null)
            return true;

        foreach (UpgradeData prerequisite in upgrade.prerequisites)
        {
            if (prerequisite == null || !IsOwned(prerequisite))
                return false;
        }

        return true;
    }

    public bool CanAddUpgrade(UpgradeData upgrade, out string reason)
    {
        if (upgrade == null)
        {
            reason = "Улучшение не задано.";
            return false;
        }

        if (IsOwned(upgrade))
        {
            reason = "Это улучшение уже получено.";
            return false;
        }

        if (OwnedCount >= MaxUpgrades)
        {
            reason = "Достигнут лимит в 14 улучшений.";
            return false;
        }

        if (!ArePrerequisitesMet(upgrade))
        {
            reason = "Не выполнены требования улучшения.";
            return false;
        }

        reason = "";
        return true;
    }

    public bool TryAddUpgrade(UpgradeData upgrade, out string reason)
    {
        if (!CanAddUpgrade(upgrade, out reason))
            return false;

        ownedUpgrades.Add(upgrade);

        return true;
    }

    public List<UpgradeData> GetAvailableUpgrades()
    {
        List<UpgradeData> available = new List<UpgradeData>();

        if (OwnedCount >= MaxUpgrades)
            return available;

        foreach (UpgradeData upgrade in allUpgrades)
        {
            if (upgrade == null)
                continue;

            if (CanAddUpgrade(upgrade, out _))
                available.Add(upgrade);
        }

        return available;
    }

    public void BeginNewRun()
    {
        ownedUpgrades.Clear();
    }
}