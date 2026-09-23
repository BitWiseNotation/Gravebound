using Godot;
using System;

public partial class TestHarness : Node
{
	public override void _Ready()
	{
		Character attacker = new Character();
		Character target = new Character();

		Skill testSkill = GD.Load<Skill>("res://scripts/resources/resources_data/skills/TestStrike.tres");

		CombatSystem combat = new CombatSystem();

		GD.Print("Target Health before: " + target.Health);

		combat.UseSkill(attacker, testSkill, target);

		GD.Print("Target Health after: " + target.Health);
	}

	public override void _Process(double delta)
	{
	}
}
