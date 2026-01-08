using Godot;
using System.Collections.Generic;

public partial class SwordSwing : Area2D
{
	private const float SPEED = 1000f;
	private const float RANGE = 1200f;
	private const float SWORD_RADIUS = 20f;
	private float _travelledDistance = 0f;
	private List<int> _hitMobs = new List<int>();
	
	public override void _PhysicsProcess(double delta)
	{
		float d = (float)delta;
		Vector2 direction = Vector2.Right.Rotated(Rotation);
		Position += direction * SPEED * d;
		
		_travelledDistance += SPEED * d;
		if (_travelledDistance > RANGE)
		{
			QueueFree();
			return;
		}
		
		// Check custom collision
		var game = GetNode<Game>("/root/Game");
		game.CheckSwordCollision(GlobalPosition, SWORD_RADIUS, _hitMobs);
		
		if (_hitMobs.Count > 0)
		{
			// Kill all hit mobs
			foreach (int mobId in _hitMobs)
			{
				game.KillMob(mobId);
			}
			QueueFree();
		}
	}
}
