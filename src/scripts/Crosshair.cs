
using Godot;

public partial class Crosshair : Node
{
    public const int crosshair_size_px = 102;

    private Texture2D crosshair;

    public override void _Ready()
    {
        // Load the custom mouse cursor.
        crosshair = GD.Load<Texture2D>(
            "res://assets/textures/crosshair.svg"
        );
        Vector2 midpoint = crosshair.GetSize() / 2;

        // Change the default arrow cursor.
        Input.SetCustomMouseCursor(
            crosshair,
            Input.CursorShape.Arrow,
            midpoint);
    }
}
