using Godot;
using System;

namespace Putrescence.Core.Nodes.Combat;

public partial class NZoneManager : Control {
    [Export]
    NZoneSkillSlots slots;
    Character character;

    public void Init(Character character, NSkillDragPreview dragPreview) {
        this.character = character;
        //flip if not player
        if(!character.IsPlayer) {
            Position *= new Vector2(-1, 1);
        }
        slots.Init(character, dragPreview);
    }
}
