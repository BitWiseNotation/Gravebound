using Godot;
using Putrescence.Core.Nodes.Combat;
using System;
using System.Linq;

public partial class NZoneSkillSlots : Control
{
	[Export]
	float SpacePerZone = 100;
	Character character;
	NSkillDragPreview preview;
	[Export]
	NIntentSpawner intentSpawner;

	public void Init(Character character, NSkillDragPreview preview)
	{
		this.character = character;
		this.preview = preview;
	}

	public override bool _CanDropData(Vector2 atPosition, Variant data)
	{
		var nSKill = data.As<NSkill>();
		if (nSKill == null)
		{
			return false;
		}

		int pos = CalculatePos(atPosition);
		if (!HasZoneAt(pos))
		{
			return false;
		}

		return character.CanAddSkill(nSKill.Skill, pos);
	}

	public override void _Process(double delta)
	{
		var rect = new Rect2(Vector2.Zero, Size);
		if (rect.HasPoint(GetLocalMousePosition())) {
			int pos = CalculatePos(GetLocalMousePosition());
			var halfway = Size.X / 2;
			var snapY = Size.Y - (((2 * pos) + 1) * (SpacePerZone / 2));
			preview.Snap(GlobalPosition + new Vector2(halfway, snapY));
		}
	}

	public override void _DropData(Vector2 atPosition, Variant data)
	{
		var nSkill = data.As<NSkill>();
		if (nSkill == null)
		{
			return;
		}

		int pos = CalculatePos(atPosition);
		if (!HasZoneAt(pos))
		{
			return;
		}

		character.TryAddSkill(nSkill.Skill, pos);
		GD.Print("Placed " + nSkill.Skill.data.SkillName + " on slot " + pos + " (" + (character.IsPlayer ? "player" : "enemy") + " column)");
		intentSpawner?.Update();
	}

	private bool HasZoneAt(int pos)
	{
		return character.AvailableZones.Any(z => z.Position == pos);
	}

	private int CalculatePos(Vector2 localPosition)
	{
		return Mathf.FloorToInt((Size.Y - localPosition.Y) / SpacePerZone);
	}
}
