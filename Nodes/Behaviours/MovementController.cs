using Godot;
using System;

public partial class MovementController : Node
{
    public struct WorldImpactInfo
    {
        public Vector2 Velocity;
        public Vector2 Position;
    }

    [Export]
    public CollisionShape2D Collider = null;

    public bool UseGravity = true;
    public bool Grounded = true;

    /// <summary>
    /// Information we get from the player when we make it in the editor.
    /// </summary>
    private float _MaxSpeed = 0;
    private float _MaxAirSpeed = 0;
    private float _JumpHeight = 0;
    private int _MaxJumps = 1;
    private float _Acceleration;

    /// <summary>
    /// Information used by just this component that we dont directly set in the editor.
    /// </summary>
	private float _DesiredXSpeed = 0;
	private float _DesiredYSpeed = 0;
	private int _JumpCount;

    // Get the gravity from the project settings to be synced with RigidBody nodes.
    public float gravity = ProjectSettings.GetSetting("physics/2d/default_gravity").AsSingle();
    // When jumping gravity scale is set to 0, and lerps to 1.5 so the jump is curved.
    public float gravity_scale = 1;

    public Vector2 Velocity = new Vector2(0, 0);
    public Vector2 _LastVelocity;
    public Vector2 _MoveDirection = new Vector2(0, 0);

    //This is a custom method made so the owner can set the values needed whenever the owner gets initialized.
    public void Initialize(float maxSpeed, float maxAirSpeed, float jumpHeight, int maxJumps, float acceleration)
    {
        _MaxSpeed = maxSpeed;
        _MaxAirSpeed = maxAirSpeed;
        _JumpHeight = jumpHeight;
        _MaxJumps = maxJumps;
        _Acceleration = acceleration;
    }

    public override void _Ready()
    { 
        base._Ready();
        _LastVelocity = Velocity;
    }

    public override void _Process(double delta)
    {
        base._Process(delta);

        _LastVelocity = Velocity;

        gravity_scale = (float)Mathf.Lerp(gravity_scale, 1.5f, 0.025f * delta);

        CalculateHorizontalVelocity(delta);
        CalculateVerticalVelocity(delta);
    }

    private void CalculateHorizontalVelocity(double delta)
    {
        float current_speed, add_speed, accel_speed;

        _DesiredXSpeed = (Grounded ? _MaxSpeed : _MaxAirSpeed);
        
        current_speed = Velocity.X * _DesiredXSpeed;

        add_speed = _DesiredXSpeed - current_speed;
        if (add_speed <= 0)
            return;

        accel_speed = _Acceleration * _DesiredXSpeed * (float)delta;
        if(accel_speed > add_speed)
            accel_speed = add_speed;

        Velocity.X += accel_speed * _MoveDirection.X;
    }

    private void CalculateVerticalVelocity(double delta)
    {
        float gravity_speed, current_speed, add_speed, accel_speed;
        
        if (UseGravity && !Grounded) gravity_speed = gravity;
        else gravity_speed = 0;

        gravity_speed *= gravity_scale;

        current_speed = Velocity.Y;

        add_speed = _DesiredYSpeed - current_speed + gravity_speed;
        if (add_speed <= 0)
            return;

        accel_speed = _Acceleration * _DesiredYSpeed * (float)delta;
        if (accel_speed > add_speed)
            accel_speed = add_speed;

        Velocity.Y += accel_speed;
    }

    // For now this just checks if we can jump, then if we can it ungrounds the player and sets the Y velocity to the jump velocity.
    // In the future will be useful for debuffs like grounded.
    public bool ProcessJump()
    {
        if (_JumpCount >= _MaxJumps)
        {
            if (Grounded)
            {
                _JumpCount = 0;
            }
            return false;
        }
        else
        {
            ForceUnground(upForce:_JumpHeight);
            _JumpCount++;
            return true;
        }
    }

    public void SetInputDirection(Vector2 input)
    {
        _MoveDirection = input;
    }

    // For jumping and attacks that knock you upwards. This way some attacks can knock you just backwards, vs knocking up into the air.
    public void ForceUnground(float upForce = 0.5f)
    {
        Grounded = false;
        _DesiredYSpeed = upForce;
        gravity_scale = 0;
    }

    //This will be used for moves that directly edit things, such as bandit revolver.
    public void SetVelocity(Vector2 Velocity)
    {
        this.Velocity = Velocity;
    }

    // This is different than set velocity, because instead of directly setting the velocity to a value, this is added on top of whatever velocity the player has.
    // So if the player is going left really fast and gets hit back to the right, it will be a less distance than if they just got hit with no velocity.
    public void AddForce(Vector2 force)
    {
        _DesiredXSpeed += force.X;
        _DesiredYSpeed += force.Y;
    }

    public Vector2 GetVelocity()
    {
		return Velocity;
    }
}
