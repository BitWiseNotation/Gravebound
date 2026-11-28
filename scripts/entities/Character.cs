using Godot;
using Putrescence.Core.Nodes.Combat;
using System;
using System.Collections.Generic;

public class Character
{
	public int MaxHealth { get; private set; } = 100;
	public int Health { get; private set; } = 100;
	public int Corruption { get; private set; } = 0;
	public int Speed { get; private set; } = 10;
	public int Accuracy { get; private set; } = 10;
	public int Evasion { get; private set; } = 10;
	public int StunnedTurns { get; private set; } = 0;

	List<ZoneData> availableZones = new List<ZoneData>();
	public IReadOnlyList<ZoneData> AvailableZones { get => availableZones; }

	List<Skill> activeSkills = new List<Skill>();
	public IReadOnlyList<Skill> ActiveSkills => activeSkills;

	public SkillData[] AvailableSkills { get; private set; } = new SkillData[0];

	public int ConsecutiveClashLosses = 0;

	public event Action OnDamageTaken;
	public event Action OnDeath;
	public event Action<StatusEffect> OnStatusApplied;

	public List<StatusEffect> ActiveEffects = new List<StatusEffect>();
	public bool IsDead {
		get => Health <= 0;
	}
	public bool IsPlayer { get; private set; }

	public void Init(EnemyData data) {
		IsPlayer = false;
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
	}

	public void TakeDamage(int amount)
	{
		Health -= amount;
		OnDamageTaken?.Invoke();

		if (IsDead)
		{
			OnDeath?.Invoke();
		}
	}

	public bool UsesSkill(Skill skill) {
		return activeSkills.Contains(skill);
	}

	internal bool CanAddSkill(Skill skill, int pos) {
		if (UsesSkill(skill))
		{
			return false;
		}
		return true;
	}

	internal void TryAddSkill(Skill skill, int pos) {
		if (!activeSkills.Contains(skill)) {
			activeSkills.Add(skill);
		}
		skill.SetSlot(pos);
	}

	public void RemoveSkill(Skill skill) {
		activeSkills.Remove(skill);
	}

	public void ClearSkills() {
		activeSkills.Clear();
	}

	public void ApplyStatus(StatusEffect effect)
	{
		ActiveEffects.Add(effect);
		OnStatusApplied?.Invoke(effect);
	}
}
