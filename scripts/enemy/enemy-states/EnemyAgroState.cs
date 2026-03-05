using Godot;

public class EnemyAgroState : EnemyState
{
    public EnemyAgroState(Enemy enemy, EnemyStateMachine stateMachine) : base(enemy, stateMachine) { }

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

        GD.Print("Agro");

        if (Enemy.Player == null)
        {
            StateMachine.ChangeState(Enemy.IdleState);
        }
    }
}
