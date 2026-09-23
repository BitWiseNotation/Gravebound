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
	public string FlavorText = "";

	[Export]
	public Texture2D Icon;
}
