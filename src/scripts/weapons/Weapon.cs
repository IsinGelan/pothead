using Godot;

public abstract partial class Weapon : Node2D
{
    [Export]
    public WeaponDefinition definition { get; set; }

    public virtual void Equip(Node2D holder)
    {
        Reparent(holder);
        Position = Vector2.Zero;
    }

    public virtual void Unequip()
    {
        QueueFree();
    }

    public abstract void Use();
}
