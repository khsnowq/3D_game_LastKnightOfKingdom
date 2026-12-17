using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UpgradeCardUI : MonoBehaviour
{
    [SerializeField] private UpgradeType upgradeType;
    [SerializeField] private TMP_Text bonusText, levelText, priceText, buttonText;
    [SerializeField] private Button upgradeButton;
    [SerializeField] private Image[] progressSegments;
    [SerializeField] private Color filledColor = new Color32(200,170,101,255);
    [SerializeField] private Color emptyColor = new Color32(86,90,78,255);
    private UpgradeUI owner;

    public void Bind(UpgradeUI ui)
    {
        owner = ui;
        if (upgradeButton != null)
        {
            upgradeButton.onClick.RemoveListener(Buy);
            upgradeButton.onClick.AddListener(Buy);
        }
    }
    private void OnDestroy()
    {
        if (upgradeButton != null) upgradeButton.onClick.RemoveListener(Buy);
    }
    private void Buy() { if (owner != null) owner.Buy(upgradeType); }
    public void Refresh(UpgradeManager manager, CurrencyManager currency, bool canInteract)
    {
        var d = manager.GetDefinition(upgradeType);
        int level = manager.Level(upgradeType);
        int price = manager.Price(upgradeType);
        bool max = level >= d.maxLevel;
        string bonus = upgradeType == UpgradeType.AttackDamage ? $"+{d.bonusPerLevel*100:0.#}% base damage" :
            upgradeType == UpgradeType.UltimateDamage ? $"+{d.bonusPerLevel:0.##}x multiplier" :
            upgradeType == UpgradeType.UltimateDuration ? $"+{d.bonusPerLevel:0.#} seconds" : $"+{d.bonusPerLevel:0.#} HP";
        if (bonusText != null) bonusText.text = bonus;
        if (levelText != null) levelText.text = $"Lv. {level}/{d.maxLevel}";
        if (priceText != null) priceText.text = max ? "MAX LEVEL" : $"{price} coins";
        if (buttonText != null) buttonText.text = max ? "MAX" : "Upgrade";
        if (upgradeButton != null) upgradeButton.interactable = canInteract && !max && currency.CanAfford(price);
        if (progressSegments != null)
            for (int i = 0; i < progressSegments.Length; i++)
                if (progressSegments[i] != null)
                {
                    progressSegments[i].gameObject.SetActive(i < d.maxLevel);
                    progressSegments[i].color = i < level ? filledColor : emptyColor;
                }
    }
}
