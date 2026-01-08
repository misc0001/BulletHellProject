using Godot;
using System;

public class MovementSystem
{
	public void Update(EntityManager em, float delta)
	{
		for (int i = 0; i < em.Count; i++)
		{
			//problem iterarer over to arrays 
			em.Positions[i].Value += em.Velocities[i].Value * delta;
		}
	}
}
