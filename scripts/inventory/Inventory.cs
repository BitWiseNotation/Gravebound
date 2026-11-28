using Godot;
using System;
using System.Collections.Generic;

public class Inventory
{

    static Inventory instance;
    public static Inventory Instance
    {
        get
        {
            if (instance == null)
            {
                instance = new Inventory();
            }
            return instance;
        }
    }

    List<Item> items = new List<Item>();
    List<IEquippable> equippedItems = new List<IEquippable>();

    public IReadOnlyList<Item> Items { get => items; }
    public IReadOnlyList<IEquippable> EquippedItems { get => equippedItems; }


    List<Skill> equippedSkills = new List<Skill>();
    public IReadOnlyList<Skill> EquippedSkills { get => equippedSkills; }

    public Action<IReadOnlyList<Item>> AddedItem;

    public void RemoveSkillSource(ISkillSource source)
    {
        var skills = source.OwnedSkills;

        foreach (var skill in skills)
        {
            equippedSkills.Remove(skill);
        }
    }
    public void AddSkillSource(ISkillSource source)
    {
        var skills = source.OwnedSkills;
        foreach (var skill in skills) {
            if (equippedSkills.Contains(skill))
            {
                continue;
            }
            equippedSkills.Add(skill);
        }
    }

    public void AddItem(Item item)
    {
        items.Add(item);
        AddedItem?.Invoke(Items);
    }

    public bool TryEquip(Item item)
    {
        if (!items.Contains(item))
        {
            AddItem(item);
        }

        IEquippable equip = item as IEquippable;

        if (equip == null)
        {
            return false;
        }

        equippedItems.Add(equip);
        equip.OnEquip(this);
        return true;
    }

    public void Unequip(IEquippable equip)
    {
        equippedItems.Remove(equip);
    }

    public bool TryGetPerk(PerkType type, out Perk perk)
    {
        foreach (var equipped in equippedItems)
        {
            if (equipped is Perk p && p.data.Type == type)
            {
                perk = p;
                return true;
            }
        }
        perk = null;
        return false;
    }

    public bool HasPerk(PerkType type)
    {
        return TryGetPerk(type, out _);
    }
}