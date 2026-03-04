using Godot;

public abstract class PlayerState
{
    protected Player Player { private set; get; }
    protected StateMachine StateMachine { private set; get; }

    public PlayerState(Player player, StateMachine stateMachine)
    {
        Player = player;
        StateMachine = stateMachine;
    }

    public virtual void Enter() { }
    public virtual void Exit() { }
    public virtual void PhysicsProcess()
    {
        if (Input.IsActionJustPressed(InputMapDefinitions.ATTACK))
        {
            StateMachine.ChangeState(Player.AttackState);
        }
    }

}
