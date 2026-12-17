using UnityEngine;
using UnityEngine.SceneManagement;

public class GameSession : MonoBehaviour
{
    public static GameSession Instance { get; private set; }
    public bool HasActiveGame { get; private set; }
    public void BeginGame() { HasActiveGame = true; }
    public void ResetProgress()
    {
        CurrentLevelScene = LastCompletedScene = null;
        CurrentLevelIndex = 0; IsCampaignCompleted = false; HasActiveGame = true;
        InventoryManager.GetOrCreate().ResetProgress();
        CurrencyManager.GetOrCreate().ResetProgress();
        UpgradeManager.GetOrCreate().ResetProgress();
        SaveSystem.Save();
    }
    public void RestoreProgress(SaveData data)
    {
        HasActiveGame = true;
        CurrentLevelScene = string.IsNullOrEmpty(data.currentScene) ? null : data.currentScene;
        LastCompletedScene = string.IsNullOrEmpty(data.lastScene) ? null : data.lastScene;
        CurrentLevelIndex = data.completedCount;
        IsCampaignCompleted = data.campaignCompleted;
    }
    public string CurrentLevelScene { get; private set; }
    public string LastCompletedScene { get; private set; }
    public int CurrentLevelIndex { get; private set; }
    public bool IsCampaignCompleted { get; private set; }

    public void InitializeProgress(string firstLevel)
    {
        HasActiveGame = true;
        if (CurrentLevelScene == null && !IsCampaignCompleted)
        { CurrentLevelScene = firstLevel; SaveSystem.Save(); }
    }

    public bool CompleteLevel(string completedScene, string nextScene, int coinReward = 0)
    {
        InitializeProgress(completedScene);
        if (IsCampaignCompleted || CurrentLevelScene != completedScene) return false;
        if (!string.IsNullOrWhiteSpace(nextScene) &&
            (nextScene == completedScene || !Application.CanStreamedLevelBeLoaded(nextScene)))
        {
            Debug.LogError($"Invalid next level: {nextScene}");
            return false;
        }
        InventoryManager.GetOrCreate().CommitAttempt();
        CurrencyManager.GetOrCreate().AddCoins(Mathf.Max(0, coinReward));
        LastCompletedScene = completedScene;
        CurrentLevelIndex++;
        IsCampaignCompleted = string.IsNullOrWhiteSpace(nextScene);
        CurrentLevelScene = IsCampaignCompleted ? null : nextScene;
        SaveSystem.Save();
        Debug.Log($"Progress: {CurrentLevelIndex} completed; next: {CurrentLevelScene ?? "none"}");
        return true;
    }
    public static GameSession GetOrCreate()
    {
        if (Instance != null) return Instance;
        return new GameObject("GameSession").AddComponent<GameSession>();
    }
    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }
    private void OnDestroy() { if (Instance == this) Instance = null; }
    public void Apply(Player player)
    {
        if (player != null) player.ApplySessionCharge(0f);
    }
    public void Load(string scene, Player player, bool retry = false)
    {
        if (SceneLoader.IsLoading) return;
        if (string.IsNullOrWhiteSpace(scene) || !Application.CanStreamedLevelBeLoaded(scene))
        { Debug.LogError($"Invalid destination: {scene}"); return; }
        if (!SceneLoader.TryLoad(scene)) return;
        Debug.Log($"Session {GetInstanceID()}: loading {scene}, next={CurrentLevelScene}, completed={CurrentLevelIndex}");
        InventoryManager.GetOrCreate().DiscardAttempt();

    }
}
