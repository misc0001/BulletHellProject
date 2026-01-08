using Godot;
using System;

public class CollisionSystem
{
	public int CheckPointCollision(EntityManager em, Vector2 point, float pointRadius = 5f)
	{
		for (int i = 0; i < em.Count; i++)
		{
			Vector2 mobPos = em.Positions[i].Value;
			float mobRadius = em.Collisions[i].Radius;
			float combinedRadius = mobRadius + pointRadius;
			
			float distSq = point.DistanceSquaredTo(mobPos);
			float radiusSq = combinedRadius * combinedRadius;
			
			if (distSq < radiusSq)
			{
				return i; 
			}
		}
		return -1;
	}
	
	public void CheckAreaCollisions(EntityManager em, Vector2 center, float radius, System.Collections.Generic.List<int> hitEntities)
	{
		hitEntities.Clear();
		
		for (int i = 0; i < em.Count; i++)
		{
			Vector2 mobPos = em.Positions[i].Value;
			float mobRadius = em.Collisions[i].Radius;
			float combinedRadius = radius + mobRadius;
			float combinedRadiusSq = combinedRadius * combinedRadius;
			
			float distSq = center.DistanceSquaredTo(mobPos);
			
			if (distSq < combinedRadiusSq)
			{
				hitEntities.Add(i);
			}
		}
	}
	
	public bool CheckPlayerCollision(EntityManager em, Vector2 playerPos, float playerRadius)
	{
		return CheckPointCollision(em, playerPos, playerRadius) != -1;
	}
}
