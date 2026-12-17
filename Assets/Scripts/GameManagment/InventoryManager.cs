using UnityEngine;
using UnityEngine.SceneManagement;
using System;

public class InventoryManager : MonoBehaviour
{
    public static InventoryManager Instance { get; private set; }
    private readonly int[] owned = new int[Enum.GetValues(typeof(ResourceType)).Length];
    private readonly int[] pending = new int[Enum.GetValues(typeof(ResourceType)).Length];
    public static InventoryManager GetOrCreate()
    {
        if (Instance != null) return Instance;
        return new GameObject("InventoryManager").AddComponent<InventoryManager>();
    }
    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }
    private void OnDestroy() { if (Instance == this) Instance = null; }
    public int GetOwned(ResourceType type) => owned[(int)type];
    public int GetPending(ResourceType type) => pending[(int)type];
    public bool TryCollect(ResourceType type, int amount)
    {
        var level = LevelManager.Instance;
        var session = GameSession.GetOrCreate();
        int index = (int)type;
        if (amount <= 0 || index < 0 || index >= owned.Length || level == null || Player.Instance == null || !Player.Instance.IsAlive()) return false;
        string scene = SceneManager.GetActiveScene().name;
        if (level.IsLevelCompleted)
        {
            if (session.LastCompletedScene != scene) return false;
            if (amount > int.MaxValue - owned[index]) return false;
            owned[index] += amount;
            SaveSystem.Save();
        }
        else
        {
            session.InitializeProgress(scene);
            if (session.IsCampaignCompleted || session.CurrentLevelScene != scene) return false;
            if (amount > int.MaxValue - owned[index] - pending[index]) return false;
            pending[index] += amount;
        }
        return true;
    }
    public int[] ExportOwned() => (int[])owned.Clone();
    public void RestoreOwned(int[] values) { ResetProgress(); Array.Copy(values, owned, owned.Length); }
    public void ResetProgress() { Array.Clear(owned, 0, owned.Length); DiscardAttempt(); }
    public void CommitAttempt()
    {
        for (int i = 0; i < owned.Length; i++) owned[i] += pending[i];
        DiscardAttempt();
    }
    public void DiscardAttempt() => Array.Clear(pending, 0, pending.Length);
    public bool TryRemove(ResourceType type, int amount)
    {
        int i = (int)type;
        if (amount <= 0 || owned[i] < amount) return false;
        owned[i] -= amount;
        return true;
    }
}
