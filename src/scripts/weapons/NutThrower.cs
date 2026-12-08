using Godot;
using System;

public partial class NutThrower : Weapon
{
    [Export] public Node2D projectileSpawn;

    public override void _Ready()
    {
        projectileSpawn = GetNode<Node2D>("ProjectileSpawn");
    }

    public override void _Process(double delta)
    {
        Vector2 direction = GetGlobalMousePosition() - projectileSpawn.GlobalPosition;

        this.Rotation = direction.Angle();
        // flip if pointing left
        this.Scale = new Vector2(1, direction.X < 0 ? -1 : 1);
    }

    public override void Use()
    {
        GD.Print("Placeholder for NutThrower.Use()");
    }
}
