using Godot;

public partial class NInfectionVignette : ColorRect
{
	float shown;

	public override void _Ready()
	{
		MouseFilter = MouseFilterEnum.Ignore;
		SetAnchorsPreset(LayoutPreset.FullRect);
	}

	public override void _Process(double delta)
	{
		Character player = CombatSystem.Instance.Player;
		float target = 0f;
		if (player != null && player.MaxCorruption > 0)
		{
			target = (float)player.Corruption / player.MaxCorruption;
		}

		shown = Mathf.Lerp(shown, target, (float)delta * 3f);

		if (Material is ShaderMaterial mat)
		{
			mat.SetShaderParameter("intensity", shown);
		}
	}
}
