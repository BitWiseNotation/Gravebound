using Godot;
using System;

public enum Rarity
{
	Common,
	Uncommon,
	Rare,
	Legendary
}

public enum WeaponType
{
	Sword,
	Katana,
	Bow,
	Dagger
}

public enum DamageType
{
	Physical,
	Fire,
	Poison,
	Frost
}

[GlobalClass]
public partial class Weapon : Resource
{
	[Export]
	public string WeaponName = "";

	[Export]
	public WeaponType Type;

	[Export]
	public int WeaponBaseDamage;

	[Export]
	public DamageType Damage;

	[Export]
	public float AccuracyModifier = 1.0f;

	[Export]
	public float CritChance = 0.05f;

	[Export]
	public int WeaponRange;

	[Export]
	public int WeaponLevel;

	[Export]
	public Rarity WeaponRarity;

	[Export]
	public StatusEffect WeaponSpecialEffect;

	[Export]
	public float SpecialEffectProcChance = 1.0f;

	[Export]
	public string Description = "";
}
