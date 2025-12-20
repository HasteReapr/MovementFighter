using Godot;
using System;

public partial class BaseState : Node
{
	/// <remark>
	/// This is the state machine, mainly used to get information from it that we need, like the idle state, but we get this instead of specifically the idle state to make things easier.
	/// </remark>
	//[Export]
	public StateMachine stateMachine;
	/// <Summary>
	/// This is used for when a state has specific it needs to exit into, defaults to idle.	
	/// Used with StateMachine.SetState, defaulting to idle but being able to be set here for ease of use.
	/// </Summary>
	[Export]
	public BaseState exitState;

	public override void _Ready()
	{
		//If the exitstate wasn't set in the editor, default to the statemachine idle.
		if(exitState == null)
        {
			exitState = stateMachine.IdleState;
        }
	}

	/// <summary>
	/// Called at the very start of the state, everything that needs to initialized is done here.
	/// Do note - it is not called automatically by Ready(), it is instead called when transitioning to another state in the statemachine.
	/// </summary>
	public virtual void OnEnter(){}

	/// <summary>
	/// Called at the very end of the state, everything that needs to be reset, forgotten or sent out gets updated here.
	/// </summary>
	public virtual void OnExit(){}

	/// <summary>
	/// Called every frame.
	/// </summary>
	public virtual void Update(){}

	/// <summary>
	/// Called every physics frame.
	/// </summary>
	public virtual void PhysicsUpdate(){}
}