using Godot;
using System;

namespace Putrescence.Core.Nodes.Combat;
public partial class NCharacter : Control {

	[Export]
	NHealthbar healthbar;

    [Export]
    NZoneManager zoneManager;
    private Character character;

    public void Init(Character character) {
		this.character = character;
		healthbar.SetCharacter(character);
		zoneManager.SetCharacter(character);
	}
}
