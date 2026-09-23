using Godot;
using System;
using System.Collections.Generic;

public partial class Character : Node
{
	public int Health = 100;
	public int Corruption = 0;
	public event Action<int> OnDamageTaken;
	public event Action OnDeath;
	public event Action<StatusEffect> OnStatusApplied;

	public void TakeDamage(int amount)
	{
		Health -= amount;
		OnDamageTaken?.Invoke(amount);

		if (IsDead())
		{
			OnDeath?.Invoke();
		}
	}

	public List<StatusEffect> ActiveEffects = new List<StatusEffect>();

	public bool IsDead()
	{
		if (Health <= 0)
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
		OnStatusApplied?.Invoke(effect);
	}

	public override void _Ready()
	{
	}

	public override void _Process(double delta)
	{
	}
}
