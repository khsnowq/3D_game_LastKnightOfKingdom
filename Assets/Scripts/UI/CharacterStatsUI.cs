using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CharacterStatsUI : MonoBehaviour
{
    [SerializeField] private GameObject statsPanel;
    [SerializeField] private StatCardUI[] cards;
    [SerializeField] private TMP_Text totalText;
    [SerializeField] private Image totalFill;

    private void Start() => Close();
    public void Toggle()
    {
        if (statsPanel == null) return;
        statsPanel.SetActive(!statsPanel.activeSelf);
        if (statsPanel.activeSelf) Refresh();
    }
    public void Close() { if (statsPanel != null) statsPanel.SetActive(false); }
    private void Update() { if (statsPanel != null && statsPanel.activeInHierarchy) Refresh(); }
    private void Refresh()
    {
        var manager = UpgradeManager.GetOrCreate();
        var player = Player.Instance;
        var combat = player != null ? player.GetComponentInChildren<PlayerCombat>() : null;
        if (cards != null)
            foreach (var card in cards)
                if (card != null) card.Refresh(manager, player, combat);
        int current = 0, maximum = 0;
        foreach (UpgradeType type in System.Enum.GetValues(typeof(UpgradeType)))
        {
            current += manager.Level(type);
            maximum += manager.GetDefinition(type).maxLevel;
        }
        if (totalText != null) totalText.text = $"Total upgrades: {current} / {maximum}";
        if (totalFill != null) totalFill.fillAmount = maximum > 0 ? (float)current / maximum : 0f;
    }
}
