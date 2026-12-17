using UnityEngine;
using System;
using System.Collections;

[SelectionBase]
public class Player : MonoBehaviour
{
    public static Player Instance { get; private set; }

    public event EventHandler OnPlayerDeath;

    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float runSpeed = 8f;
    [SerializeField] private float rotationSpeed = 10f;
    [SerializeField] private float maxhealth = 100;
    [SerializeField] private float damageRecoveryTime = 0.5f;
    [SerializeField] private float maxUltimateCharge = 5;

    [SerializeField] private float ultimateDuration = 15f;

    [Header("Gravity")]
    [SerializeField] private float gravity = -20f;
    [SerializeField] private float groundedGravity = -2f;

    private float verticalVelocity;

    public event EventHandler OnUltimateActivated;
    public event EventHandler OnUltimateEnded;
    public event EventHandler OnUltimateChargeChanged;

    public float MaxUltimateCharge => maxUltimateCharge;

    private CharacterController controller;
    private Vector2 inputVector;
    private Vector3 moveDirection;

    private float currentHealth;
    private bool canTakeDamage = true;
    private bool isAlive = true;
    private bool isRunning;

    private KnockBack knockBack;
    private PlayerBlock shieldBlock;

    private float currentUltimateCharge = 0;
    private bool isUltimateActive = false;
    private float ultimateTimer = 0f;

    public float UltimateTimeRemaining => ultimateTimer;
    public float UltimateDuration => ultimateDuration + UpgradeManager.GetOrCreate().Bonus(UpgradeType.UltimateDuration);
    public float MaxHealth => maxhealth + UpgradeManager.GetOrCreate().Bonus(UpgradeType.MaxHealth);
    public float CurrentHealth => currentHealth;
    public float CurrentUltimateCharge => currentUltimateCharge;
    public bool IsUltimateActive => isUltimateActive;
    public bool IsRunning() => isRunning;
    public bool IsAlive() => isAlive;

    private void Awake()
    {
        Instance = this;
        controller = GetComponent<CharacterController>();
        knockBack = GetComponent<KnockBack>();
        shieldBlock = GetComponent<PlayerBlock>();
        currentHealth = MaxHealth;
        GameSession.GetOrCreate().Apply(this);
    }

    public void ApplySessionCharge(float charge)
    {
        currentUltimateCharge = Mathf.Clamp(charge, 0f, maxUltimateCharge);
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    private void Update()
    {
        if (UIPausePanel.IsPaused || SceneLoader.IsLoading) return;
        inputVector = GameInput.Instance.GetMovementVector();
        if (!isAlive) { isRunning = false; return; }
        HandleMovement();
        UpdateUltimate();
    }


    private void HandleMovement()
    {
        // Gravity
        if (controller.isGrounded && verticalVelocity < 0f)
        {
            verticalVelocity = groundedGravity;
        }
        else
        {
            verticalVelocity += gravity * Time.deltaTime;
        }

        // KnockBack
        if (knockBack != null &&
            knockBack.IsGettingKnockedBack)
        {
            controller.Move(
                Vector3.up * verticalVelocity * Time.deltaTime
            );

            isRunning = false;
            return;
        }
        // Movement
        moveDirection = new Vector3(inputVector.x, 0f, inputVector.y).normalized;

        if (shieldBlock != null && shieldBlock.LocksActions) moveDirection = Vector3.zero;
        bool wantsToRun = GameInput.Instance.IsRunPressed();

        float currentSpeed =
            wantsToRun && moveDirection.magnitude > 0.1f
            ? runSpeed
            : moveSpeed;

        Vector3 movement = moveDirection * currentSpeed;

        movement.y = verticalVelocity;

        CollisionFlags flags = controller.Move(
            movement * Time.deltaTime
        );

        if ((flags & CollisionFlags.Below) != 0)
        {
            verticalVelocity = groundedGravity;
        }

        // Rotation
        if (moveDirection.magnitude >= 0.1f)
        {
            Quaternion targetRotation =
                Quaternion.LookRotation(moveDirection);

            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                targetRotation,
                rotationSpeed * Time.deltaTime
            );

            isRunning = wantsToRun;
        }
        else
        {
            isRunning = false;
        }
    }

    public void TakeDamage(Transform damageSource, int damage)
    {
        Debug.Log($"Player получил урон: {damage}");

        if (!isAlive || damage <= 0) return;
        if (shieldBlock != null && shieldBlock.TryBlock(damageSource)) return;
        if (!canTakeDamage) return;

        canTakeDamage = false;
        currentHealth = Mathf.Max(0, currentHealth - damage);
        Debug.Log($"HP игрока: {currentHealth}");
        if (currentHealth > 0) GetComponentInChildren<PlayerAudio>()?.PlayHurt();

        if (knockBack != null)
        {
            Debug.Log("KnockBack вызван");
            knockBack.GetKnockedBack(damageSource);
        }
        else
        {
            Debug.LogError("KnockBack == null");
        }

        StartCoroutine(DamageRecoveryRoutine());
        if (currentHealth <= 0) { DetectDeath(); return; }
    }

    private void DetectDeath()
    {
        if (currentHealth > 0 || !isAlive) return;
        isAlive = false;
        currentUltimateCharge = 0f;
        OnUltimateChargeChanged?.Invoke(this, EventArgs.Empty);
        if (isUltimateActive) { isUltimateActive = false; ultimateTimer = 0; OnUltimateEnded?.Invoke(this, EventArgs.Empty); }
        isRunning = false;
        canTakeDamage = false;
        inputVector = Vector2.zero;
        moveDirection = Vector3.zero;
        verticalVelocity = 0f;
        GameInput.Instance.DisableMovement();
        OnPlayerDeath?.Invoke(this, EventArgs.Empty);
    }
    private IEnumerator DamageRecoveryRoutine()
    {
        yield return new WaitForSeconds(damageRecoveryTime);
        canTakeDamage = true;
    }

    public void AddUltimateCharge(int amount = 1)
    {
        if (isUltimateActive || !isAlive) return;

        currentUltimateCharge = Mathf.Min(
            currentUltimateCharge + amount,
            maxUltimateCharge
        );

        OnUltimateChargeChanged?.Invoke(
            this, EventArgs.Empty
        );

        Debug.Log(
            $"Ultimate: {currentUltimateCharge}/" +
            $"{maxUltimateCharge}"
        );

        if (currentUltimateCharge >= maxUltimateCharge)
        {
            Debug.Log("ULTIMATE READY! Press Q");
        }
    }

    public void ActivateUltimate()
    {
        if (!isAlive || isUltimateActive || (shieldBlock != null && shieldBlock.LocksActions)) return;

        if (currentUltimateCharge < maxUltimateCharge)
        {
            Debug.Log("Ultimate ещё не заряжена");
            return;
        }

        isUltimateActive = true;
        ultimateTimer = UltimateDuration;
        currentUltimateCharge = 0;

        OnUltimateChargeChanged?.Invoke(
            this, EventArgs.Empty
        );

        OnUltimateActivated?.Invoke(
            this, EventArgs.Empty
        );

        Debug.Log("ULTIMATE ACTIVATED!");
    }

    private void UpdateUltimate()
    {
        if (!isUltimateActive) return;

        ultimateTimer -= Time.deltaTime;

        if (ultimateTimer <= 0f || !isAlive)
        {
            isUltimateActive = false;
            ultimateTimer = 0f;

            OnUltimateEnded?.Invoke(
                this, EventArgs.Empty
            );

            Debug.Log("Ultimate ended");
        }
    }

    public void RestoreHealth(int amount)
    {
        if (!isAlive || amount <= 0) return;

        float previousHealth = currentHealth;

        currentHealth = Mathf.Min(
            currentHealth + amount,
            MaxHealth
        );

        Debug.Log(
            $"Восстановлено HP: {currentHealth - previousHealth}. " +
            $"Здоровье: {currentHealth}/{MaxHealth}"
        );
    }

    public void RestoreFullHealth()
    {
        currentHealth = MaxHealth;
        isAlive = true;
        canTakeDamage = true;
    }
}

