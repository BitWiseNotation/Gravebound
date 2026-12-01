using Godot;
using System;
using System.Collections.Generic;
using System.Linq;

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
    List<WeaponFragment> fragments = new List<WeaponFragment>();

    public IReadOnlyList<Item> Items { get => items; }
    public IReadOnlyList<IEquippable> EquippedItems { get => equippedItems; }
    public IReadOnlyList<WeaponFragment> Fragments { get => fragments; }


    List<Skill> equippedSkills = new List<Skill>();
    public IReadOnlyList<Skill> EquippedSkills { get => equippedSkills; }

    public Action<IReadOnlyList<Item>> AddedItem;
    public Action<WeaponFragment> AddedFragment;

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
        foreach (IEquippable equip in equippedItems)
        {
            if (equip is Perk p && p.data.Type == type)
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

    public void AddFragment(WeaponFragment fragment)
    {
        fragments.Add(fragment);
        AddedFragment?.Invoke(fragment);
    }

    public void ClearFragments()
    {
        fragments.Clear();
    }

    IEnumerable<WeaponFragment> UsableFragments()
    {
        foreach (WeaponFragment fragment in fragments)
        {
            foreach (IEquippable equip in equippedItems)
            {
                if (equip is Weapon weapon && weapon.data.Type == fragment.CorrespondingWeaponType)
                {
                    yield return fragment;
                    break;
                }
            }
        }
    }

    public bool HasUsableFragments()
    {
        return UsableFragments().Any();
    }

    public int GetChannelCost()
    {
        return UsableFragments().Sum(f => f.CorruptionCost);
    }

    public int GetChannelBonus()
    {
        return UsableFragments().Sum(f => f.BonusDamage);
    }

    public int GetDamageBonus(Skill skill)
    {
        if (skill.source is not Weapon weapon)
        {
            return 0;
        }

        int bonus = 0;
        foreach (WeaponFragment fragment in fragments)
        {
            if (fragment.CorrespondingWeaponType == weapon.data.Type)
            {
                bonus += fragment.BonusDamage;
            }
        }
        return bonus;
    }
}
