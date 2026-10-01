using Godot;
using System;

public partial class NSkill : Control {

    public ISkillSource source;

    [Export]
    TextureRect skillSource;
    [Export]
    TextureRect skillIcon;

    internal void Update(Skill skill) {
        skillIcon.Texture = skill.data.Icon;
    }
}
