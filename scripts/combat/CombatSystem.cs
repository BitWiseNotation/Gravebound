using Godot;
using System;

public class CombatSystem
{
	public static CombatSystem Instance { get; private set; }

	public event Action<Character, Skill, Character> OnSkillUsed;

	public static void Load()
	{
		Instance = new CombatSystem();
	}

	public void UseSkill(Character attacker, Skill skill, Character target)
	{
		OnSkillUsed?.Invoke(attacker, skill, target);

		target.TakeDamage(skill.Damage);
		if (skill.AppliedEffect != null)
		{
			target.ApplyStatus(skill.AppliedEffect);
		}
	}
}
