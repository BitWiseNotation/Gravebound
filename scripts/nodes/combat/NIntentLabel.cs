using Godot;
using System.Text;

public partial class NIntentLabel : Label
{
	public override void _EnterTree()
	{
		CombatSystem.Instance.OnStartCombat += Refresh;
		CombatSystem.Instance.OnRoundResolved += Refresh;
	}

	public override void _ExitTree()
	{
		CombatSystem.Instance.OnStartCombat -= Refresh;
		CombatSystem.Instance.OnRoundResolved -= Refresh;
	}

	void Refresh()
	{
		CombatSystem combat = CombatSystem.Instance;

		if (!combat.HasIntentPerk)
		{
			Text = "";
			return;
		}

		if (!combat.IntentVisible)
		{
			Text = "Enemy intent: ???";
			return;
		}

		StringBuilder text = new StringBuilder();
		text.AppendLine("Enemy intent (" + combat.IntentRevealRounds + " enemy turns left)");
		foreach (Character enemy in combat.Enemies)
		{
			if (enemy.IsDead) continue;
			PendingAction intent = combat.GetIntent(enemy);
			if (intent == null) continue;

			if (intent.Type == ActionType.Attack)
			{
				text.AppendLine("Will attack with " + intent.UsedSkill.SkillName + " on your " + intent.TargetZone.ZoneName);
			}
			else
			{
				text.AppendLine("Will " + intent.Type + " its " + intent.TargetZone.ZoneName);
			}
		}
		Text = text.ToString();
	}
}
