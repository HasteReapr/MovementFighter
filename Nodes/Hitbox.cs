using Godot;
using System;

[GlobalClass]
public partial class Hitbox : Area2D
{
    
    public DamageInfo damage_info;
    public Node hitbox_owner;


    public override void _Ready()
    {
        damage_info = new DamageInfo();
    }
}
