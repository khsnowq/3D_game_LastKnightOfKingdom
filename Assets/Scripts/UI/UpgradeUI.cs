using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UpgradeUI : MonoBehaviour
{
    [SerializeField] private UpgradeMerchant merchant;
    [SerializeField] private GameObject interactButton, upgradePanel;
    [SerializeField] private TMP_Text statusText, coinsText;
    [SerializeField] private UpgradeCardUI[] cards;

    private void Start()
    {
        if (cards != null)
            foreach (var card in cards) if (card != null) card.Bind(this);
        Close();
    }
    private void Update()
    {
        bool near = merchant != null && merchant.CanInteract;
        if (interactButton != null) interactButton.SetActive(near && !upgradePanel.activeSelf);
        if (!near && upgradePanel.activeSelf) Close();
        if (upgradePanel.activeSelf) Refresh();
    }
    public void Open()
    {
        if (merchant == null || !merchant.CanInteract) return;
        if (statusText != null) statusText.text = "";
        upgradePanel.SetActive(true);
        Refresh();
    }
    public void Close() => upgradePanel.SetActive(false);
    public void Buy(UpgradeType type)
    {
        if (!upgradePanel.activeInHierarchy) return;
        bool success = merchant != null && merchant.Buy(type);
        AudioManager.Instance?.PlayUI(success ? UIAudioCue.Upgrade : UIAudioCue.Error);
        if (statusText != null) statusText.text = success ? "Upgrade purchased!" : "Cannot purchase";
        Refresh();
    }
    private void Refresh()
    {
        var manager = UpgradeManager.GetOrCreate();
        var currency = CurrencyManager.GetOrCreate();
        if (coinsText != null) coinsText.text = currency.Coins.ToString();
        if (cards != null)
            foreach (var card in cards)
                if (card != null) card.Refresh(manager, currency, merchant != null && merchant.CanInteract);
    }
}
