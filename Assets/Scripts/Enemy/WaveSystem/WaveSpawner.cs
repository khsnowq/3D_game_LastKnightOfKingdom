
using UnityEngine;
using UnityEngine.AI;
using System.Collections;

public class WaveSpawner : MonoBehaviour
{
    [Header("Waves")]
    [SerializeField] private Wave[] waves;
    [SerializeField] private float timeBetweenWaves = 5f;

    [Header("Spawn Points")]
    [SerializeField] private Transform[] spawnPoints;
    [SerializeField] private float navMeshSearchRadius = 1f;

    private int _currentWaveIndex = 0;
    private bool _allWavesDone = false;
    private bool _spawnFailed = false;

    public bool AllWavesDone => _allWavesDone;
    public int CurrentWaveIndex => _currentWaveIndex;
    public int TotalWaves => waves == null ? 0 : waves.Length;

    private void Start()
    {
        if (LevelManager.Instance == null)
        {
            Debug.LogError("LevelManager is missing!");
            return;
        }

        if (waves == null || waves.Length == 0 ||
            spawnPoints == null || spawnPoints.Length == 0)
        {
            Debug.LogError("Configure waves and spawn points!");
            return;
        }

        StartCoroutine(RunWaves());
    }

    private IEnumerator RunWaves()
    {
        yield return new WaitForSeconds(1f);

        while (_currentWaveIndex < waves.Length)
        {
            Wave currentWave = waves[_currentWaveIndex];

            yield return StartCoroutine(
                SpawnWave(currentWave)
            );

            if (_spawnFailed)
                yield break;

            yield return new WaitUntil(
                () => LevelManager.Instance.AliveEnemyCount == 0
            );

            Debug.Log(
                $"Wave {_currentWaveIndex + 1} completed!"
            );

            _currentWaveIndex++;

            if (_currentWaveIndex < waves.Length)
            {
                Debug.Log(
                    $"Next wave in {timeBetweenWaves} seconds"
                );

                yield return new WaitForSeconds(
                    timeBetweenWaves
                );
            }
        }

        _allWavesDone = true;

        Debug.Log("All waves finished!");

        LevelManager.Instance.OnAllWavesFinished();
    }

    private IEnumerator SpawnWave(Wave wave)
    {
        if (wave == null || wave.enemyPrefab == null ||
            wave.count <= 0 || wave.rate <= 0f)
        {
            Debug.LogError("Invalid wave configuration!");
            _spawnFailed = true;
            yield break;
        }

        EnemyEntity prefabEntity =
            wave.enemyPrefab.GetComponent<EnemyEntity>();

        NavMeshAgent prefabAgent =
            wave.enemyPrefab.GetComponent<NavMeshAgent>();

        if (prefabEntity == null || prefabAgent == null)
        {
            Debug.LogError(
                "Enemy prefab needs EnemyEntity and NavMeshAgent!"
            );

            _spawnFailed = true;
            yield break;
        }

        NavMeshQueryFilter filter = new NavMeshQueryFilter
        {
            agentTypeID = prefabAgent.agentTypeID,
            areaMask = prefabAgent.areaMask
        };

        Debug.Log($"Wave started: {wave.name}");

        for (int i = 0; i < wave.count; i++)
        {
            bool spawned = false;

            int startIndex =
                Random.Range(0, spawnPoints.Length);

            for (int j = 0; j < spawnPoints.Length; j++)
            {
                int index =
                    (startIndex + j) % spawnPoints.Length;

                Transform spawnPoint = spawnPoints[index];

                if (spawnPoint == null) continue;

                if (NavMesh.SamplePosition(
                    spawnPoint.position,
                    out NavMeshHit hit,
                    navMeshSearchRadius,
                    filter))
                {
                    GameObject enemyGO = Instantiate(
                        wave.enemyPrefab,
                        hit.position,
                        spawnPoint.rotation
                    );

                    EnemyEntity enemy =
                        enemyGO.GetComponent<EnemyEntity>();

                    LevelManager.Instance.RegisterEnemy(enemy);

                    spawned = true;

                    break;
                }
            }

            if (!spawned)
            {
                Debug.LogError(
                    "No valid spawn point on NavMesh!"
                );

                _spawnFailed = true;
                yield break;
            }

            if (i < wave.count - 1)
            {
                yield return new WaitForSeconds(
                    1f / wave.rate
                );
            }
        }
    }
}
