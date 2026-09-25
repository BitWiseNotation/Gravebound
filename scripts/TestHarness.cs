using Godot;
using System;

public partial class TestHarness : Node
{
	public override void _Ready()
	{
		CombatSystem.Load();

		Character player = new Character();
		player.Accuracy = 10;
		player.Evasion = 15;

		Character enemy = new Character();
		enemy.Accuracy = 12;
		enemy.Evasion = 8;

		Zone headZone = new Zone();
		headZone.ZoneName = "Head";

		Zone legZone = new Zone();
		legZone.ZoneName = "Leg";

		Skill testSkill = GD.Load<Skill>("res://scripts/resources/resources_data/skills/TestStrike.tres");

		// Test 1: Enemy attacks Head, player tries to Dodge Head (correct guess)
		PendingAction enemyAttack = new PendingAction();
		enemyAttack.Actor = enemy;
		enemyAttack.TargetZone = headZone;
		enemyAttack.Type = ActionType.Attack;
		enemyAttack.UsedSkill = testSkill;

		PendingAction playerDodge = new PendingAction();
		playerDodge.Actor = player;
		playerDodge.TargetZone = headZone;
		playerDodge.Type = ActionType.Dodge;

		GD.Print("--- Test 1: Correct dodge guess ---");
		GD.Print("Player Health before: " + player.Health);
		CombatSystem.Instance.ResolveExchange(enemyAttack, playerDodge);
		GD.Print("Player Health after: " + player.Health);

		// Test 2: Enemy attacks Head, player Dodges Leg (wrong guess)
		Character player2 = new Character();
		player2.Accuracy = 10;
		player2.Evasion = 15;

		PendingAction playerWrongDodge = new PendingAction();
		playerWrongDodge.Actor = player2;
		playerWrongDodge.TargetZone = legZone;
		playerWrongDodge.Type = ActionType.Dodge;

		PendingAction enemyAttack2 = new PendingAction();
		enemyAttack2.Actor = enemy;
		enemyAttack2.TargetZone = headZone;
		enemyAttack2.Type = ActionType.Attack;
		enemyAttack2.UsedSkill = testSkill;

		GD.Print("--- Test 2: Wrong dodge guess ---");
		GD.Print("Player2 Health before: " + player2.Health);
		CombatSystem.Instance.ResolveExchange(enemyAttack2, playerWrongDodge);
		GD.Print("Player2 Health after: " + player2.Health);
	}

	public override void _Process(double delta)
	{
	}
}
