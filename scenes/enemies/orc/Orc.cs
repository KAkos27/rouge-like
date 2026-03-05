using Godot;

public partial class Orc : Enemy
{
    [Export]
    private float Speed = 150f;

    [Export]
    private float Health = 300f;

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
