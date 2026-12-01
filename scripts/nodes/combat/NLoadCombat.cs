using Godot;
using System;
using System.Collections.Generic;

public partial class NLoadCombat : Button
{
	[Export]
	Room[] Rooms { get; set; }

	int index = 0;
	bool inRun = false;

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
				CombatSystem.Instance.StartCombat(new EnemyData[] { room.EncounterEnemy }, keepPlayer);
				return;
			}

			if (room.Type == RoomType.Loot)
			{
				string found = CollectLoot(room);
				index++;
				ShowNextRoomText(found);
				return;
			}

			GD.Print("Room '" + room.NodeName + "' (" + room.Type + ") is not playable yet. Skipping.");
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

	void OnCombatEnded(bool victory)
	{
		Disabled = false;

		if (!victory)
		{
			inRun = false;
			Text = "You died. Restart?";
			return;
		}

		index++;
		ShowNextRoomText();
	}
}
