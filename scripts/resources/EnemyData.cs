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
		character.Health = Health;
		character.Speed = Speed;

		if (Zones != null)
		{
			foreach (ZoneData zone in Zones)
			{
				character.AvailableZones.Add(zone);
			}
		}

		return character;
	}
}
