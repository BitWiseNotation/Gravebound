using Godot;
using System;

public partial class Character : Node
{
	public int Health = 100;
	
	public void TakeDamage(int amount){
		Health -= amount;
	}
	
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
	
	
	public override void _Ready()
	{
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
}
