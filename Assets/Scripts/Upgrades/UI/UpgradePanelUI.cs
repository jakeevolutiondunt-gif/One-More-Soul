using UnityEngine;
using System.Collections.Generic;

public class UpgradePanelUI : MonoBehaviour
{
    [SerializeField] private UpgradeSlotUI[] slots;

    private void Start()
    {
        RefreshPanel();
    }

    public void RefreshPanel()
    {
        if (Upgrader.Instance == null)
            return;

        IReadOnlyList<UpgradeData> upgrades =
            Upgrader.Instance.OwnedUpgrades;

        for (int i = 0; i < slots.Length; i++)
        {
            if (i < upgrades.Count)
                slots[i].SetUpgrade(upgrades[i]);
            else
                slots[i].SetEmpty(i + 1);
        }
    }
}