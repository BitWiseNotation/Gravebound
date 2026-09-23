using Godot;
using System;
using System.Collections.Generic;

public partial class Character : Node
{
	public int Health = 100;
	
	public void TakeDamage(int amount){
		Health -= amount;
	}
	
	public List<StatusEffect> ActiveEffects = new List<StatusEffect>();
	
	public bool IsDead(){
		if(Health<=0)
		{
			return true;
		}
		else
		{
			return false;
		}
	}
	
	public void ApplyStatus(StatusEffect effect)
	{
		ActiveEffects.Add(effect);
	}
	
	
	public override void _Ready()
	{
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
}
