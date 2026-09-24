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

	public override void _Ready()
	{
		CombatSystem.Load();

		EnemyData cryptRatData = GD.Load<EnemyData>("res://scripts/resources/resources_data/enemies/CryptRat.tres");
		enemy = cryptRatData.CreateCharacter();
		player = new Character();

		testSkill = GD.Load<Skill>("res://scripts/resources/resources_data/skills/TestStrike.tres");

		playerHealthLabel = GetNode<Label>("Label");
		enemyHealthLabel = GetNode<Label>("Label2");
		attackButton = GetNode<Button>("Button");

		attackButton.Pressed += OnAttackPressed;

		UpdateLabels();
	}

	private void OnAttackPressed()
	{
		CombatSystem.Instance.UseSkill(player, testSkill, enemy);
		UpdateLabels();

		if (enemy.IsDead())
		{
			enemyHealthLabel.Text = "Enemy defeated!";
			attackButton.Disabled = true;
		}
	}

	private void UpdateLabels()
	{
		playerHealthLabel.Text = "Player Health: " + player.Health;
		enemyHealthLabel.Text = "Enemy Health: " + enemy.Health;
	}
}
