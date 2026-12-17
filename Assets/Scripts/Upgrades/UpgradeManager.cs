using UnityEngine;
using System;
public class UpgradeManager : MonoBehaviour
{
    public static UpgradeManager Instance { get; private set; }
    [Serializable]
    public class Definition
    {
        public UpgradeType type;
        [Min(0)] public float bonusPerLevel;
        [Min(1)] public int basePrice = 5;
        [Min(0)] public int priceIncrease = 5;
        [Min(1)] public int maxLevel = 5;
    }
    private Definition[] definitions = Defaults();
    private readonly int[] levels = new int[4];
    public static Definition[] Defaults() => new Definition[] {
        new Definition { type=UpgradeType.MaxHealth, bonusPerLevel=10, basePrice=5 },
        new Definition { type=UpgradeType.AttackDamage, bonusPerLevel=.2f, basePrice=10 },
        new Definition { type=UpgradeType.UltimateDuration, bonusPerLevel=2, basePrice=8 },
        new Definition { type=UpgradeType.UltimateDamage, bonusPerLevel=.2f, basePrice=12 }
    };
    public static UpgradeManager GetOrCreate() => Instance != null ? Instance : new GameObject("UpgradeManager").AddComponent<UpgradeManager>();
    private void Awake() { if (Instance != null && Instance != this) { Destroy(gameObject); return; } Instance = this; DontDestroyOnLoad(gameObject); }
    private void OnDestroy() { if (Instance == this) Instance = null; }
    public int[] ExportLevels() => (int[])levels.Clone();
    public void RestoreLevels(int[] values) { Array.Copy(values, levels, levels.Length); }
    public void ResetProgress() { Array.Clear(levels, 0, levels.Length); definitions = Defaults(); }
    public void Configure(Definition[] source)
    {
        if (source == null) return;
        foreach (var d in source) if (d != null && Enum.IsDefined(typeof(UpgradeType), d.type) && d.basePrice > 0 && d.priceIncrease >= 0 && d.maxLevel > 0 && d.bonusPerLevel >= 0 && !float.IsInfinity(d.bonusPerLevel)) definitions[(int)d.type] = d;
    }
    public Definition GetDefinition(UpgradeType type) => definitions[(int)type];
    public int Level(UpgradeType type) => levels[(int)type];
    public float Bonus(UpgradeType type) => Level(type) * GetDefinition(type).bonusPerLevel;
    public int Price(UpgradeType type) { var d = GetDefinition(type); return (int)Math.Min(int.MaxValue, (long)d.basePrice + (long)d.priceIncrease * Level(type)); }
    public bool TryUpgrade(UpgradeType type)
    {
        if (!Enum.IsDefined(typeof(UpgradeType), type) || LevelManager.Instance != null || Level(type) >= GetDefinition(type).maxLevel) return false;
        if (!CurrencyManager.GetOrCreate().TrySpend(Price(type))) return false;
        levels[(int)type]++;
        SaveSystem.Save();
        Debug.Log($"Upgrade: {type}, level {Level(type)}");
        return true;
    }
}
