using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UpgradeSlotUI : MonoBehaviour
{
    [SerializeField] private Image upgradeIcon;
    [SerializeField] private Image background;
    [SerializeField] private TMP_Text emptyNumber;

    public void SetUpgrade(UpgradeData upgrade)
    {
        if (upgrade == null)
        {
            upgradeIcon.enabled = false;
            emptyNumber.text = "";
            return;
        }

        upgradeIcon.enabled = upgrade.icon != null;
        upgradeIcon.sprite = upgrade.icon;

        emptyNumber.text = "";
    }

    public void SetEmpty(int slotNumber)
    {
        upgradeIcon.enabled = false;
        upgradeIcon.sprite = null;

        emptyNumber.text = slotNumber.ToString();
    }
}