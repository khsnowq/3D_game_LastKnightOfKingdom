using System;
using System.IO;
using UnityEngine;

[Serializable]
public class SaveData
{
    public int version;
    public string currentScene, lastScene;
    public int completedCount, coins;
    public bool campaignCompleted;
    public int[] resources, upgrades;
}

public static class SaveSystem
{
    public static string SavePath => Path.Combine(Application.persistentDataPath, "savegame.json");
    public static bool HasSave => Read() != null;

    private static bool Valid(SaveData d)
    {
        if (d == null || d.version != 1 || d.coins < 0 || d.completedCount < 0 ||
            d.resources == null || d.resources.Length != Enum.GetValues(typeof(ResourceType)).Length ||
            d.upgrades == null || d.upgrades.Length != Enum.GetValues(typeof(UpgradeType)).Length) return false;
        foreach (int n in d.resources) if (n < 0) return false;
        foreach (int n in d.upgrades) if (n < 0) return false;
        if (d.campaignCompleted && (!string.IsNullOrEmpty(d.currentScene) || d.completedCount == 0)) return false;
        if (d.completedCount > 0 && (string.IsNullOrEmpty(d.lastScene) || (!d.campaignCompleted && string.IsNullOrEmpty(d.currentScene)))) return false;
        if (!string.IsNullOrEmpty(d.currentScene) && !Application.CanStreamedLevelBeLoaded(d.currentScene)) return false;
        return true;
    }
    private static SaveData ReadFile(string path)
    {
        try
        {
            if (!File.Exists(path)) return null;
            var data = JsonUtility.FromJson<SaveData>(File.ReadAllText(path));
            return Valid(data) ? data : null;
        }
        catch (Exception e) { Debug.LogWarning("Save read failed: " + e.Message); return null; }
    }
    private static SaveData Read() => ReadFile(SavePath) ?? ReadFile(SavePath + ".bak");
    public static bool Load()
    {
        var data = Read();
        if (data == null) return false;
        GameSession.GetOrCreate().RestoreProgress(data);
        CurrencyManager.GetOrCreate().RestoreCoins(data.coins);
        InventoryManager.GetOrCreate().RestoreOwned(data.resources);
        UpgradeManager.GetOrCreate().RestoreLevels(data.upgrades);
        Debug.Log("Game loaded: " + SavePath);
        return true;
    }
    public static bool Save()
    {
        var session = GameSession.Instance;
        if (session == null || !session.HasActiveGame) return false;
        var data = new SaveData {
            version = 1, currentScene = session.CurrentLevelScene, lastScene = session.LastCompletedScene,
            completedCount = session.CurrentLevelIndex, campaignCompleted = session.IsCampaignCompleted,
            coins = CurrencyManager.GetOrCreate().Coins, resources = InventoryManager.GetOrCreate().ExportOwned(),
            upgrades = UpgradeManager.GetOrCreate().ExportLevels()
        };
        if (!Valid(data)) { Debug.LogError("Invalid save data; previous save retained."); return false; }
        string path = SavePath, temp = path + ".tmp";
        try
        {
            Directory.CreateDirectory(Application.persistentDataPath);
            File.WriteAllText(temp, JsonUtility.ToJson(data, true));
            if (File.Exists(path))
            {
                if (ReadFile(path) != null) File.Replace(temp, path, path + ".bak");
                else { File.Delete(path); File.Move(temp, path); }
            }
            else File.Move(temp, path);
            Debug.Log("Game saved: " + path);
            return true;
        }
        catch (Exception e) { Debug.LogError("Save failed: " + e.Message); return false; }
    }
}
