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

        if (Enemy.Player == null)
        {
            StateMachine.ChangeState(Enemy.IdleState);
            return;
        }

        if (Enemy.CanAttack)
        {
            StateMachine.ChangeState(Enemy.AttackState);
        }

        GD.Print("Agro");
        Enemy.Velocity = Enemy.Position.DirectionTo(Enemy.Player.Position) * Enemy.Speed;
        Enemy.MoveAndSlide();
    }
}
