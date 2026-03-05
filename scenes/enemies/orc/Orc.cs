using Godot;

public partial class Orc : Enemy
{
    [Export]
    private float Health = 300f;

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
