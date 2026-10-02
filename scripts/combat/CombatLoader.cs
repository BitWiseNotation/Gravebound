using Godot;

public partial class CombatLoader : Node
{
	public override void _EnterTree()
	{
		CombatSystem.Load();
	}
}
