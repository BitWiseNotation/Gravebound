using Godot;
using System;

public partial class TestHarness : Node
{
	public override void _Ready()
	{
		CombatSystem.Load();

		ZoneData headZone = new ZoneData();
		headZone.ZoneName = "Head";

		ZoneData legZone = new ZoneData();
		legZone.ZoneName = "Leg";

		SkillData attackSkill = new SkillData();
		attackSkill.SkillName = "Strike";
		attackSkill.Damage = 20;
		attackSkill.ClashPower = 10;

		SkillData strongParry = new SkillData();
		strongParry.SkillName = "Strong Parry";
		strongParry.ClashPower = 20;

		// Test A: Defend, correct zone guess — should be a clean block
		Character defenderA = new Character();
		PendingAction attackA = new PendingAction();
		attackA.Actor = new Character();
		attackA.TargetZone = headZone;
		attackA.Type = ActionType.Attack;
		attackA.UsedSkill = attackSkill;

		PendingAction defendA = new PendingAction();
		defendA.Actor = defenderA;
		defendA.TargetZone = headZone;
		defendA.Type = ActionType.Defend;

		GD.Print("--- Test A: Correct Defend guess (should be clean block) ---");
		GD.Print("Health before: " + defenderA.Health);
		CombatSystem.Instance.ResolveExchange(attackA, defendA);
		GD.Print("Health after: " + defenderA.Health);

		// Test B: Defend, WRONG zone guess — should fall through to normal hit
		Character defenderB = new Character();
		PendingAction attackB = new PendingAction();
		attackB.Actor = new Character();
		attackB.TargetZone = headZone;
		attackB.Type = ActionType.Attack;
		attackB.UsedSkill = attackSkill;

		PendingAction defendB = new PendingAction();
		defendB.Actor = defenderB;
		defendB.TargetZone = legZone;
		defendB.Type = ActionType.Defend;

		GD.Print("--- Test B: Wrong Defend guess (should take full damage) ---");
		GD.Print("Health before: " + defenderB.Health);
		CombatSystem.Instance.ResolveExchange(attackB, defendB);
		GD.Print("Health after: " + defenderB.Health);

		// Test C: Parry where DEFENDER wins the clash — loss streak should reset, no damage
		Character defenderC = new Character();
		defenderC.ConsecutiveClashLosses = 2; // simulate having already lost 2 in a row

		PendingAction attackC = new PendingAction();
		attackC.Actor = new Character();
		attackC.TargetZone = headZone;
		attackC.Type = ActionType.Attack;
		attackC.UsedSkill = attackSkill; // ClashPower 10

		PendingAction parryC = new PendingAction();
		parryC.Actor = defenderC;
		parryC.TargetZone = headZone;
		parryC.Type = ActionType.Parry;
		parryC.UsedSkill = strongParry; // ClashPower 20 — wins

		GD.Print("--- Test C: Defender wins clash (should reset loss streak, no damage) ---");
		GD.Print("Health before: " + defenderC.Health + ", Losses before: " + defenderC.ConsecutiveClashLosses);
		CombatSystem.Instance.ResolveExchange(attackC, parryC);
		GD.Print("Health after: " + defenderC.Health + ", Losses after: " + defenderC.ConsecutiveClashLosses);
	}

	public override void _Process(double delta)
	{
	}
}
