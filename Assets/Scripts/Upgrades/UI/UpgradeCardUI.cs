using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UpgradeCardUI : MonoBehaviour
{
    [Header("Card Elements")]
    [SerializeField] private Image iconImage;
    [SerializeField] private TMP_Text upgradeNameText;
    [SerializeField] private TMP_Text descriptionText;
    [SerializeField] private Button button;

    private UpgradeData currentUpgrade;
    private Action<UpgradeData> onSelected;

    private void Awake()
    {
        button = GetComponent<Button>();

        button.onClick.AddListener(HandleClick);
    }

    public void Setup(
        UpgradeData upgrade,
        Action<UpgradeData> selectionCallback)
    {
        currentUpgrade = upgrade;
        onSelected = selectionCallback;

        iconImage.sprite = upgrade.icon;
        iconImage.preserveAspect = true;
        iconImage.enabled = upgrade.icon != null;

        upgradeNameText.text = upgrade.upgradeName;

        descriptionText.text = upgrade.description;
    }

    private void HandleClick()
    {
        onSelected?.Invoke(currentUpgrade);
    }

    private void OnDestroy()
    {
        button.onClick.RemoveListener(HandleClick);
    }
}