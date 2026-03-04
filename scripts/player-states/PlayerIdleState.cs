using Godot;

public class PlayerIdleState : PlayerState
{

    public PlayerIdleState(Player player, StateMachine stateMachine) : base(player, stateMachine) { }

    public override void Enter()
    {
        base.Enter();

        Player.Velocity = Vector2.Zero;
        Player.AnimationPlayer.Play(Animations.IDLE);
    }

    public override void Exit()
    {
        base.Exit();
    }

    public override void PhysicsProcess()
    {
        base.PhysicsProcess();

        if (Player.Direction != Vector2.Zero)
        {
            StateMachine.ChangeState(Player.MoveState);
            return;
        }
    }
}
