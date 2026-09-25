using Godot;
using System;

public partial class TestHarness : Node
{
	public override void _Ready()
	{
		CombatSystem.Load();

		Zone headZone = new Zone();
		headZone.ZoneName = "Head";

		Skill strongAttack = new Skill();
		strongAttack.SkillName = "Heavy Strike";
		strongAttack.Damage = 20;
		strongAttack.ClashPower = 15;

		Skill weakParry = new Skill();
		weakParry.SkillName = "Weak Parry";
		weakParry.ClashPower = 5;

		Character attacker = new Character();
		Character defender = new Character();
		defender.EquippedWeapon = new Weapon();

		GD.Print("--- Clash test: defender loses 3 clashes in a row ---");

		for (int i = 1; i <= 3; i++)
		{
			PendingAction attackAction = new PendingAction();
			attackAction.Actor = attacker;
			attackAction.TargetZone = headZone;
			attackAction.Type = ActionType.Attack;
			attackAction.UsedSkill = strongAttack;

			PendingAction parryAction = new PendingAction();
			parryAction.Actor = defender;
			parryAction.TargetZone = headZone;
			parryAction.Type = ActionType.Parry;
			parryAction.UsedSkill = weakParry;

			GD.Print("Clash " + i + " — Health before: " + defender.Health + ", Losses before: " + defender.ConsecutiveClashLosses);
			CombatSystem.Instance.ResolveExchange(attackAction, parryAction);
			GD.Print("Clash " + i + " — Health after: " + defender.Health + ", Losses after: " + defender.ConsecutiveClashLosses + ", Weapon: " + (defender.EquippedWeapon == null ? "SHATTERED" : "intact"));
		}
	}

	public override void _Process(double delta)
	{
	}
}
