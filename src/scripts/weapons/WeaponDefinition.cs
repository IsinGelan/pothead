using Godot;

[GlobalClass]
public partial class WeaponDefinition : Resource
{
    [Export] public string name { get; set; } = "";
    [Export] public float damage { get; set; }
    [Export] public float attackSpeed { get; set; }
    [Export] public Texture2D iconItem { get; set; }

    [Export] public PackedScene scene { get; set; }
}
