using Godot;
using System;
using System.Collections.Generic;

public partial class NSkillPage : Control {

    List<NSkill> skillList = new List<NSkill>();
    [Export]
    PackedScene skillScene;
    [Export]
    Control grid;
    [Export]
    int maxVisibleSkills;
    [Export]
    NSkillDragPreview preview;

    public override void _EnterTree() {
        CombatSystem.Instance.OnStartCombat += UpdateSkillPage;
        CombatSystem.Instance.OnRoundResolved += RefreshSkills;
        for (int i = 0; i < maxVisibleSkills; i++) {
            var nSkill = skillScene.Instantiate<NSkill>();
            skillList.Add(nSkill);
            grid.AddChild(nSkill);
            nSkill.Init(preview);

            nSkill.Visible = false;
        }
    }

    private void UpdateSkillPage() {
        var equippedSkills = Inventory.Instance.EquippedSkills;

        var visible = equippedSkills.Count;

        for (int i = 0; i < maxVisibleSkills; i++) {
            if(i < visible) {
                skillList[i].Visible = true;
                skillList[i].Update(equippedSkills[i]);
            } else {
                skillList[i].Visible = false;
            }
        }
    }

    private void RefreshSkills() {
        foreach (var nSkill in skillList) {
            if (nSkill.Visible) nSkill.RefreshUsed();
        }
    }
}