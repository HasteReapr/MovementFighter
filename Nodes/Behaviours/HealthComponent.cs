using Godot;
using System;
using System.Collections.Generic;

public partial class HealthComponent : Node
{
    /// <summary>
    /// This is divided by 100, since dealing with floats is fucking stupid, and I only need a precision value of 2.
    /// </summary>
    [Export(PropertyHint.Range, "7500,15000,500,or_greater,or_less")]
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

    public void TakeDamage(DamageInfo damage_info)
    {
        if (_CanDebuff)
        {
            InflictDebuff(damage_info.debuff);
        }
        //If we can not be hurt jump out.
        if (!_CanHurt) { return; }

        Health -= damage_info.damage;
    }

    public void TakeDamageInfo(DamageInfo damage_info)
    {
        //We receive TakeDamage from the Hurtbox component, and we need to verify that it is actually able to happen.

        //If everything is validated, we take damage. For now this is just a true and will always take damage, but things like multiple hurtboxes being hit, invuln frames etc.
        if(true)
            TakeDamage(damage_info);
    }

    private void InflictDebuff(StatusEffect debuff)
    {

    }
}
