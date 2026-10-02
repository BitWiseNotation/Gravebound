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
	public int Speed = 10;

	[Export]
	public ZoneData[] Zones;

	[Export]
	public SkillData[] AvailableSkills;

	public Character CreateCharacter()
	{
		Character character = new Character();
		character.Init(this);

		return character;
	}
}
