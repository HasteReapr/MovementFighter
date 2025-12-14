using Godot;
using System;

[GlobalClass]
public partial class Hurtbox : Area2D
{
    public override void _Ready()
    {
        CollisionLayer = 0;
        CollisionMask = 8;

        Connect("area_entered", Callable.From(AreaIntersected));
    }

    public void AreaIntersected()
    {
         
    }
}
