using UnityEngine;

[RequireComponent(typeof(Player))]
public class PlayerBlock : MonoBehaviour
{
    [SerializeField] private Animator animator;
    [SerializeField] private PlayerCombat combat;
    [SerializeField] private float maxHold = 5f, cooldown = 3f;
    [SerializeField, Range(0, 360)] private float protectionAngle = 120f;
    [SerializeField] private AudioSource blockSource;
    [SerializeField] private AudioClip blockClip;
    [SerializeField] private Transform shieldImpact;
    [SerializeField] private ParticleSystem blockImpactPrefab;
    private Player player;
    private KnockBack knockBack;
    private bool held, locked, ready, mustRelease;
    private float remaining, cooldownLeft, exitWatchdog;
    public bool LocksActions => locked;
    public float Remaining => remaining;
    public float CooldownLeft => cooldownLeft;
    public float MaxHold => maxHold;
    public float Cooldown => cooldown;
    private void Awake()
    {
        player = GetComponent<Player>(); knockBack = GetComponent<KnockBack>();
        if (!animator) animator = GetComponentInChildren<Animator>();
        if (!combat) combat = GetComponentInChildren<PlayerCombat>();
    }
    private void Update()
    {
        if (!player.IsAlive()) { if (locked) { held = locked = ready = false; animator.SetBool("IsBlocking", false); } return; }
        if (UIPausePanel.IsPaused || SceneLoader.IsLoading) return;
        bool down = GameInput.Instance != null && GameInput.Instance.IsBlockPressed();
        if (!down) mustRelease = false;
        cooldownLeft = Mathf.Max(0, cooldownLeft - Time.deltaTime);
        if (held)
        {
            remaining = Mathf.Max(0, remaining - Time.deltaTime);
            if (!down || remaining <= 0 || (knockBack != null && knockBack.IsGettingKnockedBack)) EndBlock();
        }
        else if (locked)
        {
            exitWatchdog -= Time.deltaTime;
            if (exitWatchdog <= 0) FinishExit();
        }
        else if (down && !mustRelease && cooldownLeft <= 0 && animator && combat && !combat.IsAttacking && (knockBack == null || !knockBack.IsGettingKnockedBack) && !UIPausePanel.BlocksGameplayInput && LevelManager.Instance != null)
        {
            held = locked = true; ready = false; mustRelease = true;
            remaining = Mathf.Max(0.1f, maxHold); animator.SetBool("IsBlocking", true);
        }
    }
    public void ShieldRaised() { if (held) ready = true; }
    private void EndBlock() { held = ready = false; remaining = 0; cooldownLeft = Mathf.Max(0, cooldown); exitWatchdog = 2f; animator.SetBool("IsBlocking", false); }
    public void FinishExit() { if (!held) locked = false; }
    public bool TryBlock(Transform source)
    {
        if (!held || !ready || !source) return false;
        Vector3 direction = source.position - transform.position; direction.y = 0;
        Vector3 forward = transform.forward; forward.y = 0;
        if (direction.sqrMagnitude < 0.0001f || Vector3.Angle(forward, direction) > protectionAngle * 0.5f) return false;
        if (blockSource && blockClip) blockSource.PlayOneShot(blockClip);
        if (blockImpactPrefab)
        {
            Vector3 point = shieldImpact ? shieldImpact.position : transform.position + Vector3.up + forward.normalized * 0.5f;
            var fx = Instantiate(blockImpactPrefab, point, Quaternion.LookRotation(direction.normalized)); Destroy(fx.gameObject, 5f);
        }
        return true;
    }
}
