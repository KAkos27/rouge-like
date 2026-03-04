using Godot;

public class PlayerMoveState : PlayerState
{

    public PlayerMoveState(Player player, StateMachine stateMachine) : base(player, stateMachine) { }

    public override void Enter()
    {
        base.Enter();

        Player.AnimationPlayer.Play(Animations.MOVE);
    }

    public override void Exit()
    {
        base.Exit();
    }

    public override void PhysicsProcess()
    {
        base.PhysicsProcess();

        if (StateMachine.CurrentState != this)
        {
            return;
        }

        if (Player.Direction == Vector2.Zero)
        {
            StateMachine.ChangeState(Player.IdleState);
            return;
        }

        Player.Velocity = Player.Direction * Player.Speed;
        Player.MoveAndSlide();

        Player.CheckForFlip();
        UpdateAnimation();
    }

    private void UpdateAnimation()
    {
        if (Mathf.Abs(Player.Direction.X) < Mathf.Abs(Player.Direction.Y))
        {

            if (Player.Direction.Y < 0)
            {
                Player.AnimationPlayer.Play(Animations.MOVE_UP);
            }
            else
            {
                Player.AnimationPlayer.Play(Animations.MOVE_DOWN);
            }
        }
        else
        {
            Player.AnimationPlayer.Play(Animations.MOVE);
        }
    }
}
