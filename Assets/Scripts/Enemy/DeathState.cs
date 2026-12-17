public class DeathState : EnemyState
{
    public DeathState(EnemyAI enemy, EnemyStateMachine stateMachine) : base(enemy, stateMachine) { }
    public override void Enter()
    {
        if (enemy.Agent != null && enemy.Agent.enabled)
        {
            if (enemy.Agent.isOnNavMesh)
            {
                enemy.Agent.isStopped = true;
                enemy.Agent.ResetPath();
            }
            enemy.Agent.enabled = false;
        }
        enemy.Visual.PlayDeath();
    }
}
