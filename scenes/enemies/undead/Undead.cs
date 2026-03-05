using Godot;

public partial class Undead : Enemy
{
    [Export]
    private float Health = 200f;

    public override void _Ready()
    {
        base._Ready();
        base.SetHealth(Health);
    }

    public override void _Process(double delta)
    {
        base._Process(delta);
    }
}
