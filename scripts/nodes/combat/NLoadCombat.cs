using Godot;
using System;
using System.Collections.Generic;

public partial class NLoadCombat : Button
{
	[Export]
	Room[] Rooms { get; set; }

	int index = 0;
	bool inRun = false;
	bool playerReady = false;
	Room currentRiddle;
	EnemyData currentEnemy;
	List<EnemyData> defeated = new List<EnemyData>();
	NRuneRiddlePanel riddlePanel;
	NReincarnationOverlay overlay;

	public override void _EnterTree()
	{
		CombatSystem.Instance.OnCombatEnded += OnCombatEnded;
	}

	public override void _ExitTree()
	{
		CombatSystem.Instance.OnCombatEnded -= OnCombatEnded;
	}

	public override void _Ready()
	{
		Text = "Start Dungeon";

		riddlePanel = new NRuneRiddlePanel();
		AddChild(riddlePanel);
		riddlePanel.Finished += OnRiddleFinished;

		overlay = new NReincarnationOverlay();
		AddChild(overlay);
	}

	public override void _Pressed()
	{
		if (Rooms == null || Rooms.Length == 0)
		{
			GD.Print("No rooms assigned. Set Rooms on the Load Combat button.");
			return;
		}

		if (!inRun)
		{
			index = 0;
			inRun = true;
			playerReady = false;
			currentEnemy = null;
			defeated.Clear();
			Inventory.Instance.ClearFragments();
			EnterRoom(false);
		}
		else
		{
			EnterRoom(true);
		}
	}

	void EnterRoom(bool keepPlayer)
	{
		while (index < Rooms.Length)
		{
			Room room = Rooms[index];

			if (room == null)
			{
				index++;
				continue;
			}

			bool fightable = (room.Type == RoomType.Fight || room.Type == RoomType.Boss) && room.EncounterEnemy != null;

			if (fightable)
			{
				Disabled = true;
				Text = room.NodeName + " (" + (index + 1) + "/" + Rooms.Length + ")";
				GD.Print("Entering " + room.NodeName + ".");
				currentEnemy = room.EncounterEnemy;
				playerReady = true;
				CombatSystem.Instance.StartCombat(new EnemyData[] { room.EncounterEnemy }, keepPlayer);
				return;
			}

			bool riddleRoom = room.Type == RoomType.Puzzle
				&& room.Puzzle == PuzzleType.Riddle
				&& !string.IsNullOrWhiteSpace(room.RiddleAnswer)
				&& !string.IsNullOrWhiteSpace(room.RiddleText);

			if (riddleRoom)
			{
				Disabled = true;
				Text = room.NodeName + " (" + (index + 1) + "/" + Rooms.Length + ")";
				GD.Print("Entering " + room.NodeName + ".");
				currentRiddle = room;
				currentEnemy = null;
				riddlePanel.Open(room);
				return;
			}

			if (room.Type == RoomType.Loot)
			{
				string found = CollectLoot(room);
				index++;
				ShowNextRoomText(found);
				return;
			}

			GD.Print("Room '" + room.NodeName + "' (" + room.Type + ", puzzle " + room.Puzzle + ", text " + (string.IsNullOrWhiteSpace(room.RiddleText) ? "EMPTY" : "ok") + ", answer " + (string.IsNullOrWhiteSpace(room.RiddleAnswer) ? "EMPTY" : "ok") + ") is not playable yet. Skipping.");
			index++;
		}

		inRun = false;
		Text = "Dungeon cleared! Restart?";
	}

	string CollectLoot(Room room)
	{
		GD.Print("You search " + room.NodeName + ".");

		if (room.LootReward == null)
		{
			GD.Print("It is empty.");
			return "Empty cache";
		}

		WeaponFragment fragment = room.LootReward;
		Inventory.Instance.AddFragment(fragment);

		GD.Print("You found: " + fragment.FragmentName + ". " + fragment.FlavorText);
		GD.Print("Channel it on an attack turn: +" + fragment.BonusDamage + " damage, +" + fragment.CorruptionCost + " infection.");
		return "Found " + fragment.FragmentName;
	}

	string RiddleReward(Room room)
	{
		if (room.LootReward == null)
		{
			return "Riddle solved";
		}

		WeaponFragment fragment = room.LootReward;
		Inventory.Instance.AddFragment(fragment);

		GD.Print("The stone yields a reward: " + fragment.FragmentName + ". " + fragment.FlavorText);
		GD.Print("Channel it on an attack turn: +" + fragment.BonusDamage + " damage, +" + fragment.CorruptionCost + " infection.");
		return "Solved: found " + fragment.FragmentName;
	}

	void ShowNextRoomText(string prefix = "")
	{
		if (index >= Rooms.Length)
		{
			inRun = false;
			Text = "Dungeon cleared! Restart?";
			return;
		}

		string label = "Next Room (" + (index + 1) + "/" + Rooms.Length + ")";
		Text = prefix == "" ? label : prefix + " - " + label;
	}

	void OnRiddleFinished(bool solved)
	{
		if (solved)
		{
			Disabled = false;
			string prefix = RiddleReward(currentRiddle);
			index++;
			ShowNextRoomText(prefix);
			return;
		}

		Reincarnate();
	}

	void Reincarnate()
	{
		if (defeated.Count == 0)
		{
			Disabled = false;
			GD.Print("The runes fall silent. Nothing answers.");
			index++;
			ShowNextRoomText("The runes fall silent");
			return;
		}

		EnemyData risen = defeated[GD.RandRange(0, defeated.Count - 1)];

		Disabled = true;
		Text = "Risen: " + risen.EnemyName;

		string line = "Thou hast named falsely, and the runes curdle upon the stone.\n\nThat which thou hast slain rises once more...\n\n" + risen.EnemyName;

		overlay.Play(line, () =>
		{
			currentEnemy = risen;
			playerReady = true;
			CombatSystem.Instance.StartCombat(new EnemyData[] { risen }, true);
		});
	}

	void OnCombatEnded(bool victory)
	{
		Disabled = false;

		if (!victory)
		{
			inRun = false;
			Text = "You died. Restart?";
			return;
		}

		if (currentEnemy != null && !defeated.Contains(currentEnemy))
		{
			defeated.Add(currentEnemy);
		}
		currentEnemy = null;

		index++;
		ShowNextRoomText();
	}
}
