using System;
using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class NecromancerBoss : MonoBehaviour
{
    [SerializeField] private int maxHealth = 500;
    [SerializeField] private Animator animator;
    [SerializeField] private Transform rightMagicPoint, groundPoint;
    [SerializeField] private DarkMagicProjectile boltPrefab;
    [SerializeField] private CursedGround groundPrefab;
    [SerializeField] private float preferredDistance = 6f, retreatDistance = 3f, attackRange = 12f;
    [SerializeField] private float attackCooldown = 3f, castTimeout = 6f;
    [SerializeField] private int boltDamage = 15, groundDamage = 25;
    [Header("Phase II")]
    [SerializeField, Range(0.1f, 0.9f)] private float summonThreshold = 0.7f;
    [SerializeField] private EnemyEntity minionPrefab;
    [SerializeField] private Transform[] summonPoints;
    [SerializeField] private GameObject soulBarrier;
    [SerializeField] private GameObject summonVFX;
    private readonly System.Collections.Generic.List<EnemyEntity> minions = new System.Collections.Generic.List<EnemyEntity>();
    private bool summonPending, summonCast, summoned, barrierActive;
    public bool IsBarrierActive => barrierActive;
    [Header("Phase III")]
    [SerializeField, Range(0.05f, 0.6f)] private float finalThreshold = 0.3f;
    [SerializeField] private CursedGround pulsePrefab;
    [SerializeField] private int pulseDamage = 30;
    [SerializeField] private float finalAttackCooldown = 1.8f, teleportCooldown = 8f;
    [SerializeField] private Transform[] teleportPoints;
    [SerializeField] private GameObject teleportVFX;
    private bool finalPhase, pulseCast, teleportCast;
    private float teleportLeft;
    private int finalAttackIndex;
    public int Phase => finalPhase ? 3 : (summoned || summonPending ? 2 : 1);
    public int LivingMinions => minions.FindAll(m => m && !m.IsDead).Count;
    [Header("Audio")]
    [SerializeField] private BossAudio bossAudio;
    private NavMeshAgent agent;
    private int health;
    private float cooldown, castTimer;
    private bool casting, released, groundNext, groundCast;
    public int CurrentHealth => health;
    public int MaxHealth => Mathf.Max(1, maxHealth);
    public bool IsDead => health <= 0;
    public event Action OnDeath;
    private void Awake()
    {
        health = MaxHealth;
        if (!bossAudio) bossAudio = GetComponentInChildren<BossAudio>();
        if (soulBarrier) soulBarrier.SetActive(false);
        agent = GetComponent<NavMeshAgent>();
        if (!animator) animator = GetComponentInChildren<Animator>();
        if (!animator) { Debug.LogError("Necromancer: missing Animator", this); enabled = false; }
    }
    private void StopMoving()
    {
        if (agent.isOnNavMesh) { agent.isStopped = true; agent.ResetPath(); }
        if (animator) animator.SetFloat("Speed", 0f);
    }
    private void Update()
    {
        if (IsDead || UIPausePanel.IsPaused || SceneLoader.IsLoading) return;
        Player p = Player.Instance;
        if (!p || !p.IsAlive()) { StopMoving(); casting = false; SetBarrier(false); return; }
        if (barrierActive && LivingMinions == 0 && !summonPending && !summonCast) SetBarrier(false);
        if (!agent.isOnNavMesh) return;
        cooldown = Mathf.Max(0, cooldown - Time.deltaTime);
        teleportLeft = Mathf.Max(0, teleportLeft - Time.deltaTime);
        Vector3 delta = p.transform.position - transform.position; delta.y = 0;
        float distance = delta.magnitude;
        if (casting)
        {
            Face(delta);
            castTimer -= Time.deltaTime;
            if (castTimer <= 0) { Debug.LogWarning("Necromancer: missing cast end event or castTimeout too short", this); FinishCast(); }
            return;
        }
        if (summonPending)
        {
            StopMoving(); Face(delta);
            summonPending = false; summonCast = true;
            casting = true; released = false; castTimer = Mathf.Max(0.5f, castTimeout);
            animator.SetTrigger("SpellCast");
            return;
        }
        if (barrierActive) { StopMoving(); Face(delta); return; }
        if (finalPhase && cooldown <= 0 && teleportLeft <= 0 && distance < retreatDistance && teleportPoints != null && teleportPoints.Length > 0)
        {
            StopMoving(); Face(delta);
            teleportCast = true; casting = true; released = false;
            castTimer = Mathf.Max(0.5f, castTimeout);
            animator.SetTrigger("SpellCast"); return;
        }
        if (cooldown <= 0 && distance <= attackRange && (boltPrefab || groundPrefab || (finalPhase && pulsePrefab)))
        {
            StopMoving(); Face(delta);
            pulseCast = finalPhase && pulsePrefab && (finalAttackIndex++ % 3 == 2 || (!boltPrefab && !groundPrefab));
            groundCast = !pulseCast && groundPrefab && (groundNext || !boltPrefab);
            groundNext = !groundCast;
            casting = true; released = false; castTimer = Mathf.Max(0.5f, castTimeout);
            animator.SetTrigger((groundCast || pulseCast) ? "SpellCast" : "MagicAttack");
            return;
        }
        Vector3 target = transform.position;
        if (distance > preferredDistance + 1f) target = p.transform.position - delta.normalized * preferredDistance;
        else if (distance < retreatDistance && distance > 0.01f) target = transform.position - delta.normalized * 3f;
        if ((target - transform.position).sqrMagnitude > 0.01f && NavMesh.SamplePosition(target, out NavMeshHit hit, 2f, agent.areaMask))
        {
            var path = new NavMeshPath();
            if (agent.CalculatePath(hit.position, path) && path.status == NavMeshPathStatus.PathComplete)
            { agent.isStopped = false; agent.SetPath(path); animator.SetFloat("Speed", agent.velocity.magnitude); return; }
        }
        StopMoving(); Face(delta);
    }
    private void Face(Vector3 delta)
    {
        if (delta.sqrMagnitude > 0.001f) transform.rotation = Quaternion.RotateTowards(transform.rotation, Quaternion.LookRotation(delta), 720f * Time.deltaTime);
    }
    public void ReleaseMagic()
    {
        Player p = Player.Instance;
        if (!casting || released || IsDead || !p || !p.IsAlive() || UIPausePanel.IsPaused || SceneLoader.IsLoading) return;
        released = true;
        if (summonCast) { SpawnMinions(); return; }
        if (teleportCast) { Teleport(p); return; }
        if (pulseCast && pulsePrefab)
        {
            Vector3 origin = groundPoint ? groundPoint.position : transform.position;
            Instantiate(pulsePrefab, origin + Vector3.up * 0.05f, Quaternion.identity).Initialize(this, pulseDamage);
            if (bossAudio) bossAudio.PlayPulse();
            return;
        }
        if (groundCast && groundPrefab)
        {
            if (NavMesh.SamplePosition(p.transform.position, out NavMeshHit hit, 2f, agent.areaMask))
            {
                Instantiate(groundPrefab, hit.position + Vector3.up * 0.05f, Quaternion.identity).Initialize(this, groundDamage);
                if (bossAudio) bossAudio.PlayGround();
            }
        }
        else if (boltPrefab)
        {
            Vector3 origin = rightMagicPoint ? rightMagicPoint.position : transform.position + Vector3.up;
            Vector3 direction = p.transform.position + Vector3.up - origin;
            if (direction.sqrMagnitude > 0.001f)
            {
                Instantiate(boltPrefab, origin, Quaternion.LookRotation(direction)).Initialize(this, direction.normalized, boltDamage);
                if (bossAudio) bossAudio.PlayBolt();
            }
        }
    }
    public void FinishCast()
    {
        if (!casting) return;
        if (summonCast)
        {
            if (!released) SpawnMinions();
            summonCast = false;
            if (LivingMinions == 0) SetBarrier(false);
        }
        if (teleportCast) teleportLeft = Mathf.Max(0.1f, teleportCooldown);
        pulseCast = false; teleportCast = false;
        casting = false; cooldown = Mathf.Max(0.1f, finalPhase ? finalAttackCooldown : attackCooldown);
        animator.ResetTrigger("MagicAttack"); animator.ResetTrigger("SpellCast");
    }
    private void Teleport(Player player)
    {
        if (!agent.isOnNavMesh || teleportPoints == null) return;
        Vector3 best = transform.position;
        float bestDistance = Mathf.Max(preferredDistance, Vector3.Distance(best, player.transform.position));
        bool found = false;
        foreach (Transform point in teleportPoints)
        {
            if (!point || !NavMesh.SamplePosition(point.position, out NavMeshHit hit, 1f, agent.areaMask)) continue;
            float distance = Vector3.Distance(hit.position, player.transform.position);
            if (distance <= bestDistance) continue;
            var path = new NavMeshPath();
            if (!agent.CalculatePath(hit.position, path) || path.status != NavMeshPathStatus.PathComplete) continue;
            best = hit.position; bestDistance = distance; found = true;
        }
        if (!found) return;
        Vector3 old = transform.position;
        if (!agent.Warp(best)) return;
        if (bossAudio) bossAudio.PlayTeleport(old, transform.position);
        StopMoving();
        if (teleportVFX)
        {
            Destroy(Instantiate(teleportVFX, old, Quaternion.identity), 5f);
            Destroy(Instantiate(teleportVFX, transform.position, Quaternion.identity), 5f);
        }
    }
    private void SetBarrier(bool active)
    {
        if (barrierActive != active && bossAudio) bossAudio.PlayBarrier(active);
        barrierActive = active;
        if (soulBarrier) soulBarrier.SetActive(active);
    }
    private void SpawnMinions()
    {
        if (!minionPrefab || summonPoints == null)
        { Debug.LogWarning("Necromancer: missing minion prefab or summon points", this); return; }
        foreach (Transform point in summonPoints)
        {
            if (!point || !NavMesh.SamplePosition(point.position, out NavMeshHit hit, 2f, agent.areaMask)) continue;
            var path = new NavMeshPath();
            if (!agent.CalculatePath(hit.position, path) || path.status != NavMeshPathStatus.PathComplete) continue;
            EnemyEntity minion = Instantiate(minionPrefab, hit.position, point.rotation);
            minion.SuppressLoot();
            minions.Add(minion);
            if (LevelManager.Instance) LevelManager.Instance.RegisterEnemy(minion);
            if (summonVFX) Destroy(Instantiate(summonVFX, hit.position, Quaternion.identity), 5f);
        }
        if (LivingMinions > 0 && bossAudio) bossAudio.PlaySummon();
        if (LivingMinions == 0) Debug.LogWarning("Necromancer: no minions spawned; barrier will end", this);
    }
    public bool TakeDamage(int damage)
    {
        if (IsDead || damage <= 0 || barrierActive) return false;
        int nextHealth = Mathf.Max(0, health - damage);
        int threshold = Mathf.Clamp(Mathf.CeilToInt(MaxHealth * summonThreshold), 1, MaxHealth);
        if (!summoned && nextHealth <= threshold)
        {
            health = threshold;
            if (bossAudio) bossAudio.PlayHurt();
            summoned = true; summonPending = true;
            SetBarrier(true);
            return true;
        }
        int finalHP = Mathf.Clamp(Mathf.CeilToInt(MaxHealth * Mathf.Min(finalThreshold, summonThreshold - 0.01f)), 1, MaxHealth);
        if (!finalPhase && summoned && nextHealth <= finalHP)
        {
            finalPhase = true;
            nextHealth = finalHP;
        }
        health = nextHealth;
        if (bossAudio) { if (IsDead) bossAudio.PlayDeath(); else bossAudio.PlayHurt(); }
        if (IsDead)
        {
            casting = false; StopMoving(); agent.enabled = false;
            foreach (Collider c in GetComponentsInChildren<Collider>()) c.enabled = false;
            if (animator) { animator.ResetTrigger("MagicAttack"); animator.ResetTrigger("SpellCast"); animator.SetBool("IsDead", true); animator.SetTrigger("Die"); }
            OnDeath?.Invoke();
        }
        return true;
    }
}
