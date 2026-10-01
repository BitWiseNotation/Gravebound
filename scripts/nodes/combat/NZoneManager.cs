using Godot;
using System;

namespace Putrescence.Core.Nodes.Combat;

public partial class NZoneManager : Control {
    Character character;
    public void SetCharacter(Character character) {
        this.character = character;
        if(!character.IsPlayer) {
            Position *= new Vector2(-1, 1);
        }
    }
}
