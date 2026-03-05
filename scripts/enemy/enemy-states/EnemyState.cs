using Godot;

public abstract class EnemyState
{
    protected Enemy Enemy { private set; get; }
    protected EnemyStateMachine StateMachine { private set; get; }

    public EnemyState(Enemy enemy, EnemyStateMachine stateMachine)
    {
        Enemy = enemy;
        StateMachine = stateMachine;
    }

    public virtual void Enter() { }
    public virtual void Exit() { }
    public virtual void PhysicsProcess() { }

}
