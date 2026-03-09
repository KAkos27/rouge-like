
using Godot;

public class EnemyAttackState : EnemyState
{
    public EnemyAttackState(Enemy enemy, EnemyStateMachine stateMachine) : base(enemy, stateMachine) { }

    public override void Enter()
    {
        base.Enter();
    }

    public override void Exit()
    {
        base.Exit();
    }

    public override void PhysicsProcess()
    {
        base.PhysicsProcess();
        GD.Print("Attack");

        if (!Enemy.CanAttack)
        {
            StateMachine.ChangeState(Enemy.IdleState);
        }
    }
}
