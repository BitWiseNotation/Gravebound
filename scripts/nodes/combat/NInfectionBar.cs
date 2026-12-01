using Godot;

public partial class NInfectionBar : ProgressBar
{
	public override void _Ready()
	{
		MinValue = 0;
		MaxValue = 100;
		ShowPercentage = false;
	}

	public override void _Process(double delta)
	{
		Character player = CombatSystem.Instance.Player;
		if (player == null)
		{
			Value = 0;
			return;
		}

		MaxValue = player.MaxCorruption;
		Value = player.Corruption;
	}
}
