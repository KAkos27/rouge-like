using Godot;

public partial class Undead : Enemy
{
    [Export]
    private float Speed = 200f;

    [Export]
    private float Health = 200f;

    public override void _Ready()
    {
        base._Ready();
        base.SetSats(Speed, Health);
    }

    public override void _Process(double delta)
    {
        base._Process(delta);
    }
}
