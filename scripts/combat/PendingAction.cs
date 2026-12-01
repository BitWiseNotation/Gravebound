using Godot;
using System;

public enum ActionType
{
	Attack,
	Parry,
	Defend,
	Dodge
}

public class PendingAction
{
	public Character Actor;
	public ZoneData TargetZone;
	public ActionType Type;
	public SkillData UsedSkill;
	public int BonusDamage;
}
