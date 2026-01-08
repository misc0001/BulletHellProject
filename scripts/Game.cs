using Godot;
using System;
using System.Collections.Generic;

public partial class Game : Node2D
{
	private EntityManager _em;
	private MovementSystem _movement;
	private VisualSyncSystem _visuals;
	private CollisionSystem _collision;
	//private ChaseSystem _chase;

	private Node2D _player;
	private PlayerHealth _playerHealth;
	private Vector2 _playerPos;
	private const float PLAYER_RADIUS = 15f;
	
	private float _damageTimer = 0f;
	private const float DAMAGE_COOLDOWN = 1f;

	public override void _Ready()
	{
		_player = GetNode<Node2D>("Player");
		_playerHealth = _player.GetNode<PlayerHealth>("PlayerHealth");
		_playerPos = _player.GlobalPosition;

		_em = new EntityManager(9000);
		_movement = new MovementSystem();
		_visuals = new VisualSyncSystem();
		_collision = new CollisionSystem();
		//_chase = new ChaseSystem();

		SpawnMobs(9000);
	}

	private void SpawnMobs(int count)
	{
		var mobScene = GD.Load<PackedScene>("res://scenes/mob.tscn");

		for (int i = 0; i < count; i++)
		{
			var mobNode = mobScene.Instantiate<Node2D>();
			AddChild(mobNode);

			Vector2 pos = new Vector2(GD.Randf() * 800, GD.Randf() * 600);
			Vector2 vel = Vector2.Zero;

			_em.CreateEntity(pos, vel, mobNode, 10f);
		}
	}
	
	public void KillMob(int entityId)
	{
		_em.KillEntity(entityId);
	}
	
	public void CheckSwordCollision(Vector2 swordPos, float swordRadius, List<int> hitMobs)
	{
		_collision.CheckAreaCollisions(_em, swordPos, swordRadius, hitMobs);
	}
	
	private Vector2 _knockbackVelocity = Vector2.Zero;
	private const float KNOCKBACK_STRENGTH = 300f;
	private const float KNOCKBACK_FRICTION = 5f;

	public override void _PhysicsProcess(double delta)
	{
		if(_playerHealth.IsDead)
		{
		GD.Print("game over !!!");
		return;
		}
		
		float deltaF = (float)delta;
	   
		if (_knockbackVelocity.LengthSquared() > 0.1f)
		{
			_playerPos += _knockbackVelocity * deltaF;
			_knockbackVelocity = _knockbackVelocity.Lerp(Vector2.Zero, KNOCKBACK_FRICTION * deltaF);
		}
		
		Vector2 dir = Input.GetVector("ui_left", "ui_right", "ui_up", "ui_down");
		_playerPos += dir * 300f * (float)delta;
		_player.GlobalPosition = _playerPos;
		
		if (_damageTimer > 0)
			_damageTimer -= (float)delta;
		
		if (_damageTimer <= 0)
		{
			int hitMobId = _collision.CheckPointCollision(_em, _playerPos, PLAYER_RADIUS);
			if (hitMobId != -1)
			{
				Vector2 mobPos = _em.Positions[hitMobId].Value;
				Vector2 knockbackDir = (_playerPos - mobPos).Normalized();
				_knockbackVelocity = knockbackDir * KNOCKBACK_STRENGTH;
				
				_playerHealth.TakeDamage(10);
				_damageTimer = DAMAGE_COOLDOWN;
			}
		}

		//_chase.PlayerPos = _playerPos;
		//_chase.Update(_em, (float)delta);
		_movement.Update(_em, (float)delta);
		_visuals.Update(_em);
	}
}
