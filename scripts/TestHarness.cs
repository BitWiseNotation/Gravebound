using Godot;
using System;

public partial class TestHarness : Node
{
	public override void _Ready()
	{
		CombatSystem.Load();

		EnemyData cryptRatData = GD.Load<EnemyData>("res://scripts/resources/resources_data/enemies/CryptRat.tres");
		Character attacker = cryptRatData.CreateCharacter();

		Character target = new Character();

		Skill testSkill = GD.Load<Skill>("res://scripts/resources/resources_data/skills/TestStrike.tres");

		GD.Print("Attacker: " + cryptRatData.EnemyName + ", Health: " + attacker.Health);
		GD.Print("Target Health before: " + target.Health);

		CombatSystem.Instance.UseSkill(attacker, testSkill, target);

		GD.Print("Target Health after: " + target.Health);
	}

	public override void _Process(double delta)
	{
	}
}
