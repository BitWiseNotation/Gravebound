using Godot;
using System;

public partial class NSkill : Control {
    [Export]
    TextureRect skillSource;
    [Export]
    TextureRect skillIcon;
    NSkillDragPreview preview;
    Skill skill;

    [Export]
    Color disabledColor = new Color(0.1f, 0.1f, 0.1f, 1.0f);
    [Export]
    Color enabledColor = Colors.White;

    public Skill Skill { get => skill; }
    internal void Update(Skill skill)
    {
        this.skill = skill;
        skillIcon.Texture = skill.data.Icon;
    }

    public override Variant _GetDragData(Vector2 atPosition) {
        preview.Enable();
        skillIcon.Modulate = disabledColor;
        return this;
    }

    internal void Init(NSkillDragPreview preview)
    {
        this.preview = preview;
    }

    public override void _Notification(int what)
    {
        if(what != NotificationDragEnd)
        {
            return;
        }

        RefreshUsed();
    }

    public void RefreshUsed()
    {
        if(CombatSystem.Instance.IsSkillUsed(skill))
        {
            skillIcon.Modulate = disabledColor;
        } else
        {
            skillIcon.Modulate = enabledColor;
        }
    }


    public override void _GuiInput(InputEvent @event)
    {
        if(@event is not InputEventMouseButton button)
        {
            return;
        }
        if(button.ButtonIndex != MouseButton.Right)
        {
            return;
        }

        if(!button.Pressed)
        {
            CombatSystem.Instance.RemoveSkill(skill);
            AcceptEvent();
            RefreshUsed();
        }
    }
}
