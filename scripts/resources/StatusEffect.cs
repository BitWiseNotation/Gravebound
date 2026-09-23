using Godot;
using System;

[GlobalClass]
public partial class StatusEffect : Resource
{
	[Export]
	public string EffectName = "";
	
	[Export]
	public int Duration;
	
	[Export]
	public int DamangePerRound;
	
	[Export]
	public float DamangeMultiplier = 1.0f;
}
