using Godot;
using System;
using System.Collections.Generic;

public partial class Player : CharacterBody2D
{
	/// <summary>
	/// Our player class is basically just a container that holds data, runs the statemachine and handles input.
	/// </summary>
	
    [Export]
	public float MaxSpeed = 10.0f;
    [Export]
    public float MaxAirSpeed = 20.0f;
    [Export]
	public float RunMult = 1.5f;
    [Export]
	public float JumpSpeed = 20.0f;
    [Export(PropertyHint.Range, "1,4,1,or_greater")]
    public int MaxJumps = 1;
    [Export]
    public float Acceleration = 0.1f;
    [Export]
    public float Decceleration = 0.05f;
	[Export]
	public MovementController MovementComp;
    [Export]
    public int PlayerID = -1;

    /// <summary>
    /// Hitstun is when the player has been hit and is taking damage.
    /// Blockstun is when a player has blocked something, but is still unable to act until X amount of time.
    /// Freezeframe is hitstop, it just has a much different name to avoid being confused with HitStun. (This will save me a huge headache later I can tell)
    /// </summary>
    public bool InHitstun = false;
    public bool InBlockstun = false;
    public bool InFreezeFrame = false;
    
    // Get the gravity from the project settings to be synced with RigidBody nodes.
    public float gravity = ProjectSettings.GetSetting("physics/2d/default_gravity").AsSingle();

    private List<StatusEffect> StatusEffects;
    public override void _Ready()
    {
        if(MovementComp == null)
        {
            throw new ArgumentException(
            "You must define a movement component in the player.",
            nameof(MovementController));
        }
        else
        {
            //If we have the movement component we initialize its data, since the data set from the editor will never change this is okay.
            MovementComp.Initialize(MaxSpeed, MaxAirSpeed, -JumpSpeed, MaxJumps, Acceleration, Decceleration);
        }

        if(PlayerID == -1)
        {
            throw new ArgumentException(
                "You must define a player ID", 
                nameof(Player));
        }

        StatusEffects = new List<StatusEffect>();
    }

    public override void _Process(double delta)
    {
        base._Process(delta);

        //Vector2 input_dir = Input.GetVector("Left", "Right", "Up", "Down");
        float input_dir = Input.GetAxis("Left", "Right");

        MovementComp.MoveDirection.X = input_dir;

        if (Input.IsActionJustPressed("Up") || Input.IsActionPressed("Up"))
        {
            MovementComp.ProcessJump();
        }
    }

    public override void _PhysicsProcess(double delta)
	{
        Velocity = MovementComp.Velocity;

        MoveAndSlide();

        if (IsOnFloor())
        {
            MovementComp.Grounded = true;
            MovementComp.Velocity.Y = 0;
        }
            
	}

    //All status effects are timed, and eventually decay.
    public void AddStatusEffect(StatusDef status, float duration)
    {
        StatusIndex statusType;

        if(status == null) { return; }

        statusType = status.statusIndex;
        if(statusType == StatusIndex.None)
        {
            return;
        }

        StatusEffects.Add(new StatusEffect
        {
            index = statusType,
            totalDuration = duration,
            timer = duration
        });
    }
}
