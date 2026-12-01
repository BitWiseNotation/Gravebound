using Godot;
using System;

[GlobalClass]
public partial class WeaponFragment : Resource
{
	[Export]
	public string FragmentName = "";

	[Export]
	public WeaponType CorrespondingWeaponType;

	[Export]
	public int BonusDamage = 4;

	[Export]
	public int CorruptionCost = 8;

	[Export]
	public string FlavorText = "";

	[Export]
	public Texture2D Icon;
}
