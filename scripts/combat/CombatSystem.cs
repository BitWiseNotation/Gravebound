using Godot;
using System;

public partial class CombatSystem : Node
{
	public void UseSkill(Character attacker, Skill skill, Character target)
	{
		target.TakeDamage(skill.Damage);
		if (skill.AppliedEffect != null)
		{
			target.ApplyStatus(skill.AppliedEffect);
		}
	}
	
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
}
