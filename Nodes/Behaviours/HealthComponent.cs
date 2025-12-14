using Godot;
using System;
using System.Collections.Generic;

public partial class HealthComponent : Node
{
    /// <summary>
    /// This is divided by 100, since dealing with floats is fucking stupid, and I only need a precision value of 2.
    /// </summary>
    [Export(PropertyHint.Range, "10000,20000,500,or_greater,or_less")]
    public int Health = 10000;
    /// <summary>
    /// This is how much of damage you take, 1 is 100%, 0.5 is 50% etc.
    /// </summary>
    [Export(PropertyHint.Range, "0.6,1.6,0.01,or_greater,or_less")]
    public float Armor = 1; 

    [Export]
    public Player Body = null;

    //If false, we are invulnerable whatever reason may come up.
    private bool _CanHurt = true;
    private bool _CanDebuff = true;
    /// <summary>
    /// GhostHealth is how the 
    /// </summary>
    private int _GhostHealth;
    private double _GhostInflictTime;

    public void TakeDamage(int damageAmount)
    {
        if (_CanDebuff)
        {

        }
        //If we can not be hurt jump out.
        if (!_CanHurt) { return; }
        Health -= damageAmount;
    }

    private void InflictDebuff()
    {

    }
}
