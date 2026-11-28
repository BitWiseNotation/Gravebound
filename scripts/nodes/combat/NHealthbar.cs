using Godot;
using System;

public partial class NHealthbar : Control {
    Character character;
    [Export]
    ProgressBar bar;

    public void SetCharacter(Character character) {
        this.character = character;
        character.OnDamageTaken += Update;

        bar.MinValue = 0.0;
        bar.MaxValue = 1.0;

        Update();
    }

    private void Update() {
        bar.Value = Mathf.Clamp((float)character.Health / character.MaxHealth, 0f, 1f);
    }
}