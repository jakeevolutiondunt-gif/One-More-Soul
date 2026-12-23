
using System.Collections.Generic;
using UnityEngine;

public class DeckUpgrader : MonoBehaviour
{
    [Header("Upgrade System")]
    [SerializeField] private Upgrader upgrader;

    [Header("Choice UI")]
    [SerializeField] private GameObject choicePanel;
    [SerializeField] private UpgradeCardUI[] cards;

    [Header("Inventory UI")]
    [SerializeField] private UpgradePanelUI inventoryPanel;

    private void Start()
    {
        upgrader = Upgrader.Instance;

        ShowChoices();
    }

    public void ShowChoices()
    {
        List<UpgradeData> available;

        if (upgrader.OwnedCount == 0)
            available = upgrader.GetFirstChoice();
        else
            available = upgrader.GetNextChoices();

        if (available.Count == 0)
        {
            Debug.LogWarning("Нет доступных улучшений.");
            if (choicePanel != null)
                choicePanel.SetActive(false);
            return;
        }

        choicePanel.SetActive(true);

        for (int i = 0; i < cards.Length; i++)
        {
            bool hasUpgrade = i < available.Count;

            cards[i].gameObject.SetActive(hasUpgrade);

            if (hasUpgrade)
            {
                UpgradeData upgrade = available[i];
                cards[i].Setup(upgrade, SelectUpgrade);
            }
        }
    }

    private void SelectUpgrade(UpgradeData upgrade)
    {
        if (!upgrader.TryAddUpgrade(upgrade, out string reason))
        {
            Debug.LogWarning("Не удалось получить улучшение: " + reason);
            return;
        }


        inventoryPanel.RefreshPanel();

        choicePanel.SetActive(false);
    }
}
