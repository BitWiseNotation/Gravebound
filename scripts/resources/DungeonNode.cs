using Godot;
using System;

public enum NodeType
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
public partial class DungeonNode : Resource
{
	[Export]
	public string NodeName = "";

	[Export]
	public NodeType Type;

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

	[Export]
	public Godot.Collections.Array<DungeonNode> ConnectedNodes = new Godot.Collections.Array<DungeonNode>();

	[Export]
	public bool IsCompleted = false;
}
