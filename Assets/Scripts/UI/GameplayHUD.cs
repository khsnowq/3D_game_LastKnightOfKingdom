using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GameplayHUD : MonoBehaviour
{
    [Header("Sources")]
    [SerializeField] private Player player;
    [SerializeField] private PlayerCombat combat;
    [SerializeField] private LevelManager levelManager;
    [SerializeField] private WaveSpawner waveSpawner;

    [Header("Player HUD")]
    [SerializeField] private Slider healthBar;
    [SerializeField] private TMP_Text healthText;
    [SerializeField] private Slider ultimateBar;
    [SerializeField] private TMP_Text ultimateText;
    [SerializeField] private TMP_Text comboText;
    [SerializeField] private GameObject comboRoot;

    [Header("Level HUD")]
    [SerializeField] private TMP_Text waveText;
    [SerializeField] private TMP_Text enemyText;

    private void Start()
    {
        if (player == null) player = Player.Instance;
        if (combat == null && player != null)
            combat = player.GetComponentInChildren<PlayerCombat>();
        if (levelManager == null) levelManager = LevelManager.Instance;
        if (waveSpawner == null) waveSpawner = FindFirstObjectByType<WaveSpawner>();
    }

    private void LateUpdate()
    {
        if (player != null)
        {
            SetBar(healthBar, player.CurrentHealth, player.MaxHealth);
            if (healthText != null)
                healthText.text = $"{player.CurrentHealth:0} / {player.MaxHealth:0}";

            bool active = player.IsUltimateActive && player.IsAlive();
            SetBar(ultimateBar,
                active ? player.UltimateTimeRemaining : player.CurrentUltimateCharge,
                active ? player.UltimateDuration : player.MaxUltimateCharge);

            if (ultimateText != null)
            {
                if (!player.IsAlive()) ultimateText.text = "";
                else if (active) ultimateText.text = $"ULTIMATE: {player.UltimateTimeRemaining:0.0}s";
                else if (player.CurrentUltimateCharge >= player.MaxUltimateCharge)
                    ultimateText.text = "ULTIMATE READY [Q]";
                else ultimateText.text = $"{player.CurrentUltimateCharge:0} / {player.MaxUltimateCharge:0}";
            }
        }

        int combo = combat != null && player != null && player.IsAlive() ? combat.SuccessfulComboHits : 0;
        if (comboText != null) comboText.text = combo > 0 ? $"COMBO {combo}/3" : "";
        if (comboRoot != null && comboRoot.activeSelf != (combo > 0))
            comboRoot.SetActive(combo > 0);

        if (waveText != null)
        {
            if (levelManager != null && levelManager.IsLevelCompleted)
                waveText.text = "LEVEL COMPLETED";
            else if (waveSpawner != null && waveSpawner.TotalWaves > 0)
                waveText.text = $"WAVE {Mathf.Min(waveSpawner.CurrentWaveIndex + 1, waveSpawner.TotalWaves)}/{waveSpawner.TotalWaves}";
            else waveText.text = "";
        }

        if (enemyText != null)
            enemyText.text = levelManager != null ? $"Enemies alive: {levelManager.AliveEnemyCount}" : "";
    }

    private static void SetBar(Slider bar, float value, float maximum)
    {
        if (bar == null) return;
        bar.minValue = 0f;
        bar.maxValue = Mathf.Max(0.001f, maximum);
        bar.value = value;
    }
}
