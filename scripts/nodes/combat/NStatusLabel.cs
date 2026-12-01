using Godot;
using System.Linq;
using System.Text;

public partial class NStatusLabel : Label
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
		StringBuilder text = new StringBuilder();

		AppendStatuses(text, combat.Player);
		foreach (Character enemy in combat.Enemies)
		{
			AppendStatuses(text, enemy);
		}

		Text = text.ToString();
	}

	void AppendStatuses(StringBuilder text, Character character)
	{
		if (character.IsDead || character.ActiveEffects.Count == 0) return;

		string effects = string.Join(", ", character.ActiveEffects.Select(s => s.Effect.EffectName + " (" + s.TurnsLeft + ")"));
		text.AppendLine(character.Name + ": " + effects);
	}
}
