using UnityEngine;

public class ComboAttackState : StateMachineBehaviour
{
    [SerializeField] private int attackNumber = 1;

    private static readonly int Attack2Hash =
        Animator.StringToHash("Attack2");

    private static readonly int Attack3Hash =
        Animator.StringToHash("Attack3");

    public override void OnStateEnter(
        Animator animator,
        AnimatorStateInfo stateInfo,
        int layerIndex)
    {
        PlayerCombat combat =
            animator.GetComponent<PlayerCombat>();

        if (combat != null)
        {
            combat.BeginAttack(attackNumber);
        }
    }

    public override void OnStateExit(
        Animator animator,
        AnimatorStateInfo stateInfo,
        int layerIndex)
    {
        PlayerCombat combat =
            animator.GetComponent<PlayerCombat>();

        if (combat == null) return;

        AnimatorStateInfo currentState =
            animator.GetCurrentAnimatorStateInfo(layerIndex);

        AnimatorStateInfo nextState =
            animator.GetNextAnimatorStateInfo(layerIndex);

        int expectedHash = attackNumber == 1
            ? Attack2Hash
            : Attack3Hash;

        bool continuesCombo = attackNumber < 3 &&
            (currentState.shortNameHash == expectedHash ||
             nextState.shortNameHash == expectedHash);

        if (continuesCombo) return;

        combat.EndAttack(attackNumber);
    }
}
