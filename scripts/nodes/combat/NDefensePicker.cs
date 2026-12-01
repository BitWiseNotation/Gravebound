using Godot;

public partial class NDefensePicker : VBoxContainer
{
	Label label;
	ActionType? chosenAction;
	ZoneData chosenZone;

	public override void _EnterTree()
	{
		CombatSystem.Instance.OnStartCombat += Rebuild;
		CombatSystem.Instance.OnRoundResolved += OnRoundDone;
		CombatSystem.Instance.OnChoiceChanged += Rebuild;
	}

	public override void _ExitTree()
	{
		CombatSystem.Instance.OnStartCombat -= Rebuild;
		CombatSystem.Instance.OnRoundResolved -= OnRoundDone;
		CombatSystem.Instance.OnChoiceChanged -= Rebuild;
	}

	public override void _Process(double delta)
	{
		UpdateLabel();
	}

	void OnRoundDone()
	{
		chosenAction = null;
		chosenZone = null;
		Rebuild();
	}

	void Rebuild()
	{
		foreach (Node child in GetChildren())
		{
			RemoveChild(child);
			child.QueueFree();
		}

		CombatSystem combat = CombatSystem.Instance;

		label = new Label();
		AddChild(label);

		if (combat.Phase == TurnPhase.PlayerChoice)
		{
			HBoxContainer menu = new HBoxContainer();
			AddChild(menu);

			AddMenuButton(menu, "Skills", PlayerAction.Skills, true);
			AddMenuButton(menu, "Defend", PlayerAction.Brace, true);
			AddMenuButton(menu, "Buff", PlayerAction.None, false);
			AddMenuButton(menu, "Debuff", PlayerAction.None, false);
			AddMenuButton(menu, "Perk", PlayerAction.None, false);

			if (combat.ChosenAction == PlayerAction.Skills) AddChannelButton();
			if (combat.ChosenAction == PlayerAction.Brace) BuildDefenseButtons();
		}
		else if (combat.Phase == TurnPhase.PlayerAttacks)
		{
			AddChannelButton();
		}
		else if (combat.Phase == TurnPhase.PlayerDefends)
		{
			BuildDefenseButtons();
		}

		UpdateLabel();
	}

	void AddChannelButton()
	{
		CombatSystem combat = CombatSystem.Instance;
		if (!combat.CanChannel) return;

		Button b = new Button();
		b.Text = "Channel Fragment (+" + Inventory.Instance.GetChannelBonus() + " damage, +" + Inventory.Instance.GetChannelCost() + " infection)";
		if (combat.ChannelIsFatal) b.Text += " - FATAL";
		b.ToggleMode = true;
		b.ButtonPressed = combat.ChannelFragments;
		b.Pressed += () => CombatSystem.Instance.ToggleChannel();
		AddChild(b);
	}

	void AddMenuButton(Control parent, string text, PlayerAction action, bool enabled)
	{
		Button b = new Button();
		b.Text = text;
		b.Disabled = !enabled;
		b.ToggleMode = true;
		b.ButtonPressed = enabled && CombatSystem.Instance.ChosenAction == action;
		if (enabled) b.Pressed += () => CombatSystem.Instance.ChoosePlayerAction(action);
		parent.AddChild(b);
	}

	void BuildDefenseButtons()
	{
		HBoxContainer actions = new HBoxContainer();
		AddChild(actions);
		AddActionButton(actions, "Parry", ActionType.Parry);
		AddActionButton(actions, "Defend", ActionType.Defend);
		AddActionButton(actions, "Dodge", ActionType.Dodge);

		HBoxContainer zones = new HBoxContainer();
		AddChild(zones);
		foreach (ZoneData zone in CombatSystem.Instance.Player.AvailableZones)
		{
			ZoneData z = zone;
			Button b = new Button();
			b.Text = z.ZoneName;
			b.Pressed += () => { chosenZone = z; Apply(); };
			zones.AddChild(b);
		}
	}

	void AddActionButton(Control parent, string text, ActionType type)
	{
		Button b = new Button();
		b.Text = text;
		b.Pressed += () => { chosenAction = type; Apply(); };
		parent.AddChild(b);
	}

	void Apply()
	{
		if (chosenAction != null && chosenZone != null)
		{
			CombatSystem.Instance.SetPlayerDefense(chosenAction.Value, chosenZone);
		}
		UpdateLabel();
	}

	void UpdateLabel()
	{
		if (label == null) return;

		CombatSystem combat = CombatSystem.Instance;
		string text = combat.PhaseText;

		bool showDefense = combat.Phase == TurnPhase.PlayerDefends
			|| (combat.Phase == TurnPhase.PlayerChoice && combat.ChosenAction == PlayerAction.Brace);

		if (showDefense)
		{
			string a = chosenAction != null ? chosenAction.ToString() : "?";
			string z = chosenZone != null ? chosenZone.ZoneName : "?";
			text += "\nDefense: " + a + " on " + z;
		}

		if (combat.Player != null)
		{
			text += "\nStamina: " + combat.Player.Stamina + "/" + combat.Player.MaxStamina
				+ " (planned: " + combat.PlannedStaminaCost + ")";
			text += "\nInfection: " + combat.Player.Corruption + "/" + combat.Player.MaxCorruption;

			if (combat.ChannelFragments)
			{
				text += "\nChanneling: +" + Inventory.Instance.GetChannelBonus() + " damage, +"
					+ Inventory.Instance.GetChannelCost() + " infection when you confirm";
				if (combat.ChannelIsFatal) text += "\nWARNING: this will consume you";
			}
		}

		label.Text = text;
	}
}
