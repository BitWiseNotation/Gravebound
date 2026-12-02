using Godot;
using System.Collections.Generic;

public partial class NInfectionVeins : Control
{
	class Chain
	{
		public List<Vector2> Points = new List<Vector2>();
		public float Width;
		public float AppearsAt;
	}

	[Export] public int TrunkCount = 12;
	[Export] public float StepLength = 20f;
	[Export] public float BaseWidth = 11f;
	[Export] public int Seed = 7;
	[Export] public Color VeinColor = new Color(0.012f, 0f, 0.02f, 1f);
	[Export] public Color SheenColor = new Color(0.22f, 0.12f, 0.28f, 0.55f);

	List<Chain> chains = new List<Chain>();
	RandomNumberGenerator rng = new RandomNumberGenerator();
	float shown;
	Vector2 builtSize;

	public override void _Ready()
	{
		MouseFilter = MouseFilterEnum.Ignore;
		SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
		Resized += OnResized;
		OnResized();
	}

	void OnResized()
	{
		if (Size.X < 10f || Size.Y < 10f) return;
		if (Size == builtSize) return;
		Generate();
		QueueRedraw();
	}

	Vector2 PerimeterPoint(float u)
	{
		float w = Size.X;
		float h = Size.Y;
		float d = u * 2f * (w + h);

		if (d < w) return new Vector2(d, 0f);
		d -= w;
		if (d < h) return new Vector2(w, d);
		d -= h;
		if (d < w) return new Vector2(w - d, h);
		d -= w;
		return new Vector2(0f, h - d);
	}

	void Generate()
	{
		chains.Clear();
		builtSize = Size;
		rng.Seed = (ulong)Seed;

		for (int i = 0; i < TrunkCount; i++)
		{
			float u = (i + rng.Randf() * 0.8f) / TrunkCount;
			Vector2 start = PerimeterPoint(u);
			Vector2 toCenter = (Size * 0.5f - start).Normalized();
			float angle = toCenter.Angle() + rng.RandfRange(-0.6f, 0.6f);
			int steps = rng.RandiRange(26, 46);
			float appears = rng.RandfRange(0f, 0.55f);
			Grow(start, angle, steps, BaseWidth * rng.RandfRange(0.8f, 1.2f), appears, 0);
		}
	}

	void Grow(Vector2 start, float angle, int steps, float width, float appears, int depth)
	{
		Chain chain = new Chain();
		chain.Width = width;
		chain.AppearsAt = appears;
		chains.Add(chain);

		Vector2 pos = start;
		chain.Points.Add(pos);

		for (int i = 0; i < steps; i++)
		{
			angle += rng.RandfRange(-0.42f, 0.42f);
			float step = StepLength * (1f - 0.3f * depth);
			pos += Vector2.FromAngle(angle) * step;
			chain.Points.Add(pos);

			if (depth < 2 && i > 3 && i < steps - 4 && rng.Randf() < 0.13f)
			{
				float side = rng.Randf() < 0.5f ? -1f : 1f;
				float childAngle = angle + side * rng.RandfRange(0.5f, 1.1f);
				int childSteps = Mathf.Max(5, (int)(steps * rng.RandfRange(0.25f, 0.5f)));
				float childAppears = Mathf.Min(appears + (float)i / steps * 0.2f + 0.02f, 0.8f);
				Grow(pos, childAngle, childSteps, width * 0.55f, childAppears, depth + 1);
			}
		}
	}

	public override void _Process(double delta)
	{
		Character player = CombatSystem.Instance.Player;
		float target = 0f;
		if (player != null && player.MaxCorruption > 0)
		{
			target = (float)player.Corruption / player.MaxCorruption;
		}

		float next = Mathf.Lerp(shown, target, (float)delta * 2.5f);
		if (Mathf.Abs(next - target) < 0.0005f) next = target;

		if (!Mathf.IsEqualApprox(next, shown))
		{
			shown = next;
			QueueRedraw();
		}

		float time = (float)Time.GetTicksMsec() / 1000f;
		Modulate = new Color(1f, 1f, 1f, 0.92f + 0.08f * Mathf.Sin(time * Mathf.Lerp(1.5f, 5f, shown)));
	}

	float WidthAt(Chain c, int i, int count, int visible)
	{
		float t = (float)i / (count - 1);
		float width = Mathf.Max(1.2f, c.Width * Mathf.Pow(1f - t, 0.9f));
		float tip = Mathf.Clamp((visible - 1 - i) / 4f, 0.25f, 1f);
		return width * tip;
	}

	public override void _Draw()
	{
		if (shown <= 0.001f) return;

		foreach (Chain c in chains)
		{
			float frac = Mathf.Clamp((shown - c.AppearsAt) / 0.2f, 0f, 1f);
			if (frac <= 0f) continue;

			int count = c.Points.Count;
			int visible = Mathf.Min(count, Mathf.Max(2, Mathf.CeilToInt(frac * count)));

			for (int i = 0; i < visible - 1; i++)
			{
				float width = WidthAt(c, i, count, visible);
				DrawLine(c.Points[i], c.Points[i + 1], VeinColor, width, true);
				DrawCircle(c.Points[i], width * 0.5f, VeinColor);
			}
		}

		foreach (Chain c in chains)
		{
			float frac = Mathf.Clamp((shown - c.AppearsAt) / 0.2f, 0f, 1f);
			if (frac <= 0f) continue;

			int count = c.Points.Count;
			int visible = Mathf.Min(count, Mathf.Max(2, Mathf.CeilToInt(frac * count)));

			for (int i = 0; i < visible - 1; i++)
			{
				float width = WidthAt(c, i, count, visible);
				if (width < 3f) continue;
				Vector2 off = new Vector2(-width * 0.18f, -width * 0.18f);
				DrawLine(c.Points[i] + off, c.Points[i + 1] + off, SheenColor, width * 0.25f);
			}
		}
	}
}
