using UnityEngine;

public class CurrencyManager : MonoBehaviour
{
    public static CurrencyManager Instance { get; private set; }
    public int Coins { get; private set; }
    public static CurrencyManager GetOrCreate()
    {
        return Instance != null ? Instance : new GameObject("CurrencyManager").AddComponent<CurrencyManager>();
    }
    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }
    private void OnDestroy() { if (Instance == this) Instance = null; }
    public void RestoreCoins(int value) { Coins = Mathf.Max(0, value); }
    public void ResetProgress() { Coins = 0; }
    public bool CanAfford(int amount) => amount >= 0 && Coins >= amount;
    public bool CanAdd(int amount) => amount >= 0 && amount <= int.MaxValue - Coins;
    public bool AddCoins(int amount)
    {
        if (!CanAdd(amount)) return false;
        Coins += amount;
        Debug.Log($"Coins +{amount}; balance: {Coins}");
        return true;
    }
    public bool TrySpend(int amount)
    {
        if (!CanAfford(amount)) return false;
        Coins -= amount;
        return true;
    }
}
