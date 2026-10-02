using Godot;
using System;
using System.Collections.Generic;

public interface ISkillSource {
    public Texture2D Icon { get; }
    public string Name { get;  }
    public IReadOnlyList<Skill> OwnedSkills { get; }

}
