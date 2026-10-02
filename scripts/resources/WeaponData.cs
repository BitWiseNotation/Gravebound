using Godot;
using System;
using System.Collections.Generic;


[GlobalClass]
public partial class WeaponData : ItemData {
	[Export]
	public string WeaponName = "";

    [Export]
    public int WeaponLevel;

    [Export]
	public SkillData[] skills { get; private set; } = [];

    [Export]
    public Rarity Rarity;

    [Export]
	public WeaponType Type;


    public override Item CreateItem()
    {
		return new Weapon(this);
    }
}

public class Weapon : Item, IEquippable, ISkillSource {
    List<Skill> ownedSkills = new List<Skill>();
    public IReadOnlyList<Skill> OwnedSkills => ownedSkills;
    public Texture2D Icon => data.icon;
    public string Name => data.Name;

    public readonly WeaponData data;
    public override ItemData Data => data;


    public Weapon(WeaponData data) {
        this.data = data;
    }
    
    public void OnEquip(Inventory inventory) {
        var skills = data.skills;
        for (int i = 0; i < skills.Length; i++) {
            var s = skills[i].CreateSkill(this);
            ownedSkills.Add(s);
        }
        inventory.AddSkillSource(this);
    }

    public void OnUnequip(Inventory inventory)
    {
        inventory.RemoveSkillSource(this);
    }
}
public enum WeaponType
{
	Sword,
	Katana,
	Bow,
	Dagger
}
