using Godot;
using System;
using Godot.Collections;

[GlobalClass]
public partial class Skill : Resource
{
	[Export]
	public string SkillName = "";
	
	[Export]
	public int StaminaCost;
	
	[Export]
	public int Damage;
	
	[Export]
	public int StressDamage;
	
	[Export]
	public StatusEffect AppliedEffect;
	
	[Export]
	public Array<BodyZone> TargetZones = new Array<BodyZone>();
	
	//public BodyZone[] TargetZones;  returns error as I think the godot engine doesn't allow custom array exports
	
	[Export]
	public bool RequiresTwoHands = false;
}
