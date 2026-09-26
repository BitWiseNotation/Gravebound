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
	private bool combatOver = false;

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
		RefreshForCurrentTurn();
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

	private void RefreshForCurrentTurn()
	{
		Character current = turnManager.GetCurrentCharacter();
		bool isPlayerTurn = current == player;

		turnLabel.Text = "Turn: " + (isPlayerTurn ? "Player (attacking)" : "Enemy (defend!)");

		GetNode<Button>("AttackButton2").Disabled = !isPlayerTurn;
		GetNode<Button>("ParryButton").Disabled = isPlayerTurn;
		GetNode<Button>("DefendButton").Disabled = isPlayerTurn;
		GetNode<Button>("DodgeButton").Disabled = isPlayerTurn;
	}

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

		Character current = turnManager.GetCurrentCharacter();
		string result;

		if (current == player)
		{
			// Player's turn — player attacks, enemy auto-defends
			PendingAction playerAttack = new PendingAction();
			playerAttack.Actor = player;
			playerAttack.TargetZone = selectedZone;
			playerAttack.Type = ActionType.Attack;
			playerAttack.UsedSkill = playerSkill;

			ActionType[] possibleDefenses = { ActionType.Dodge, ActionType.Parry, ActionType.Defend };
			ActionType enemyChoice = possibleDefenses[GD.RandRange(0, possibleDefenses.Length - 1)];
			Zone enemyZone = enemy.AvailableZones[GD.RandRange(0, enemy.AvailableZones.Count - 1)];

			PendingAction enemyDefense = new PendingAction();
			enemyDefense.Actor = enemy;
			enemyDefense.TargetZone = enemyZone;
			enemyDefense.Type = enemyChoice;
			enemyDefense.UsedSkill = enemySkill;

			result = CombatSystem.Instance.ResolveExchange(playerAttack, enemyDefense);
		}
		else
		{
			// Enemy's turn — enemy auto-attacks, player defends using their selection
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

			result = CombatSystem.Instance.ResolveExchange(enemyAttack, playerDefense);
		}

		resultLabel.Text = result;
		UpdateLabels();

		selectedZone = null;
		selectedAction = null;
		UpdateSelectionLabel();

		if (enemy.IsDead())
		{
			enemyHealthLabel.Text = "Enemy defeated!";
			combatOver = true;
			return;
		}
		if (player.IsDead())
		{
			playerHealthLabel.Text = "You were defeated...";
			combatOver = true;
			return;
		}

		turnManager.AdvanceTurn();
		CheckForStun();
		RefreshForCurrentTurn();
	}

	private void UpdateLabels()
	{
		playerHealthLabel.Text = "Player Health: " + player.Health;
		enemyHealthLabel.Text = "Enemy Health: " + enemy.Health;
	}
	private void CheckForStun()
	{
		Character current = turnManager.GetCurrentCharacter();

		if (current.StunnedTurns > 0)
		{
			current.StunnedTurns--;
			resultLabel.Text = (current == player ? "You are" : "Enemy is") + " stunned and skips this turn!";
			turnManager.AdvanceTurn();
		}
	}
}
