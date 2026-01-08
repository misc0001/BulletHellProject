using Godot;
using System;

public partial class PlayerHealth : Node2D
{
	public int CurrentHealth = 100;
	public int MaxHealth = 100;
	
	public bool IsDead => CurrentHealth <= 0;
	
	public void TakeDamage(int amount)
	{
		CurrentHealth -= amount;
		if (CurrentHealth < 0) CurrentHealth = 0;
		
		GD.Print($"{CurrentHealth}/{MaxHealth}");
		
		if (IsDead)
		{
			GD.Print(" player died !!! ");
		}
	}
}
