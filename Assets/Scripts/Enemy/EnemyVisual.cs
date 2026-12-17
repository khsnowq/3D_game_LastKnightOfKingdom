using UnityEngine;

public class EnemyVisual : MonoBehaviour
{
    [SerializeField] private EnemyEntity enemyEntity;

    private Animator animator;
    private EnemyAudio enemyAudio;

    private static readonly int SpeedHash = Animator.StringToHash("Speed");
    private static readonly int AttackHash = Animator.StringToHash("Attack");
    private static readonly int DieHash = Animator.StringToHash("Die");

    private void Awake()
    {
        animator = GetComponent<Animator>();
        enemyAudio = GetComponentInParent<EnemyAudio>();

        if (enemyEntity == null)
        {
            enemyEntity = GetComponentInParent<EnemyEntity>();
        }

        if (enemyEntity == null)
        {
            Debug.LogError("EnemyVisual: EnemyEntity не найден!");
        }
    }

    public void SetSpeed(float speed)
    {
        animator.SetFloat(SpeedHash, speed);
    }

    public void PlayAttack()
    {
        animator.SetTrigger(AttackHash);
    }

    public void PlayDeath()
    {
        animator.SetTrigger(DieHash);
    }

    public void AttackColliderTurnOn()
    {
        Debug.Log("Enemy: Animation Event начала атаки");
        if (enemyAudio != null) enemyAudio.PlayAttack();

        if (enemyEntity != null)
            enemyEntity.AttackColliderTurnOn();
    }

    public void AttackColliderTurnOff()
    {
        Debug.Log("Enemy: Animation Event конца атаки");

        if (enemyEntity != null)
            enemyEntity.AttackColliderTurnOff();
    }
}