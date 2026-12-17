using UnityEngine;
using TMPro;

public class InventoryUI : MonoBehaviour
{
    [SerializeField] private GameObject inventoryPanel;
    [SerializeField] private TMP_Text[] resourceTexts = new TMP_Text[6];
    private void Start()
    {
        if (inventoryPanel != null) inventoryPanel.SetActive(false);
    }
    public void ToggleInventory()
    {
        if (inventoryPanel != null) inventoryPanel.SetActive(!inventoryPanel.activeSelf);
        Refresh();
    }
    public void CloseInventory()
    {
        if (inventoryPanel != null) inventoryPanel.SetActive(false);
    }
    private void LateUpdate()
    {
        if (inventoryPanel != null && inventoryPanel.activeInHierarchy) Refresh();
    }
    private void Refresh()
    {
        var inventory = InventoryManager.GetOrCreate();
        for (int i = 0; i < Mathf.Min(System.Enum.GetValues(typeof(ResourceType)).Length, resourceTexts.Length); i++)
        {
            if (resourceTexts[i] == null) continue;
            var type = (ResourceType)i;
            int owned = inventory.GetOwned(type), pending = inventory.GetPending(type);
            resourceTexts[i].text = pending > 0 ? $"{owned} (+{pending})" : owned.ToString();
        }
    }
}
