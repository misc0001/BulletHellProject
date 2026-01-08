using Godot;

public class VisualSyncSystem
{
	public void Update(EntityManager em)
	{
		for (int i = 0; i < em.Count; i++)
		{
			var node = em.Visuals[i].Node;

			if (!GodotObject.IsInstanceValid(node))
				continue;

			node.GlobalPosition = em.Positions[i].Value;
		}
	}
}
