using Godot;

public partial class Player : CharacterBody2D
{
    [Export]
    public float Speed = 300.0f;
    public bool IsFacingRight = true;

    public Vector2 Direction { private set; get; }
    public AnimatedSprite2D AnimatedSprite2D { private set; get; }
    public Timer AttackTimer { private set; get; }
    public ShapeCast2D Hitbox { private set; get; }
    public AnimationPlayer AnimationPlayer { private set; get; }

    public StateMachine StateMachine { private set; get; }

    public PlayerIdleState IdleState { private set; get; }
    public PlayerMoveState MoveState { private set; get; }
    public PlayerAttackState AttackState { private set; get; }

    public override void _Ready()
    {
        AnimatedSprite2D = GetNode<AnimatedSprite2D>("AnimatedSprite2D");
        AttackTimer = GetNode<Timer>("AttackTimer");
        Hitbox = GetNode<ShapeCast2D>("Hitbox");
        AnimationPlayer = GetNode<AnimationPlayer>("AnimationPlayer");

        StateMachine = new StateMachine();

        IdleState = new PlayerIdleState(this, StateMachine);
        MoveState = new PlayerMoveState(this, StateMachine);
        AttackState = new PlayerAttackState(this, StateMachine);

        StateMachine.Initialize(IdleState);
    }

    public override void _PhysicsProcess(double delta)
    {
        Direction = GetDirection();
        StateMachine.CurrentState.PhysicsProcess();
    }

    public void CheckForFlip()
    {
        float shapeCastX = Mathf.Abs(Hitbox.Position.X);

        if (Direction.X < 0)
        {
            AnimatedSprite2D.FlipH = true;
            IsFacingRight = false;
            Hitbox.Position = new Vector2(-shapeCastX, Hitbox.Position.Y);
        }
        else if (Direction.X > 0)
        {
            AnimatedSprite2D.FlipH = false;
            IsFacingRight = true;
            Hitbox.Position = new Vector2(shapeCastX, Hitbox.Position.Y);
        }
    }

    public void DisableHitbox()
    {
        Hitbox.Enabled = false;
    }

    public void EnableHitbox()
    {
        Hitbox.Enabled = true;
        Hitbox.ForceShapecastUpdate();

        if (StateMachine.CurrentState == AttackState)
        {
            AttackState.Attack();
        }
    }

    private Vector2 GetDirection()
    {
        return Input.GetVector(
              InputMapDefinitions.LEFT,
              InputMapDefinitions.RIGHT,
              InputMapDefinitions.UP,
              InputMapDefinitions.DOWN
          );
    }
}
