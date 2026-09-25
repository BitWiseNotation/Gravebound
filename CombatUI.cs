using Godot;
using System;

public partial class CombatUI : Control
{
	private Character player;
	private Character enemy;
	private Skill testSkill;
	private Label playerHealthLabel;
	private Label enemyHealthLabel;
	private Button attackButton;
	private TurnManager turnManager;

	public override void _Ready()
	{
		CombatSystem.Load();

		EnemyData cryptRatData = GD.Load<EnemyData>("res://scripts/resources/resources_data/enemies/CryptRat.tres");
		enemy = cryptRatData.CreateCharacter();
		player = new Character();
		player.Speed = 11;
		
		turnManager = new TurnManager();
		turnManager.AddCharacter(player);
		turnManager.AddCharacter(enemy);
		turnManager.SortBySpeed();

		testSkill = GD.Load<Skill>("res://scripts/resources/resources_data/skills/TestStrike.tres");

		playerHealthLabel = GetNode<Label>("Label");
		enemyHealthLabel = GetNode<Label>("Label2");
		attackButton = GetNode<Button>("Button");

		attackButton.Pressed += OnAttackPressed;

		UpdateLabels();
		CheckWhoseTurn();
	}

	private void OnAttackPressed()
	{
		CombatSystem.Instance.UseSkill(player, testSkill, enemy);
		UpdateLabels();

		if (enemy.IsDead())
		{
			enemyHealthLabel.Text = "Enemy defeated!";
			attackButton.Disabled = true;
			return;
		}
		turnManager.AdvanceTurn();
		CheckWhoseTurn();
	}
	
	private void CheckWhoseTurn()
	{
		Character current = turnManager.GetCurrentCharacter();
		
		if (current == player)
		{
			attackButton.Disabled = false;
		}
		else
		{
			attackButton.Disabled = true;
			EnemyTurn();
		}
	}
	
	private void EnemyTurn()
	{
		CombatSystem.Instance.UseSkill(enemy, testSkill, player);
		UpdateLabels();
		
		if (player.IsDead())
		{
			playerHealthLabel.Text = "You are defeated....";
			attackButton.Disabled = true;
			return;
		}
		
		turnManager.AdvanceTurn();
		CheckWhoseTurn();
	}

	private void UpdateLabels()
	{
		playerHealthLabel.Text = "Player Health: " + player.Health;
		enemyHealthLabel.Text = "Enemy Health: " + enemy.Health;
	}
}
