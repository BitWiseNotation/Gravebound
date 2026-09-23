using Godot;
using System;

public partial class CombatSystem : Node
{
	public event Action<Character, Skill, Character> OnSkillUsed;

	public void UseSkill(Character attacker, Skill skill, Character target)
	{
		OnSkillUsed?.Invoke(attacker, skill, target);

		target.TakeDamage(skill.Damage);
		if (skill.AppliedEffect != null)
		{
			target.ApplyStatus(skill.AppliedEffect);
		}
	}

	public override void _Ready()
	{
	}

	public override void _Process(double delta)
	{
	}
}	
