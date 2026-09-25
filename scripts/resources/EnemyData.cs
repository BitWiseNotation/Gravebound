using Godot;
using System;

[GlobalClass]
public partial class EnemyData : Resource
{
	[Export]
	public string EnemyName = "";
	
	[Export]
	public int Health;
	
	[Export]
	public int BaseDamage;
	
	[Export]
	public int Speed = 10;
	
	[Export]
	public Skill[] AvailableSkills;
	
	public Character CreateCharacter()
	{
		Character character = new Character();
		character.Health = Health;
		character.Speed = Speed;
		return character;
	}
}
