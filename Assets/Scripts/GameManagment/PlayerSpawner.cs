using UnityEngine;

[DefaultExecutionOrder(-1000)]
public class PlayerSpawner : MonoBehaviour
{
    [SerializeField] private Player playerPrefab;
    private void Awake()
    {
        if (playerPrefab == null) { Debug.LogError("PlayerSpawner: assign Player Prefab", this); return; }
        if (FindFirstObjectByType<Player>() != null)
        {
            Debug.LogError("PlayerSpawner: remove the existing scene Player", this);
            return;
        }
        Instantiate(playerPrefab, transform.position, transform.rotation);
    }
}
