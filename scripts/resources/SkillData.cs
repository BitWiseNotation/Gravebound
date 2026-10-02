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

    [Export]
    public Texture2D Icon { get; private set; }

    public Skill CreateSkill(ISkillSource source)
    {
        return new Skill(this, source);
    }
}

public class Skill {
    public readonly SkillData data;
    public readonly ISkillSource source;

    public Skill(SkillData data, ISkillSource source)
    {
        this.data = data;
        this.source = source;
    }

    public int slot = 0;

    public void SetSlot(int slot)
    {
        this.slot = slot;
    }

    public int cooldown { get; private set; } = 0;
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