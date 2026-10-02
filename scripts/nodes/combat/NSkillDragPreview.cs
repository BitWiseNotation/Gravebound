using Godot;
using System;
using GodotTask;

public partial class NSkillDragPreview : Control
{

    public override void _EnterTree()
    {
        Visible = false;
    }
    internal void Enable() {
        Visible = true;
    }

    bool snap = false;
    Vector2 SnapPosition = Vector2.Zero;

    public override void _Process(double delta)
    {
        if (Visible) {
            if (snap)
            {
                GlobalPosition = SnapPosition;
            }
            else
            {
                GlobalPosition = GetGlobalMousePosition();

            }
        }
        snap = false;
                DebugDraw2D.SetText("SnapPos", Position.ToString());
        DebugDraw2D.SetText("Visible", Visible.ToString());
    }

    public override void _Notification(int what)
    {
        if (what != NotificationDragEnd)
        {
            return;
        }

        if (Visible)
        {
            Visible = false;
        }
    }

    internal async void Snap(Vector2 pos)
    {
        await GDTask.WaitForEndOfFrame();
        snap = true;
        SnapPosition = pos;
    }
}