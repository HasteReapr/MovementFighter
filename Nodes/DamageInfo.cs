using Godot;

public class DamageInfo
{
	public int damage;
	public bool crit;
    public Player inflictor;
	public Player victim;
	public Vector2 position;
	public Vector2 force;
	public bool rejected;
	public bool canRejectForce;
	public StatusEffect debuff;

	///<summary>
	///	When the player gets hit, we want to do a couple of things.
	///	First we want to make the attacker pause for a moment, and not be actionable, or do be actionable (i.e. dash cancel, special cancel)
	///	Next we want to determine if the defender blocked. If they did then we make them inactionable for however many frames.
	///	
	/// If a player hits an opponent with a move that has 20 recovery and 16 blockStun, then the defender will be +4 and the attacker will be -4.
	/// If a player hits an opponent with a move that has 10 recovery and 16 blockStun, then the attack will be +6 and the defender will be -6.
	/// 
	/// The freeze frame is doesn't tie into the actual balance of the move, more so the game feel of the move. Heavier moves will usually have longer freezeFrames, where as lighter moves will not, yada yada.
	///</summary>

	///If the attack was blocked, how much damage we take instead.
	public int chipDamage;
	///How long we pause for when the player lands the attack.
	public float advantage;
	///How long the opponent pauses when blocking the attack.
	public float blockStun;
	///How long we pause when the move connects.
	public float hitStun;
	///Can we special cancel from this move?
	public bool specialCancellable;
	///Can we dash cancel from this move?
	public bool dashCancellable;
	///Can we super cancel from this move?
	public bool superCancellable;
}