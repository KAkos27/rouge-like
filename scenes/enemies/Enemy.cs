using Godot;

public partial class Enemy : Node2D
{
    private float Speed;
    private float Health;
    private float CurrentHealth;

    protected ProgressBar HealthBar;

    public Area2D AgroRange { private set; get; }
    public AnimationPlayer AnimationPlayer { private set; get; }
    public Player Player { private set; get; }

    protected EnemyStateMachine StateMachine;

    public EnemyIdleState IdleState { private set; get; }
    public EnemyAgroState AgroState { private set; get; }

    public override void _Ready()
    {
        HealthBar = GetNode<ProgressBar>("HealthBar");
        AgroRange = GetNode<Area2D>("AgroRange");
        AnimationPlayer = GetNode<AnimationPlayer>("AnimationPlayer");
        Player = null;

        StateMachine = new EnemyStateMachine();

        IdleState = new EnemyIdleState(this, StateMachine);
        AgroState = new EnemyAgroState(this, StateMachine);

        StateMachine.Initialize(IdleState);
    }

    protected void SetSats(float speed, float health)
    {
        Speed = speed;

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
        CheckForPlayer();
        StateMachine.CurrentState.PhysicsProcess();
        if (CurrentHealth <= 0)
        {
            this.QueueFree();
        }
    }

    private void CheckForPlayer()
    {
        Godot.Collections.Array<Node2D> playerArray = AgroRange.GetOverlappingBodies();

        GD.Print(playerArray.Count);
        if (playerArray.Count == 0)
        {
            Player = null;
            return;
        }

        foreach (Node2D node in playerArray)
        {
            if (node is Player player)
            {
                GD.Print(player.Position);
                Player = player;
            }
        }
    }
}

