// using System.Numerics;
using System.Numerics;
using Godot;
using Vector2 = Godot.Vector2;

public partial class Projectiles : Node
{
	private PackedScene projectileScene = GD.Load<PackedScene>(
        "res://src/scenes/projectile.tscn"
	);

	public Vector2 GetAimDirection(Player asPlayer, Vector2 fromPosition)
	{
		var relativePosition =
			asPlayer.GetGlobalMousePosition() -
			fromPosition;

		return relativePosition.Normalized();
	}
	
/// <summary>
/// handels origin-position and velocity of player-projectile.
/// </summary>
/// <param name="asPlayer"> the player character node. </param>
	public void Shoot(Player asPlayer, Vector2? position = null)
	{
		position ??= asPlayer.GlobalPosition;

		var direction = GetAimDirection(asPlayer, (Vector2)position);
		var projectile = (Projectile)projectileScene.Instantiate();
		projectile.GlobalPosition = (Vector2)position;

		projectile.Shoot(direction);
		AddChild(projectile);
	}
}
