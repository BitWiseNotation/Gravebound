using Godot;
using System;
using System.Collections.Generic;
using System.Linq;

public class ActiveStatus
{
	public StatusEffect Effect { get; }
	public int TurnsLeft { get; set; }

	public ActiveStatus(StatusEffect effect)
	{
		Effect = effect;
		TurnsLeft = effect.Duration;
	}
}

public class Character
{
	public string Name { get; private set; } = "Enemy";
	public int MaxHealth { get; private set; } = 100;
	public int Health { get; private set; } = 100;
	public int MaxStamina { get; private set; } = 0;
	public int Stamina { get; private set; } = 0;
	public int MaxCorruption { get; private set; } = 100;
	public int Corruption { get; private set; } = 0;
	public int Speed { get; private set; } = 10;
	public int Accuracy { get; private set; } = 10;
	public int Evasion { get; private set; } = 10;
	public int StunnedTurns { get; private set; } = 0;

	List<ZoneData> availableZones = new List<ZoneData>();
	public IReadOnlyList<ZoneData> AvailableZones { get => availableZones; }

	List<Skill> activeSkills = new List<Skill>();
	public IReadOnlyList<Skill> ActiveSkills { get => activeSkills; }

	public SkillData[] AvailableSkills { get; private set; } = new SkillData[0];

	public int ConsecutiveClashLosses = 0;

	public event Action OnDamageTaken;
	public event Action OnDeath;
	public event Action<StatusEffect> OnStatusApplied;

	List<ActiveStatus> activeEffects = new List<ActiveStatus>();
	public IReadOnlyList<ActiveStatus> ActiveEffects { get => activeEffects; }

	public bool IsDead {
		get => Health <= 0;
	}
	public bool IsPlayer { get; private set; }

	public float IncomingDamageMultiplier
	{
		get
		{
			float multiplier = 1.0f;
			foreach (ActiveStatus status in activeEffects)
			{
				multiplier *= status.Effect.DamangeMultiplier;
			}
			return multiplier;
		}
	}

	public void Init(EnemyData data) {
		IsPlayer = false;
		Name = string.IsNullOrEmpty(data.EnemyName) ? "Enemy" : data.EnemyName;
		AvailableSkills = data.AvailableSkills ?? new SkillData[0];
		Init(data.Zones, data.Health, data.Speed);
	}

	public void Init(ZoneData[] zones, int Health, int Speed) {
		this.Health = Health;
		this.MaxHealth = Health;
		this.Speed = Speed;

		if (zones == null) return;

		foreach (ZoneData zone in zones)
		{
			availableZones.Add(zone);
		}
	}

	public void SetPlayer()
	{
		IsPlayer = true;
		Name = "You";
	}

	public void SetMaxStamina(int max)
	{
		MaxStamina = max;
		Stamina = max;
	}

	public void SpendStamina(int amount)
	{
		Stamina = Math.Max(0, Stamina - amount);
	}

	public void RestoreStamina(int amount)
	{
		Stamina = Math.Min(MaxStamina, Stamina + amount);
	}

	public void AddCorruption(int amount)
	{
		Corruption = Math.Min(MaxCorruption, Corruption + amount);
	}

	public void Heal(int amount)
	{
		Health = Math.Min(MaxHealth, Health + amount);
	}

	public void ClearStatuses()
	{
		activeEffects.Clear();
	}

	public int TakeDamage(int amount, bool ignoreMultiplier = false)
	{
		int dealt = ignoreMultiplier ? amount : Mathf.RoundToInt(amount * IncomingDamageMultiplier);
		Health -= dealt;
		OnDamageTaken?.Invoke();

		if (IsDead)
		{
			OnDeath?.Invoke();
		}
		return dealt;
	}

	public bool UsesSkill(Skill skill) {
		return activeSkills.Contains(skill);
	}

	internal bool CanAddSkill(Skill skill, int pos) {
		if (UsesSkill(skill))
		{
			return false;
		}
		if (!IsPlayer && !CombatSystem.Instance.CanAfford(skill.data.StaminaCost))
		{
			return false;
		}
		return true;
	}

	internal bool TryAddSkill(Skill skill, int pos) {
		if (!CanAddSkill(skill, pos)) {
			return false;
		}
		skill.SetSlot(pos);
		activeSkills.Add(skill);
		return true;
	}

	public void RemoveSkill(Skill skill) {
		activeSkills.Remove(skill);
	}

	public void ClearSkills() {
		activeSkills.Clear();
	}

	public void ApplyStatus(StatusEffect effect)
	{
		ActiveStatus existing = activeEffects.FirstOrDefault(s => s.Effect.EffectName == effect.EffectName);
		if (existing != null)
		{
			existing.TurnsLeft = Math.Max(existing.TurnsLeft, effect.Duration);
		}
		else
		{
			activeEffects.Add(new ActiveStatus(effect));
		}
		OnStatusApplied?.Invoke(effect);
	}

	public List<string> TickStatuses()
	{
		List<string> log = new List<string>();

		foreach (ActiveStatus status in activeEffects.ToList())
		{
			if (IsDead) break;

			if (status.Effect.DamangePerRound > 0)
			{
				int dealt = TakeDamage(status.Effect.DamangePerRound, true);
				log.Add(Name + " takes " + dealt + " damage from " + status.Effect.EffectName + ".");
			}

			status.TurnsLeft--;
			if (status.TurnsLeft <= 0)
			{
				activeEffects.Remove(status);
				log.Add(status.Effect.EffectName + " wears off " + (IsPlayer ? "you" : Name) + ".");
			}
		}

		return log;
	}
}
