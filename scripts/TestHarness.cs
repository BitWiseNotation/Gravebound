using Godot;
using System;

public partial class TestHarness : Node
{
	public override void _Ready()
	{
		CombatSystem.Load();

		EnemyData cryptRatData = GD.Load<EnemyData>("res://scripts/resources/resources_data/enemies/CryptRat.tres");
		Character enemy = cryptRatData.CreateCharacter();
		Character player = new Character();

		TurnManager turnManager = new TurnManager();
		turnManager.AddCharacter(player);
		turnManager.AddCharacter(enemy);

		Skill testSkill = GD.Load<Skill>("res://scripts/resources/resources_data/skills/TestStrike.tres");

		for (int i = 0; i < 4; i++)
		{
			Character current = turnManager.GetCurrentCharacter();
			Character other = (current == player) ? enemy : player;

			GD.Print("Turn " + i + ": " + (current == player ? "Player" : "Enemy") + " attacks!");
			CombatSystem.Instance.UseSkill(current, testSkill, other);

			GD.Print("  Player Health: " + player.Health + " | Enemy Health: " + enemy.Health);

			turnManager.AdvanceTurn();
		}
	}

	public override void _Process(double delta)
	{
	}
}
