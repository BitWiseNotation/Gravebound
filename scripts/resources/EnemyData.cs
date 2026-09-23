using Godot;
using System;

public partial class EnemyData : Resource
{
	[Export]
	public string EnemyName = "";
	
	[Export]
	public int Health;
	
	[Export]
	public int BaseDamage;
	
	[Export]
	public Skill[] AvailableSkills;
}
