
using UnityEngine;
using System;
using System.Collections.Generic;

public class LevelManager : MonoBehaviour
{
    public static LevelManager Instance { get; private set; }

    [Header("Level Settings")]
    [SerializeField] private bool hasWaveSpawner = true;

    private List<EnemyEntity> _aliveEnemies =
        new List<EnemyEntity>();

    private List<EnemyEntity> _killedEnemies =
        new List<EnemyEntity>();

    private NecromancerBoss[] bosses;
    private bool _levelStarted;
    private bool _allWavesDone;
    private bool _levelCompleted;

    public int AliveEnemyCount => _aliveEnemies.Count;
    public bool IsLevelCompleted => _levelCompleted;

    public event Action OnLevelCompleted;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        _allWavesDone = !hasWaveSpawner;

        InitializeLevel();
    }

    private void InitializeLevel()
    {
        EnemyEntity[] sceneEnemies =
            FindObjectsByType<EnemyEntity>(
                FindObjectsSortMode.None
            );

        foreach (EnemyEntity enemy in sceneEnemies)
        {
            RegisterEnemy(enemy);
        }

        bosses = FindObjectsByType<NecromancerBoss>(FindObjectsSortMode.None);
        foreach (var boss in bosses) boss.OnDeath += TryCompleteLevel;
        _levelStarted = true;

        Debug.Log(
            $"Level started. Enemies: {AliveEnemyCount}"
        );

        TryCompleteLevel();
    }

    public void RegisterEnemy(EnemyEntity enemy)
    {
        if (enemy == null ||
            _aliveEnemies.Contains(enemy)) return;

        _aliveEnemies.Add(enemy);

        enemy.OnDeath += OnEnemyDied;
    }

    private void OnEnemyDied(object sender, EventArgs e)
    {
        if (sender is EnemyEntity enemy)
        {
            if (!_aliveEnemies.Remove(enemy)) return;

            _killedEnemies.Add(enemy);

            enemy.OnDeath -= OnEnemyDied;

            Debug.Log(
                $"Enemy killed. Remaining: {AliveEnemyCount}"
            );
        }

        TryCompleteLevel();
    }

    public void OnAllWavesFinished()
    {
        _allWavesDone = true;

        TryCompleteLevel();
    }

    private void TryCompleteLevel()
    {
        if (_levelCompleted) return;
        if (!_levelStarted) return;
        if (!_allWavesDone) return;
        if (_aliveEnemies.Count > 0) return;
        if (bosses != null)
            foreach (var boss in bosses)
                if (boss != null && !boss.IsDead) return;
        if (Player.Instance != null && !Player.Instance.IsAlive()) return;

        LevelCompleted();
    }

    private void LevelCompleted()
    {
        _levelCompleted = true;

        Debug.Log("LEVEL COMPLETED!");

        OnLevelCompleted?.Invoke();
    }

    private void OnDestroy()
    {
        if (bosses != null) foreach (var boss in bosses) if (boss != null) boss.OnDeath -= TryCompleteLevel;
        foreach (EnemyEntity enemy in _aliveEnemies)
        {
            if (enemy != null)
                enemy.OnDeath -= OnEnemyDied;
        }

        if (Instance == this)
            Instance = null;
    }
}
