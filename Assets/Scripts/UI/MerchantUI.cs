using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MerchantUI : MonoBehaviour
{
    [SerializeField] private Merchant merchant;
    [SerializeField] private GameObject interactButton, tradePanel;
    [SerializeField] private TMP_Dropdown resourceDropdown;
    [SerializeField] private TMP_Text offerText, quantityText, statusText;
    [SerializeField] private Button tradeButton;
    private int batches = 1;
    private void Start()
    {
        if (tradePanel != null) tradePanel.SetActive(false);
        if (resourceDropdown != null && merchant != null)
        {
            var names = new List<string>();
            foreach (var offer in merchant.Offers) names.Add(offer == null ? "Invalid" : offer.resource.ToString());
            resourceDropdown.ClearOptions();
            resourceDropdown.AddOptions(names);
            resourceDropdown.onValueChanged.AddListener(SelectOffer);
        }
    }
    private void OnDestroy() { if (resourceDropdown != null) resourceDropdown.onValueChanged.RemoveListener(SelectOffer); }
    private void Update()
    {
        bool near = merchant != null && merchant.CanInteract;
        if (interactButton != null) interactButton.SetActive(near && (tradePanel == null || !tradePanel.activeSelf));
        if (!near) Close();
        if (tradePanel != null && tradePanel.activeSelf) Refresh();
    }
    public void Open()
    {
        if (merchant == null || !merchant.CanInteract || tradePanel == null) return;
        batches = 1;
        if (statusText != null) statusText.text = "";
        tradePanel.SetActive(true);
        Refresh();
    }
    public void Close() { if (tradePanel != null) tradePanel.SetActive(false); }
    private int Index => resourceDropdown != null ? resourceDropdown.value : 0;
    public void SelectOffer(int index) { batches = 1; if (statusText != null) statusText.text = ""; Refresh(); }
    public void Increase() { if (merchant != null && batches < merchant.MaxTrades(Index)) batches++; Refresh(); }
    public void Decrease() { batches = Mathf.Max(1, batches - 1); Refresh(); }
    public void Max() { if (merchant != null) batches = Mathf.Max(1, merchant.MaxTrades(Index)); Refresh(); }
    public void Trade()
    {
        bool success = merchant != null && merchant.TryTrade(Index, batches);
        AudioManager.Instance?.PlayUI(success ? UIAudioCue.Trade : UIAudioCue.Error);
        if (statusText != null) statusText.text = success ? "Trade successful" : "Not enough resources";
        Refresh();
    }
    private void Refresh()
    {
        if (merchant == null || Index < 0 || Index >= merchant.Offers.Length || merchant.Offers[Index] == null) { if (tradeButton != null) tradeButton.interactable = false; return; }
        var offer = merchant.Offers[Index];
        int max = merchant.MaxTrades(Index);
        batches = Mathf.Clamp(batches, 1, Mathf.Max(1, max));
        if (offerText != null) offerText.text = $"Owned: {InventoryManager.GetOrCreate().GetOwned(offer.resource)}\n{(long)offer.resourcesPerTrade * batches} {offer.resource} = {(long)offer.coinsPerTrade * batches} coins";
        if (quantityText != null) quantityText.text = batches.ToString();
        if (tradeButton != null) tradeButton.interactable = merchant.CanInteract && max >= batches;
    }
}
