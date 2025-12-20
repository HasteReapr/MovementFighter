using Godot;
using System;

[GlobalClass]
public partial class Hitbox : Area2D
{
    /// <summary>
    /// Hitbox is effectively a holder class for both the damage information and the 2D area of the hitbox, so it can deal damage. It doesn't do anything but hold DamageInfo and an area.
    /// All of the calculation is done in the Hurtbox script, but is verified by the HealthComponent before doing any real damage to the player.
    /// </summary>
    public DamageInfo damage_info;
    [Export]
    public Node hitbox_owner;


    public override void _Ready()
    {
        damage_info = new DamageInfo();
    }
}
