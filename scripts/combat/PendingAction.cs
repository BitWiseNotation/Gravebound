using Godot;
using System;

public enum ActionType
{
	Attack,
	Parry,
	Defend,
	Dodge
}

public partial class PendingAction : GodotObject
{
	public Character Actor;
	public Zone TargetZone;
	public ActionType Type;
	public Skill UsedSkill;
}
