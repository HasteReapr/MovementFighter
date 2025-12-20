using Godot;
using System;
using System.Collections.Generic;

public partial class StateMachine : Node
{
	[Export]
	public CharacterBody2D player;
	[Export]
	public BaseState IdleState;
	

	public BaseState currentState;
	public BaseState nextState;
	public Dictionary<string, BaseState> states;

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		//We want to enter into IdleState, maybe have some sort of thing to have an EntryState, but for now just go into Idle.
		currentState = IdleState;

		foreach(var child in GetChildren())
		{
			if(child is BaseState)
			{
				states[child.Name] = (BaseState)child;
			}
		}

		//Go through each state and set the statemachine to this.
        List<string> keys = new(states.Keys);
        foreach (string key in keys)
        {
			states[key].stateMachine = this;
        }
    }

	public override void _Process(double delta)
	{
		if(currentState != null)
		{
			currentState.Update();
		}
	}

    public override void _PhysicsProcess(double delta)
    {
		if (currentState != null)
		{
			currentState.PhysicsUpdate();
		}
    }

	public void SetNextStateToMain()
	{
		//Main is the idle state, so we set our next state to the idle.
		nextState = IdleState;
		//Then exit out of our current state.
		currentState.OnExit();
		//Then we set the current state to the next state.
		currentState = nextState;
		//Then initialize the next state.
		currentState.OnEnter();
		//Then set nextState to null so we can make sure we aren't mid transition.
		nextState = null;
	}

	public void SetNextState(BaseState state)
	{
        //Main is the idle state, so we set our next state to the idle.
        nextState = state;
        //Then exit out of our current state.
        currentState.OnExit();
        //Then we set the current state to the next state.
        currentState = nextState;
        //Then initialize the next state.
        currentState.OnEnter();
        //Then set nextState to null so we can make sure we aren't mid transition.
        nextState = null;
    }
}
