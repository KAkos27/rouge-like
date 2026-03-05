using Godot;

public partial class Enemy : Node2D
{
    private float Health;
    private float CurrentHealth;

    protected ProgressBar HealthBar;
    public AnimationPlayer AnimationPlayer { private set; get; }

    protected EnemyStateMachine StateMachine;

    protected EnemyIdleState IdleState;

    public override void _Ready()
    {
        HealthBar = GetNode<ProgressBar>("HealthBar");
        AnimationPlayer = GetNode<AnimationPlayer>("AnimationPlayer");

        StateMachine = new EnemyStateMachine();
        IdleState = new EnemyIdleState(this, StateMachine);

        StateMachine.Initialize(IdleState);
    }

    protected void SetHealth(float health)
    {
        Health = health;
        CurrentHealth = health;
        HealthBar.Value = CurrentHealth / Health * 100f;
    }

    public void TakeDamage(float amount)
    {
        CurrentHealth -= amount;
        HealthBar.Value = CurrentHealth / Health * 100f;
    }

    public override void _Process(double delta)
    {
        if (CurrentHealth <= 0)
        {
            this.QueueFree();
        }
    }
}
