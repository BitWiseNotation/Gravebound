using Godot;
using System;

public enum RoomType
{
	Fight,
	Event,
	Loot,
	Puzzle,
	Boss
}

public enum PuzzleType
{
	Lock,
	Riddle
}

[GlobalClass]
public partial class Room : Resource
{
	[Export]
	public string NodeName = "";

	[Export]
	public RoomType Type;

	[Export]
	public EnemyData EncounterEnemy; // used if Type == Fight or Boss

	[Export]
	public string EventDescription = ""; // used if Type == Event

	[Export]
	public WeaponFragment LootReward; // used if Type == Loot

	[Export]
	public PuzzleType Puzzle;

	[Export]
	public string RequiredItemTag = ""; // used if Puzzle == Lock

	[Export]
	public string RiddleText = ""; // used if Puzzle == Riddle

	[Export]
	public string RiddleAnswer = ""; // used if Puzzle == Riddle
}
