using Godot;
using System;

[GlobalClass]
public partial class Hurtbox : Area2D
{
    public Node hurtbox_owner;
    [Export]
    public HealthComponent health_component;

    public override void _Ready()
    {
        hurtbox_owner = Owner;
        

        Connect("area_entered", new Callable(this, "AreaIntersected"));
    }

    public void AreaIntersected(Hitbox hitbox)
    {
        if (hitbox == null) return;

        
    }
}
