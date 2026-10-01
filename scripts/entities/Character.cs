using Godot;
using System;
using System.Collections.Generic;

public class Character
{
	public int MaxHealth = 100;
	public int Health = 100;
	public int Corruption = 0;
	public int Speed = 10;
	public int Accuracy = 10;
	public int Evasion = 10;
	public int StunnedTurns = 0;
	
	public List<ZoneData> AvailableZones = new List<ZoneData>();
	public Dictionary<ZoneData, bool> DisabledZones = new Dictionary<ZoneData, bool>();
	
	public WeaponData EquippedWeapon;
	public int ConsecutiveClashLosses = 0;
	
	public event Action OnDamageTaken;
	public event Action OnDeath;
	public event Action<StatusEffect> OnStatusApplied;

	public List<StatusEffect> ActiveEffects = new List<StatusEffect>();
	public bool IsDead {
		get => Health <= 0;
	}
    public bool IsPlayer { get; internal set; }

    public void TakeDamage(int amount)
	{
		Health -= amount;
		OnDamageTaken?.Invoke();

		if (IsDead)
		{
			OnDeath?.Invoke();
		}
	}

	

	public void ApplyStatus(StatusEffect effect)
	{
		ActiveEffects.Add(effect);
		OnStatusApplied?.Invoke(effect);
	}
	
	// this is just a helper method for later developmetns 
	public bool IsZoneDisabled(ZoneData zone)
	{
		return DisabledZones.ContainsKey(zone) && DisabledZones[zone];
	}
}
