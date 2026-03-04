using Godot;

public class PlayerAttackState : PlayerState
{

    public PlayerAttackState(Player player, StateMachine stateMachine) : base(player, stateMachine) { }

    public override void Enter()
    {
        base.Enter();

        Player.Velocity = Vector2.Zero;
        Player.AnimationPlayer.Play(Animations.ATTACK);

        Player.AttackTimer.Start();
    }

    public override void Exit()
    {
        base.Exit();
    }

    public override void PhysicsProcess()
    {
        base.PhysicsProcess();

        if (Player.AttackTimer.IsStopped())
        {
            StateMachine.ChangeState(Player.IdleState);
        }
    }

    public void Attack()
    {
        for (int i = 0; i < Player.Hitbox.GetCollisionCount(); i++)
        {
            GodotObject collider = Player.Hitbox.GetCollider(i);
            if (collider is Skeleton skeleton)
            {
                skeleton.TakeDamage(50f);
            }
        }
    }
}
