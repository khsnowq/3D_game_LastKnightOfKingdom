using UnityEngine;

public class DestructibleObject : MonoBehaviour
{
    [Header("Health")]
    [SerializeField] private int maxHealth = 1;

    [Header("VFX")]
    [SerializeField] private GameObject destroyVFX;
    [SerializeField] private Transform spawnPoint;

    [Header("Rewards")]
    [SerializeField] private GameObject lootPrefab;
    [SerializeField] private int healthAmount = 5;
    [SerializeField] private int ultimateChargeAmount = 1;

    [Header("Reward Weights")]
    [SerializeField, Min(0f)] private float lootWeight = 50f;
    [SerializeField, Min(0f)] private float healthWeight = 30f;
    [SerializeField, Min(0f)] private float ultimateWeight = 20f;

    private int currentHealth;
    private bool isDestroyed;

    private void Awake()
    {
        currentHealth = maxHealth;
    }

    public void TakeDamage(int damage)
    {
        if (isDestroyed || damage <= 0) return;

        currentHealth -= damage;

        if (currentHealth <= 0)
        {
            DestroyObject();
        }
    }

    private void GiveReward(Vector3 position)
    {
        Player player = Player.Instance;

        float loot = lootPrefab != null ? lootWeight : 0f;

        float health = player != null && player.IsAlive()
            ? healthWeight : 0f;

        float ultimate = player != null && player.IsAlive()
            ? ultimateWeight : 0f;

        float totalWeight = loot + health + ultimate;

        if (totalWeight <= 0f) return;

        float randomValue = Random.value * totalWeight;

        if (loot > 0f && randomValue < loot)
        {
            Instantiate(
                lootPrefab,
                position,
                Quaternion.identity
            );

            Debug.Log("Loot dropped!");
        }
        else if (health > 0f && randomValue < loot + health)
        {
            player.RestoreHealth(healthAmount);

            Debug.Log($"+{healthAmount} HP");
        }
        else if (ultimate > 0f)
        {
            player.AddUltimateCharge(ultimateChargeAmount);

            Debug.Log($"+{ultimateChargeAmount} Ultimate");
        }
        else if (health > 0f)
        {
            player.RestoreHealth(healthAmount);
        }
        else if (loot > 0f)
        {
            Instantiate(
                lootPrefab,
                position,
                Quaternion.identity
            );
        }
    }

    private void DestroyObject()
    {
        if (isDestroyed) return;

        isDestroyed = true;

        Vector3 position = spawnPoint != null
            ? spawnPoint.position
            : transform.position;

        if (destroyVFX != null)
        {
            Instantiate(
                destroyVFX,
                position,
                Quaternion.identity
            );
        }

        GiveReward(position);

        Destroy(gameObject);
    }
}
