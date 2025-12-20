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
        hurtbox_owner = health_component.Body;
        

        Connect("area_entered", new Callable(this, "AreaIntersected"));
    }

    public void AreaIntersected(Hitbox hitbox)
    {
        //If the hitbox is null, or if the owner is the same as our owner, we don't do anything.
        if (hitbox == null) return;
        if (hitbox.hitbox_owner == hurtbox_owner) return;

        health_component.TakeDamage(hitbox.damage_info);
    }
}
