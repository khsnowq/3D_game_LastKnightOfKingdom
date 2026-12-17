using System;
using UnityEngine;

[RequireComponent(typeof(EnemyAI))]
public class EnemyEntity : MonoBehaviour
{
    [SerializeField] private EnemySO enemySO;
    [SerializeField] private float destroyDelay = 5f;
    [SerializeField] private LootPickup lootPrefab;
    [SerializeField, Range(0f, 1f)] private float lootChance = 0.5f;
    [SerializeField] private Transform lootSpawnPoint;

    public event EventHandler OnTakeHit;
    public event EventHandler OnDeath;

    private int currentHealth;
    private EnemyAI enemyAI;
    private Collider attackCollider;

    private bool hasHitPlayer;
    private bool isDead;


    public void SuppressLoot() { lootChance = 0f; lootPrefab = null; }

    public bool IsDead => isDead;
    public int CurrentHealth => currentHealth;
    public int MaxHealth => enemySO.maxHealth;

    private void Awake()
    {
        currentHealth = enemySO.maxHealth;

        enemyAI = GetComponent<EnemyAI>();

        Transform hitbox = transform.Find("AttackHitbox");

        if (hitbox != null)
            attackCollider = hitbox.GetComponent<Collider>();

        if (attackCollider != null)
        {
            attackCollider.enabled = false;
        }
        else
        {
            Debug.LogError("EnemyEntity: AttackHitbox не найден!");
        }
    }


    public void AttackColliderTurnOn()
    {
        if (isDead) return;

        hasHitPlayer = false;

        if (attackCollider != null)
        {
            attackCollider.enabled = true;
            Debug.Log("Enemy AttackHitbox включён");
        }
    }

    public void AttackColliderTurnOff()
    {
        if (attackCollider != null)
        {
            attackCollider.enabled = false;
            Debug.Log("Enemy AttackHitbox выключен");
        }
    }

    private void OnTriggerStay(Collider other)
    {
        if (isDead || hasHitPlayer) return;

        if (attackCollider == null ||
            !attackCollider.enabled) return;

        if (other.isTrigger) return;

        Player player = other.GetComponentInParent<Player>();

        if (player == null) return;

        if (!player.IsAlive()) return;

        if (!Physics.ComputePenetration(
            attackCollider,
            attackCollider.transform.position,
            attackCollider.transform.rotation,
            other,
            other.transform.position,
            other.transform.rotation,
            out _,
            out _))
        {
            return;
        }

        hasHitPlayer = true;

        Debug.Log("Enemy AttackHitbox коснулся игрока");

        player.TakeDamage(transform, enemySO.damage);
    }

    public void TakeDamage(int damage)
    {
        if (isDead) return;

        Debug.Log($"Враг получил урон: {damage}, HP до: {currentHealth}");

        currentHealth = Mathf.Max(0, currentHealth - damage);

        Debug.Log($"HP врага: {currentHealth}");

        OnTakeHit?.Invoke(this, EventArgs.Empty);

        if (currentHealth <= 0)
        {
            isDead = true;

            AttackColliderTurnOff();

            enemyAI.SetDeathState();

            if (lootPrefab != null && UnityEngine.Random.value < lootChance)
            {
                Vector3 position = lootSpawnPoint != null ? lootSpawnPoint.position : transform.position;
                Instantiate(lootPrefab, position, Quaternion.identity);
            }

            OnDeath?.Invoke(this, EventArgs.Empty);

            foreach (Collider col in GetComponentsInChildren<Collider>())
            {
                col.enabled = false;
            }

            Destroy(gameObject, destroyDelay);

        }
    }
}
