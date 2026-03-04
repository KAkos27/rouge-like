using Godot;

public partial class Skeleton : Node2D
{
    [Export]
    public float Health = 200f;

    [Export]
    public float CurrentHealth = 200f;

    public ProgressBar HealthBar { private set; get; }

    public void TakeDamage(float amount)
    {
        CurrentHealth -= amount;
        HealthBar.Value = CurrentHealth / Health * 100f;
    }

    public override void _Ready()
    {
        HealthBar = GetNode<ProgressBar>("HealthBar");
        HealthBar.Value = CurrentHealth;
    }

    public override void _Process(double delta)
    {
        if (CurrentHealth <= 0)
        {
            this.QueueFree();
        }
    }
}
