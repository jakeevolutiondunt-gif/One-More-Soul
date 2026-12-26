using System;
using System.Collections.Generic;
using UnityEngine;

public class DeckUpgrader : MonoBehaviour
{
    [Header("Upgrade System")]
    [SerializeField] private Upgrader upgrader;

    [Header("Choice UI")]
    [SerializeField] private GameObject choicePanel;
    [SerializeField] private UpgradeCardUI cardPrefab;
    [SerializeField] private Transform cardsParent;

    [Header("Inventory UI")]
    [SerializeField] private UpgradePanelUI inventoryPanel;

    [Header("Player")]
    [SerializeField] private PlayerMovement playerMovement;

    private List<UpgradeCardUI> spawnedCards = new List<UpgradeCardUI>();
    private Action onUpgradeSelected;

    private void Start()
    {
        upgrader = Upgrader.Instance;
    }

    public void ShowChoices(Action callback)
    {
        Debug.Log("ShowChoices вызван");
        onUpgradeSelected = callback;

        List<UpgradeData> available;

        if (upgrader.OwnedCount == 0)
        {
            available = upgrader.GetFirstChoice();
            Debug.Log("Первый выбор: " + available.Count);
        }
        else
        {
            available = upgrader.GetNextChoices();
            Debug.Log("Следующий выбор: " + available.Count);
        }

        if (available.Count == 0)
        {
            choicePanel.SetActive(false);
            onUpgradeSelected?.Invoke();
            return;
        }

        choicePanel.SetActive(true);

        while (spawnedCards.Count < available.Count)
        {
            UpgradeCardUI card = Instantiate(cardPrefab, cardsParent);
            spawnedCards.Add(card);
        }

        for (int i = 0; i < spawnedCards.Count; i++)
        {
            bool hasUpgrade = i < available.Count;

            spawnedCards[i].gameObject.SetActive(hasUpgrade);

            if (hasUpgrade)
                spawnedCards[i].Setup(available[i], SelectUpgrade);
        }
    }

    private void SelectUpgrade(UpgradeData upgrade)
    {
        if (!upgrader.TryAddUpgrade(upgrade, out string reason))
        {
            return;
        }

        playerMovement.ApplyRollUpgrade(
    upgrade.rollDistanceBonus,
    upgrade.rollCooldownReduction
    );

        inventoryPanel.RefreshPanel();
        choicePanel.SetActive(false);

        onUpgradeSelected?.Invoke();
    }
}