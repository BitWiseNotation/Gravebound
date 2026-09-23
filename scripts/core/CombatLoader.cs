using Godot;

public partial class CombatLoader : Node
{
	public override void _Ready()
	{
		CombatSystem.Load();
	}
}
