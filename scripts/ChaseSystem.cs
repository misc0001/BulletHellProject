using Godot;
using System;

public class ChaseSystem
{
	public Vector2 PlayerPos;

	public void Update(EntityManager em, float delta)
	{
		for (int i = 0; i < em.Count; i++)
		{
			Vector2 dir = (PlayerPos - em.Positions[i].Value).Normalized();
			em.Velocities[i].Value = dir * 40f;
		}
	}
}
