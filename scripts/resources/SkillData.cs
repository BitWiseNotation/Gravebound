using Godot;
using System;
using Godot.Collections;

[GlobalClass]
public partial class SkillData : Resource {
	[Export]
	public string SkillName = "";
	
    [Export]
    public Rarity Rarity;

	[Export]
	public int StaminaCost;
	
	[Export]
	public int Damage;
	
	[Export]
	public int StressDamage;

    [Export]
    public DamageType DamageType;

    [Export]
    public float AccuracyModifier = 1.0f;

    [Export]
    public float CritChance = 0.05f;

    [Export]
    public int Range;

	[Export]
	public StatusEffect AppliedEffect;
    [Export]
    public float AppliedEffectProcChance = 1.0f;

    [Export]
	public bool RequiresTwoHands = false;
	
	[Export]
	public int ClashPower;
    public Skill CreateSkill(ISkillSource source)
    {
        return new Skill();
    }
}

public class Skill {
    public int cooldown { get; private set; }
}

public enum DamageType {
    Physical,
    Fire,
    Poison,
    Frost
}

public enum Rarity
{
    Common,
    Uncommon,
    Rare,
    Legendary
}