using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class StatCardUI : MonoBehaviour
{
    [SerializeField] private UpgradeType upgradeType;
    [SerializeField] private TMP_Text valueText, detailText, levelText;
    [SerializeField] private Image[] progressSegments;
    [SerializeField] private Color filledColor = new Color32(200,170,101,255);
    [SerializeField] private Color emptyColor = new Color32(86,90,78,255);
    [SerializeField] private Color normalValueColor = new Color32(237,232,216,255);
    [SerializeField] private Color upgradedValueColor = new Color32(181,212,154,255);

    public void Refresh(UpgradeManager manager, Player player, PlayerCombat combat)
    {
        int level = manager.Level(upgradeType);
        int max = manager.GetDefinition(upgradeType).maxLevel;
        float bonus = manager.Bonus(upgradeType);
        string value = "--", detail = "";
        switch (upgradeType)
        {
            case UpgradeType.MaxHealth:
                if (player != null) { value = $"{player.MaxHealth:0.#} HP"; detail = $"Base: {player.MaxHealth-bonus:0.#} | Bonus: +{bonus:0.#} HP"; }
                break;
            case UpgradeType.AttackDamage:
                if (combat != null) value = $"{combat.GetAttackDamage(1)} / {combat.GetAttackDamage(2)} / {combat.GetAttackDamage(3)}";
                detail = $"Attack I / II / III | +{bonus*100:0.#}% base damage";
                break;
            case UpgradeType.UltimateDuration:
                if (player != null) { value = $"{player.UltimateDuration:0.#} sec"; detail = $"Base: {player.UltimateDuration-bonus:0.#} sec | Bonus: +{bonus:0.#} sec"; }
                break;
            case UpgradeType.UltimateDamage:
                if (combat != null) { value = $"×{combat.UltimateDamageMultiplier:0.##}"; detail = $"Base: ×{combat.UltimateDamageMultiplier-bonus:0.##} | Bonus: +{bonus:0.##}x"; }
                break;
        }
        if (valueText != null) { valueText.text = value; valueText.color = level > 0 ? upgradedValueColor : normalValueColor; }
        if (detailText != null) detailText.text = detail;
        if (levelText != null) levelText.text = $"Lv. {level}/{max}";
        if (progressSegments != null)
            for (int i=0; i<progressSegments.Length; i++)
                if (progressSegments[i] != null)
                {
                    progressSegments[i].gameObject.SetActive(i < max);
                    progressSegments[i].color = i < level ? filledColor : emptyColor;
                }
    }
}
