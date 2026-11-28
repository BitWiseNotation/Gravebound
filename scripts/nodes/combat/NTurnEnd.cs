using Godot;

public partial class NTurnEnd : Button
{
	public override void _Pressed()
	{
		CombatSystem.Instance.ConfirmTurn();
	}
}
