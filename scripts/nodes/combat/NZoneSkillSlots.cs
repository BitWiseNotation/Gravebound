using Godot;
using Putrescence.Core.Nodes.Combat;
using System;
using System.Drawing;
using static Godot.TabContainer;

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


        GD.Print("hovering");

        return character.CanAddSkill(nSKill.Skill, pos);
    }

    public override void _Process(double delta)
    {
        int pos = CalculatePos(GetGlobalMousePosition());
        var rect = new Rect2(Vector2.Zero, Size);
        if (rect.HasPoint(GetLocalMousePosition())) {
            var halfway = Size.X / 2;
            var snapOffset = ((2 * pos) + 1) * (SpacePerZone / 2);
            preview.Snap(GlobalPosition + new Vector2(halfway, snapOffset));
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

        character.TryAddSkill(nSkill.Skill, pos);
        intentSpawner.Update();
    }

    private int CalculatePos(Vector2 atPosition)
    {
        var difference = GlobalPosition - atPosition;
        var y = difference.Y;

        var pos = Mathf.FloorToInt(y / SpacePerZone);
        pos = (character.AvailableZones.Count -1) - pos;
        return pos;
    }
}
