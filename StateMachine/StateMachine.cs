using Godot;
using System;

public partial class StateMachine : Node
{
	[Export]
	public BaseState IdleState;

	public BaseState currentState;
	public BaseState nextState;

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		//We want to enter into IdleState, maybe have some sort of thing to have an EntryState, but for now just go into Idle.
		currentState = IdleState; 
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
}
