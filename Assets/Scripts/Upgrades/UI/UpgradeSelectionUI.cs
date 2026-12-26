
using System;
using System.Collections.Generic;
using UnityEngine;

public class UpgradeSelectionUI : MonoBehaviour
{
    [SerializeField] private GameObject upgradeCardPrefab;
    [SerializeField] private Transform cardContainer;

    public void ShowChoices(
        List<UpgradeData> upgrades,
        Action<UpgradeData> onSelected)
    {
        gameObject.SetActive(true);

        foreach (Transform child in cardContainer)
            Destroy(child.gameObject);

        foreach (UpgradeData upgrade in upgrades)
        {
            GameObject card = Instantiate(
                upgradeCardPrefab,
                cardContainer
            );

            card.GetComponent<UpgradeCardUI>().Setup(
                upgrade,
                selectedUpgrade =>
                {
                    onSelected?.Invoke(selectedUpgrade);
                    gameObject.SetActive(false);
                }
            );
        }
    }

    public void Hide()
    {
        gameObject.SetActive(false);
    }
}
