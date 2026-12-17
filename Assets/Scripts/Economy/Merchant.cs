using System;
using UnityEngine;

public class Merchant : MonoBehaviour
{
    [Serializable]
    public class Offer
    {
        public ResourceType resource;
        [Min(1)] public int resourcesPerTrade = 1;
        [Min(1)] public int coinsPerTrade = 1;
    }
    [SerializeField]
    private Offer[] offers = {
        new Offer { resource = ResourceType.Stick, resourcesPerTrade = 10 },
        new Offer { resource = ResourceType.Log, resourcesPerTrade = 5 },
        new Offer { resource = ResourceType.RedPetal, resourcesPerTrade = 3 },
        new Offer { resource = ResourceType.BluePetal, resourcesPerTrade = 3 },
        new Offer { resource = ResourceType.BurdockLeaf, resourcesPerTrade = 5 },
        new Offer { resource = ResourceType.Gold, coinsPerTrade = 3 }
    };
    [SerializeField, Min(0.1f)] private float interactionDistance = 3f;
    public Offer[] Offers => offers;
    public bool CanInteract => LevelManager.Instance == null && Player.Instance != null && Player.Instance.IsAlive() && Vector3.Distance(transform.position, Player.Instance.transform.position) <= interactionDistance;
    public int MaxTrades(int index)
    {
        if (index < 0 || index >= offers.Length || offers[index] == null) return 0;
        var o = offers[index];
        if (!Enum.IsDefined(typeof(ResourceType), o.resource) || o.resourcesPerTrade <= 0 || o.coinsPerTrade <= 0) return 0;
        return Mathf.Min(InventoryManager.GetOrCreate().GetOwned(o.resource) / o.resourcesPerTrade, (int.MaxValue - CurrencyManager.GetOrCreate().Coins) / o.coinsPerTrade);
    }
    public bool TryTrade(int index, int batches)
    {
        if (!CanInteract || batches <= 0 || batches > MaxTrades(index)) return false;
        var o = offers[index];
        if (!InventoryManager.GetOrCreate().TryRemove(o.resource, batches * o.resourcesPerTrade)) return false;
        CurrencyManager.GetOrCreate().AddCoins(batches * o.coinsPerTrade);
        SaveSystem.Save();
        return true;
    }
}
