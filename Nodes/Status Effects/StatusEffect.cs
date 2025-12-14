using Godot;
using System;

public class StatusEffect
{
	public float totalDuration;

	public StatusIndex index;

	public float timer;

	public float tickRate = 1; //1 per second.

	public void StatusTick()
    {

    }
}

public enum StatusIndex
{
	None = -1 
}