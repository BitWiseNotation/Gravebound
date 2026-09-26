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
	private Label resultLabel;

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
		resultLabel = GetNode<Label>("ResultLabel");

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

	private bool combatOver = false;
	private void OnConfirmPressed()
{
	if (combatOver) return;

	if (selectedZone == null || selectedAction == null)
	{
		selectionLabel.Text = "Pick a zone AND an action first!";
		return;
	}

	Skill playerSkill = GD.Load<Skill>("res://scripts/resources/resources_data/skills/TestStrike.tres");
	Skill enemySkill = GD.Load<Skill>("res://scripts/resources/resources_data/enemy_skills/Bite.tres");

	if (selectedAction.Value == ActionType.Attack)
	{
		PendingAction playerAttack = new PendingAction();
		playerAttack.Actor = player;
		playerAttack.TargetZone = selectedZone;
		playerAttack.Type = ActionType.Attack;
		playerAttack.UsedSkill = playerSkill;

		// Simple AI: enemy randomly Dodges, Parries, or Defends a random zone
		ActionType[] possibleDefenses = { ActionType.Dodge, ActionType.Parry, ActionType.Defend };
		ActionType enemyChoice = possibleDefenses[GD.RandRange(0, possibleDefenses.Length - 1)];
		Zone enemyZone = enemy.AvailableZones[GD.RandRange(0, enemy.AvailableZones.Count - 1)];

		PendingAction enemyDefense = new PendingAction();
		enemyDefense.Actor = enemy;
		enemyDefense.TargetZone = enemyZone;
		enemyDefense.Type = enemyChoice;
		enemyDefense.UsedSkill = enemySkill; // needed for clash comparison if Parry is chosen

		string result = CombatSystem.Instance.ResolveExchange(playerAttack, enemyDefense);
		resultLabel.Text = result;
	}
	else
	{
		Zone enemyZone = enemy.AvailableZones[GD.RandRange(0, enemy.AvailableZones.Count - 1)];
		PendingAction enemyAttack = new PendingAction();
		enemyAttack.Actor = enemy;
		enemyAttack.TargetZone = enemyZone;
		enemyAttack.Type = ActionType.Attack;
		enemyAttack.UsedSkill = enemySkill;

		PendingAction playerDefense = new PendingAction();
		playerDefense.Actor = player;
		playerDefense.TargetZone = selectedZone;
		playerDefense.Type = selectedAction.Value;
		playerDefense.UsedSkill = playerSkill;

		string result = CombatSystem.Instance.ResolveExchange(enemyAttack, playerDefense);
		resultLabel.Text = result;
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
		combatOver = true;
	}
	if (player.IsDead())
	{
		playerHealthLabel.Text = "You were defeated...";
		combatOver = true;
	}
}

	private void UpdateLabels()
	{
		playerHealthLabel.Text = "Player Health: " + player.Health;
		enemyHealthLabel.Text = "Enemy Health: " + enemy.Health;
	}
}
