public class EnemyIdleState : EnemyState
{
    public EnemyIdleState(Enemy enemy, EnemyStateMachine stateMachine) : base(enemy, stateMachine) { }

    public override void Enter()
    {
        base.Enter();

        Enemy.AnimationPlayer.Play(Animations.IDLE);
    }

    public override void Exit()
    {
        base.Exit();
    }

    public override void PhysicsProcess()
    {
        base.PhysicsProcess();
    }
}
