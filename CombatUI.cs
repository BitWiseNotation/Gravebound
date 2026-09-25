using Godot;
using System;

public partial class CombatUI : Control
{
	private Character player;
	private Character enemy;
	private TurnManager turnManager;
	private Label playerHealthLabel;
	private Label enemyHealthLabel;
	private Label selectionLabel;
	private Label turnLabel;

	private Zone selectedZone;
	private ActionType? selectedAction;

	public override void _Ready()
	{
		CombatSystem.Load();

		EnemyData cryptRatData = GD.Load<EnemyData>("res://scripts/resources/resources_data/enemies/CryptRat.tres");
		enemy = cryptRatData.CreateCharacter();

		player = new Character();
		player.Speed = 12;
		player.AvailableZones.Add(GD.Load<Zone>("res://scripts/resources/resources_data/zones/player/Legs.tres"));
		player.AvailableZones.Add(GD.Load<Zone>("res://scripts/resources/resources_data/zones/player/Torso.tres"));
		player.AvailableZones.Add(GD.Load<Zone>("res://scripts/resources/resources_data/zones/player/Arms.tres"));
		player.AvailableZones.Add(GD.Load<Zone>("res://scripts/resources/resources_data/zones/player/Head.tres"));

		turnManager = new TurnManager();
		turnManager.AddCharacter(player);
		turnManager.AddCharacter(enemy);
		turnManager.SortBySpeed();

		playerHealthLabel = GetNode<Label>("Label");
		enemyHealthLabel = GetNode<Label>("Label2");
		selectionLabel = GetNode<Label>("SelectionLabel");
		turnLabel = GetNode<Label>("TurnLabel");

		GetNode<Button>("LegsButton").Pressed += () => SelectZone(player.AvailableZones[0]);
		GetNode<Button>("TorsoButton").Pressed += () => SelectZone(player.AvailableZones[1]);
		GetNode<Button>("ArmsButton").Pressed += () => SelectZone(player.AvailableZones[2]);
		GetNode<Button>("HeadButton").Pressed += () => SelectZone(player.AvailableZones[3]);

		GetNode<Button>("AttackButton2").Pressed += () => SelectAction(ActionType.Attack);
		GetNode<Button>("ParryButton").Pressed += () => SelectAction(ActionType.Parry);
		GetNode<Button>("DefendButton").Pressed += () => SelectAction(ActionType.Defend);
		GetNode<Button>("DodgeButton").Pressed += () => SelectAction(ActionType.Dodge);

		GetNode<Button>("ConfirmButton").Pressed += OnConfirmPressed;

		UpdateLabels();
		UpdateSelectionLabel();
		UpdateTurnLabel();
	}

	private void SelectZone(Zone zone)
	{
		selectedZone = zone;
		UpdateSelectionLabel();
	}

	private void SelectAction(ActionType action)
	{
		selectedAction = action;
		UpdateSelectionLabel();
	}

	private void UpdateSelectionLabel()
	{
		string zoneText = selectedZone != null ? selectedZone.ZoneName : "none";
		string actionText = selectedAction != null ? selectedAction.ToString() : "none";
		selectionLabel.Text = "Selected: " + zoneText + " + " + actionText;
	}

	private void UpdateTurnLabel()
	{
		Character current = turnManager.GetCurrentCharacter();
		turnLabel.Text = "Turn: " + (current == player ? "Player" : "Enemy");
	}

	private void OnConfirmPressed()
	{
		if (selectedZone == null || selectedAction == null)
		{
			selectionLabel.Text = "Pick a zone AND an action first!";
			return;
		}

		Skill playerSkill = GD.Load<Skill>("res://scripts/resources/resources_data/skills/TestStrike.tres");
		Skill enemySkill = GD.Load<Skill>("res://scripts/resources/resources_data/enemy_skills/Bite.tres");

		PendingAction playerAction = new PendingAction();
		playerAction.Actor = player;
		playerAction.TargetZone = selectedZone;
		playerAction.Type = selectedAction.Value;
		playerAction.UsedSkill = playerSkill;

		Zone enemyZone = enemy.AvailableZones[GD.RandRange(0, enemy.AvailableZones.Count - 1)];
		PendingAction enemyAction = new PendingAction();
		enemyAction.Actor = enemy;
		enemyAction.TargetZone = enemyZone;
		enemyAction.Type = ActionType.Attack;
		enemyAction.UsedSkill = enemySkill;

		if (selectedAction.Value == ActionType.Attack)
		{
			CombatSystem.Instance.ResolveExchange(playerAction, enemyAction);
		}
		else
		{
			CombatSystem.Instance.ResolveExchange(enemyAction, playerAction);
		}

		UpdateLabels();

		selectedZone = null;
		selectedAction = null;
		UpdateSelectionLabel();

		turnManager.AdvanceTurn();
		UpdateTurnLabel();

		if (enemy.IsDead())
		{
			enemyHealthLabel.Text = "Enemy defeated!";
		}
		if (player.IsDead())
		{
			playerHealthLabel.Text = "You were defeated...";
		}
	}

	private void UpdateLabels()
	{
		playerHealthLabel.Text = "Player Health: " + player.Health;
		enemyHealthLabel.Text = "Enemy Health: " + enemy.Health;
	}
}
