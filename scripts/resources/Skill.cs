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
	public bool RequiresTwoHands = false;
	
	[Export]
	public int ClashPower;
}
