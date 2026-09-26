using Godot;
using System;
using System.Collections.Generic;

public class Character
{
	public int Health = 100;
	public int Corruption = 0;
	public int Speed = 10;
	public int Accuracy = 10;
	public int Evasion = 10;
	public int StunnedTurns = 0;
	
	public List<Zone> AvailableZones = new List<Zone>();
	public Dictionary<Zone, bool> DisabledZones = new Dictionary<Zone, bool>();
	
	public Weapon EquippedWeapon;
	public int ConsecutiveClashLosses = 0;
	
	public event Action<int> OnDamageTaken;
	public event Action OnDeath;
	public event Action<StatusEffect> OnStatusApplied;

	public List<StatusEffect> ActiveEffects = new List<StatusEffect>();

	public void TakeDamage(int amount)
	{
		Health -= amount;
		OnDamageTaken?.Invoke(amount);

		if (IsDead())
		{
			OnDeath?.Invoke();
		}
	}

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
	
	// this is just a helper method for later developmetns 
	public bool IsZoneDisabled(Zone zone)
	{
		return DisabledZones.ContainsKey(zone) && DisabledZones[zone];
	}
}
