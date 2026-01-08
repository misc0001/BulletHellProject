using Godot;
using System;

public class EntityManager
{
	public PositionComponent[] Positions;
	public VelocityComponent[] Velocities;
	public VisualComponent[] Visuals;
	public CollisionComponent[] Collisions;

	public int Count;

	public EntityManager(int maxEntities)
	{
		Positions = new PositionComponent[maxEntities];
		Velocities = new VelocityComponent[maxEntities];
		Visuals = new VisualComponent[maxEntities];
		Collisions = new CollisionComponent[maxEntities];
		Count = 0;
	}

	public int CreateEntity(Vector2 pos, Vector2 vel, Node2D visual, float collisionRadius = 10f)
	{
		int id = Count++;

		Positions[id].Value = pos;
		Velocities[id].Value = vel;
		Visuals[id].Node = visual;
		Collisions[id].Radius = collisionRadius;
		
		visual.SetMeta("entity_id", id);
		return id;
	}

	public void KillEntity(int id)
	{
		int last = Count - 1;

		var deadNode = Visuals[id].Node;
		if (deadNode != null && GodotObject.IsInstanceValid(deadNode))
			deadNode.QueueFree();

		if (id != last)
		{
			Positions[id] = Positions[last];
			Velocities[id] = Velocities[last];
			Visuals[id] = Visuals[last];
			Collisions[id] = Collisions[last];
			
			if (Visuals[id].Node != null)
				Visuals[id].Node.SetMeta("entity_id", id);
		}

		Count--;
	}
	//update function mangler
}
