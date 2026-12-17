using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerCombat : MonoBehaviour
{
    private Animator animator;
    private AttackHitbox attackHitbox;
    private Player player;
    private PlayerBlock shieldBlock;
    private CombatVFX effects;
    public bool IsAttacking => isAttacking;

    [Header("Combo Settings")]
    [SerializeField] private int[] comboDamage = { 5, 7, 10 };
    [SerializeField] private float inputBufferTime = 0.35f;

    [Header("Ultimate Settings")]
    [SerializeField] private float ultimateDamageMultiplier = 2f;

    private int currentCombo;
    private int successfulComboHits;
    public int SuccessfulComboHits => successfulComboHits;

    private bool isAttacking;
    private bool comboWindowOpen;
    private bool nextAttackQueued;

    private float bufferedAttackTime = float.NegativeInfinity;

    private bool hitRegisteredThisAttack;
    private bool usedUltimate;

    public float UltimateDamageMultiplier => ultimateDamageMultiplier + UpgradeManager.GetOrCreate().Bonus(UpgradeType.UltimateDamage);
    public int GetAttackDamage(int attackNumber, bool ultimate = false)
    {
        int damage = comboDamage != null && attackNumber >= 1 && attackNumber <= comboDamage.Length ? comboDamage[attackNumber - 1] : 8;
        float multiplier = 1f + UpgradeManager.GetOrCreate().Bonus(UpgradeType.AttackDamage);
        return Mathf.RoundToInt(damage * multiplier * (ultimate ? UltimateDamageMultiplier : 1f));
    }

    private void Awake()
    {
        animator = GetComponent<Animator>();
        player = GetComponentInParent<Player>();
        effects = GetComponent<CombatVFX>();
        if (player != null) shieldBlock = player.GetComponent<PlayerBlock>();

        if (player != null)
        {
            attackHitbox =
                player.GetComponentInChildren<AttackHitbox>();
        }

        if (attackHitbox == null)
        {
            Debug.LogError("PlayerCombat: AttackHitbox не найден!");
        }
    }

    private void Start()
    {
        if (GameInput.Instance != null)
        {
            GameInput.Instance.PlayerInputActions
                .Player.Attack.performed += OnAttack;

            GameInput.Instance.PlayerInputActions
                .Player.Ultimate.performed += OnUltimate;
        }

        if (player != null)
        {
            player.OnPlayerDeath += HandlePlayerDeath;
        }
    }

    // === Attack Input ===

    private void OnAttack(InputAction.CallbackContext context)
    {
        if (UIPausePanel.BlocksGameplayInput || (shieldBlock != null && shieldBlock.LocksActions)) return;
        if (player == null || !player.IsAlive()) return;

        Debug.Log("Attack Input");

        if (!isAttacking)
        {
            isAttacking = true;
            animator.SetTrigger("Attack");
            return;
        }

        if (currentCombo >= 3 || nextAttackQueued)
            return;

        if (comboWindowOpen)
        {
            QueueNextAttack();
        }
        else
        {
            bufferedAttackTime = Time.time;

            Debug.Log("Attack Input Buffered");
        }
    }

    private void QueueNextAttack()
    {
        if (currentCombo < 1 ||
            currentCombo >= 3 ||
            nextAttackQueued)
        {
            return;
        }

        nextAttackQueued = true;
        comboWindowOpen = false;
        bufferedAttackTime = float.NegativeInfinity;

        animator.SetTrigger("NextAttack");

        Debug.Log($"Attack {currentCombo + 1} QUEUED");
    }

    // === Attack States ===

    public void BeginAttack(int attackNumber)
    {
        effects?.EndSwing();
        if (player == null || !player.IsAlive())
        {
            ResetCombo();
            return;
        }

        if (attackNumber == 1)
        {
            successfulComboHits = 0;
            usedUltimate = player.IsUltimateActive;
        }
        else if (currentCombo != attackNumber - 1 ||
                 !hitRegisteredThisAttack)
        {
            successfulComboHits = 0;
        }

        if (attackHitbox != null) attackHitbox.DisableHitbox();

        currentCombo = attackNumber;
        isAttacking = true;

        comboWindowOpen = false;
        nextAttackQueued = false;
        hitRegisteredThisAttack = false;

        bufferedAttackTime = float.NegativeInfinity;

        animator.ResetTrigger("NextAttack");

        Debug.Log($"Attack {currentCombo}/3");
    }

    public void EndAttack(int attackNumber)
    {
        if (currentCombo != attackNumber) return;

        Debug.Log($"Attack {attackNumber} ENDED");

        ResetCombo();
    }

    // === Combo Animation Events ===

    public void OpenComboWindow()
    {
        if (player == null ||
            !player.IsAlive() ||
            currentCombo < 1 ||
            currentCombo >= 3 ||
            nextAttackQueued)
        {
            return;
        }

        comboWindowOpen = true;

        Debug.Log("Combo Window OPEN");

        if (Time.time - bufferedAttackTime <= inputBufferTime)
        {
            QueueNextAttack();
        }
    }

    public void CloseComboWindow()
    {
        comboWindowOpen = false;
        bufferedAttackTime = float.NegativeInfinity;

        Debug.Log("Combo Window CLOSED");
    }

    // === Hitbox Animation Events ===

    public void OnAttackHitStart()
    {
        if (player == null ||
            !player.IsAlive() ||
            currentCombo < 1 ||
            currentCombo > 3)
        {
            return;
        }

        GetComponent<PlayerAudio>()?.PlaySwing();
        effects?.StartSwing();
        int damage = GetAttackDamage(currentCombo, player.IsUltimateActive);
        if (player.IsUltimateActive) usedUltimate = true;

        if (attackHitbox != null)
        {
            attackHitbox.EnableHitbox(damage);
        }
    }

    public void OnAttackHitEnd()
    {
        effects?.EndSwing();
        if (currentCombo > 0 && !hitRegisteredThisAttack)
            successfulComboHits = 0;

        if (attackHitbox != null)
        {
            attackHitbox.DisableHitbox();
        }
    }

    public void RegisterSuccessfulHit()
    {
        if (player == null ||
            !player.IsAlive() ||
            currentCombo == 0 ||
            hitRegisteredThisAttack)
        {
            return;
        }

        hitRegisteredThisAttack = true;
        usedUltimate |= player.IsUltimateActive;

        successfulComboHits++;
        Debug.Log($"Successful hit: Attack {currentCombo}, combo {successfulComboHits}/3");

        if (successfulComboHits == 3 && !usedUltimate &&
            !player.IsUltimateActive)
        {
            player.AddUltimateCharge();
            Debug.Log("COMBO COMPLETE! +1 Ultimate Charge");
        }
    }

    // === Combo Reset ===

    private void ResetCombo()
    {
        currentCombo = 0;

        isAttacking = false;
        comboWindowOpen = false;
        nextAttackQueued = false;

        hitRegisteredThisAttack = false;
        successfulComboHits = 0;
        usedUltimate = false;

        bufferedAttackTime = float.NegativeInfinity;

        OnAttackHitEnd();

        if (animator != null)
        {
            animator.ResetTrigger("Attack");
            animator.ResetTrigger("NextAttack");
        }
    }

    // === Death ===

    private void HandlePlayerDeath(object sender, EventArgs e)
    {
        ResetCombo();
    }

    // === Ultimate ===

    private void OnUltimate(InputAction.CallbackContext context)
    {
        if (UIPausePanel.BlocksGameplayInput || (shieldBlock != null && shieldBlock.LocksActions)) return;
        if (player == null || !player.IsAlive()) return;

        player.ActivateUltimate();

        if (isAttacking && player.IsUltimateActive)
        {
            usedUltimate = true;
        }
    }

    // === Cleanup ===

    private void OnDestroy()
    {
        if (GameInput.Instance != null)
        {
            GameInput.Instance.PlayerInputActions
                .Player.Attack.performed -= OnAttack;

            GameInput.Instance.PlayerInputActions
                .Player.Ultimate.performed -= OnUltimate;
        }

        if (player != null)
        {
            player.OnPlayerDeath -= HandlePlayerDeath;
        }
    }
}
