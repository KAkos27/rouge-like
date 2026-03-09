using Godot;

public partial class Enemy : CharacterBody2D
{
    private float Health;
    private float CurrentHealth;
    public float Speed { private set; get; }
    public bool CanAttack { private set; get; }

    protected ProgressBar HealthBar;

    public Area2D AgroRange { private set; get; }
    public Area2D AttackRange { private set; get; }
    public AnimationPlayer AnimationPlayer { private set; get; }
    public Player Player { private set; get; }

    protected EnemyStateMachine StateMachine;

    public EnemyIdleState IdleState { private set; get; }
    public EnemyAgroState AgroState { private set; get; }
    public EnemyAttackState AttackState { private set; get; }

    public override void _Ready()
    {
        HealthBar = GetNode<ProgressBar>("HealthBar");
        AgroRange = GetNode<Area2D>("AgroRange");
        AttackRange = GetNode<Area2D>("AttackRange");
        AnimationPlayer = GetNode<AnimationPlayer>("AnimationPlayer");

        Player = null;
        CanAttack = false;

        StateMachine = new EnemyStateMachine();

        IdleState = new EnemyIdleState(this, StateMachine);
        AgroState = new EnemyAgroState(this, StateMachine);
        AttackState = new EnemyAttackState(this, StateMachine);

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
        Godot.Collections.Array<Node2D> attackRangeArray = AttackRange.GetOverlappingBodies();

        GD.Print(playerArray.Count);
        if (playerArray.Count == 0)
        {
            Player = null;
            CanAttack = false;
            return;
        }

        foreach (Node2D node in playerArray)
        {
            if (node is Player player)
            {
                GD.Print(player.Position);
                Player = player;

                if (attackRangeArray.Count == 0)
                {
                    CanAttack = false;
                }

                foreach (Node2D attackNode in attackRangeArray)
                {
                    if (attackNode is Player)
                    {
                        CanAttack = true;
                    }
                }
            }
        }
    }

}

