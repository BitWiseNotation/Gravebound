using Godot;
using System;

public partial class NSkill : Control {

    public ISkillSource source;

    [Export]
    TextureRect skillSource;
    [Export]
    Control SkillBlock;

}
