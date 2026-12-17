using UnityEngine;
using System;

public class PlayerVisual : MonoBehaviour
{
    private Animator animator;
    private Player player;

    private static readonly int SpeedHash =
        Animator.StringToHash("Speed");

    private static readonly int IsRunningHash =
        Animator.StringToHash("IsRunning");

    private static readonly int IsDeadHash =
        Animator.StringToHash("IsDead");

    private static readonly int DieHash =
        Animator.StringToHash("Die");

    private void Awake()
    {
        animator = GetComponent<Animator>();
        player = GetComponentInParent<Player>();
    }

    private void Start()
    {
        if (player != null)
        {
            player.OnPlayerDeath += HandlePlayerDeath;
        }
    }

    private void Update()
    {
        if (player == null || !player.IsAlive()) return;

        float speed = GameInput.Instance
            .GetMovementVector().magnitude;

        var block = player.GetComponent<PlayerBlock>();
        if (block != null && block.LocksActions) speed = 0f;
        animator.SetFloat(SpeedHash, speed);

        animator.SetBool(
            IsRunningHash,
            player.IsRunning()
        );
    }

    private void HandlePlayerDeath(object sender, EventArgs e)
    {
        animator.SetFloat(SpeedHash, 0f);
        animator.SetBool(IsRunningHash, false);
        animator.SetBool(IsDeadHash, true);

        animator.ResetTrigger("Attack");
        animator.ResetTrigger("NextAttack");

        animator.SetTrigger(DieHash);
    }

    private void OnDestroy()
    {
        if (player != null)
        {
            player.OnPlayerDeath -= HandlePlayerDeath;
        }
    }
}
