using Godot;
using System;

[GlobalClass]
public partial class Hitbox : Area2D
{
    public DamageInfo damageInfo;
    public override void _Ready()
    {
        damageInfo = new DamageInfo(); 
        CollisionLayer = 8;
        CollisionMask = 0;
    }
}
