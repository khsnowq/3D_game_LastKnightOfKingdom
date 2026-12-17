using UnityEngine;
using UnityEngine.SceneManagement;
using System;
using TMPro;

public class LevelResultUI : MonoBehaviour
{
    [SerializeField] private LevelManager levelManager;
    [SerializeField] private Player player;
    [SerializeField] private WaveSpawner waveSpawner;
    [SerializeField] private GameObject resultPanel;
    [SerializeField] private TMP_Text resultText;
    [SerializeField] private string dungeonScene = "Dungeon";
    [SerializeField] private string nextLevelScene;
    [SerializeField, Min(0)] private int coinReward = 10;
    [SerializeField] private GameObject nextLevelButton;
    [SerializeField] private GameObject retryButton;
    [SerializeField] private GameObject collectLootButton;
    [SerializeField] private GameObject reopenResultButton;
    private bool victory;
    private bool progressCommitted;
    private bool finished;
    private bool loading;

    private void Start()
    {
        if (levelManager == null) levelManager = LevelManager.Instance;
        if (player == null) player = Player.Instance;
        if (waveSpawner == null) waveSpawner = FindFirstObjectByType<WaveSpawner>();
        GameSession.GetOrCreate().InitializeProgress(SceneManager.GetActiveScene().name);
        if (resultPanel != null) resultPanel.SetActive(false);
        if (reopenResultButton != null) reopenResultButton.SetActive(false);
        if (levelManager != null) levelManager.OnLevelCompleted += HandleVictory;
        if (player != null) player.OnPlayerDeath += HandleDefeat;
        if (player != null && !player.IsAlive()) HandleDefeat(this, EventArgs.Empty);
        else if (levelManager != null && levelManager.IsLevelCompleted) HandleVictory();
    }

    private void HandleVictory()
    {
        if (player != null && !player.IsAlive()) return;
        if (finished) return;
        victory = true;
        var session = GameSession.GetOrCreate();
        progressCommitted = session.CompleteLevel(SceneManager.GetActiveScene().name, nextLevelScene, coinReward);
        ShowResult(!progressCommitted ? "VICTORY - PROGRESS ERROR" : session.IsCampaignCompleted ? "ALL LEVELS COMPLETED" : "VICTORY");
    }

    private void HandleDefeat(object sender, EventArgs e)
    {
        if (finished) return;
        InventoryManager.GetOrCreate().DiscardAttempt();
        if (waveSpawner != null) waveSpawner.StopAllCoroutines();
        ShowResult("DEFEAT");
    }

    private void ShowResult(string message)
    {
        if (finished) return;
        finished = true;
        if (resultText != null) resultText.text = message;
        if (nextLevelButton != null)
            nextLevelButton.SetActive(victory && progressCommitted && !GameSession.GetOrCreate().IsCampaignCompleted);
        if (retryButton != null) retryButton.SetActive(!victory);
        if (collectLootButton != null) collectLootButton.SetActive(victory && progressCommitted);
        if (resultPanel != null) resultPanel.SetActive(true);
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
    }

    public void CollectLoot()
    {
        if (!victory || !progressCommitted || loading || reopenResultButton == null) return;
        if (resultPanel != null) resultPanel.SetActive(false);
        reopenResultButton.SetActive(true);
    }
    public void ReopenResult()
    {
        if (!finished || loading) return;
        if (reopenResultButton != null) reopenResultButton.SetActive(false);
        if (resultPanel != null) resultPanel.SetActive(true);
    }
    public void ReturnToDungeon()
    {
        if (victory && !progressCommitted) return;
        LoadScene(dungeonScene);
    }
    public void RetryLevel()
    {
        if (!victory) LoadScene(SceneManager.GetActiveScene().name);
    }

    public void NextLevel()
    {
        if (victory && progressCommitted && !GameSession.GetOrCreate().IsCampaignCompleted)
            LoadScene(GameSession.GetOrCreate().CurrentLevelScene);
    }

    private void LoadScene(string sceneName)
    {
        if (!finished || loading) return;
        if (string.IsNullOrWhiteSpace(sceneName) || !Application.CanStreamedLevelBeLoaded(sceneName))
        {
            Debug.LogError($"Scene is not in the build: {sceneName}", this);
            return;
        }
        loading = true;
        GameSession.GetOrCreate().Load(sceneName, player, retry: !victory && sceneName == SceneManager.GetActiveScene().name);
    }

    private void OnDestroy()
    {
        if (levelManager != null) levelManager.OnLevelCompleted -= HandleVictory;
        if (player != null) player.OnPlayerDeath -= HandleDefeat;
    }
}
