using Godot;
using System;

public enum PerkType
{
	IntentOnCrit
}

[GlobalClass]
public partial class PerkData : ItemData
{
	[Export]
	public PerkType Type;

	[Export]
	public int RevealRounds = 3;

	public override Item CreateItem()
	{
		return new Perk(this);
	}
}

public class Perk : Item, IEquippable
{
	public readonly PerkData data;
	public override ItemData Data => data;

	public Perk(PerkData data)
	{
		this.data = data;
	}

	public void OnEquip(Inventory inventory)
	{
	}

	public void OnUnequip(Inventory inventory)
	{
	}
}