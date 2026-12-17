using UnityEngine;
using System.Collections.Generic;

public class AttackHitbox : MonoBehaviour
{
    private Collider hitCollider;
    private PlayerCombat playerCombat;

    private int currentDamage = 5;
    private readonly HashSet<NecromancerBoss> hitBosses = new HashSet<NecromancerBoss>();

    private HashSet<EnemyEntity> hitEnemies =
        new HashSet<EnemyEntity>();

    private HashSet<DestructibleObject> hitObjects =
        new HashSet<DestructibleObject>();

    private void Awake()
    {
        hitCollider = GetComponent<Collider>();

        Player player = GetComponentInParent<Player>();

        if (player != null)
        {
            playerCombat =
                player.GetComponentInChildren<PlayerCombat>();
        }

        if (hitCollider != null)
            hitCollider.enabled = false;
    }

    public void EnableHitbox(int damage)
    {
        currentDamage = damage;

        hitEnemies.Clear();
        hitBosses.Clear();
        hitObjects.Clear();

        if (hitCollider != null)
            hitCollider.enabled = true;
    }

    public void DisableHitbox()
    {
        if (hitCollider != null)
            hitCollider.enabled = false;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (hitCollider == null ||
            !hitCollider.enabled) return;

        if (other.isTrigger) return;

        NecromancerBoss boss = other.GetComponentInParent<NecromancerBoss>();
        if (boss != null)
        {
            if (!hitBosses.Add(boss)) return;
            Vector3 point = other.ClosestPoint(transform.position);
            if (boss.TakeDamage(currentDamage) && playerCombat != null)
            {
                playerCombat.GetComponentInParent<Player>()?.GetComponentInChildren<CombatVFX>()?.Hit(point);
                playerCombat.RegisterSuccessfulHit();
            }
            return;
        }

        // Атака врага
        EnemyEntity enemy =
     other.GetComponentInParent<EnemyEntity>();

        if (enemy != null)
        {
            if (enemy.IsDead) return;

            if (!hitEnemies.Add(enemy)) return;

            Vector3 point = other.ClosestPoint(transform.position);
            enemy.TakeDamage(currentDamage);
            if (playerCombat != null) playerCombat.GetComponentInParent<Player>()?.GetComponentInChildren<CombatVFX>()?.Hit(point);

            if (playerCombat != null)
            {
                playerCombat.RegisterSuccessfulHit();
            }

            return;
        }

        // Разрушение объекта окружения
        DestructibleObject destructible =
            other.GetComponentInParent<DestructibleObject>();

        if (destructible != null)
        {
            if (!hitObjects.Add(destructible)) return;

            destructible.TakeDamage(currentDamage);
        }
    }
}
