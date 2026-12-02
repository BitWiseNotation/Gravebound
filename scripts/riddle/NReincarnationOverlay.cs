using Godot;
using System;

public partial class NReincarnationOverlay : CanvasLayer
{
    ColorRect dim;
    Label label;
    Action done;
    Tween tween;
    bool playing;

    public override void _Ready()
    {
        Layer = 30;

        dim = new ColorRect();
        dim.Color = new Color(0f, 0f, 0f, 1f);
        dim.MouseFilter = Control.MouseFilterEnum.Stop;
        dim.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
        dim.Visible = false;
        dim.GuiInput += OnDimInput;
        AddChild(dim);

        label = new Label();
        label.AutowrapMode = TextServer.AutowrapMode.WordSmart;
        label.HorizontalAlignment = HorizontalAlignment.Center;
        label.VerticalAlignment = VerticalAlignment.Center;
        label.MouseFilter = Control.MouseFilterEnum.Ignore;
        label.AddThemeFontSizeOverride("font_size", 28);
        label.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect, Control.LayoutPresetMode.Minsize, 160);
        dim.AddChild(label);
    }

    public void Play(string text, Action onDone)
    {
        done = onDone;
        playing = true;

        label.Text = text;
        label.VisibleRatio = 0f;
        dim.Modulate = new Color(1f, 1f, 1f, 0f);
        dim.Visible = true;

        float typeTime = Mathf.Clamp(text.Length * 0.03f, 2f, 7f);

        tween = CreateTween();
        tween.TweenProperty(dim, "modulate:a", 1f, 0.8f);
        tween.TweenProperty(label, "visible_ratio", 1f, typeTime);
        tween.TweenInterval(1.5f);
        tween.TweenProperty(dim, "modulate:a", 0f, 0.8f);
        tween.TweenCallback(Callable.From(Finish));
    }

    void OnDimInput(InputEvent @event)
    {
        if (!playing) return;

        if (@event is InputEventMouseButton mouse && mouse.Pressed && mouse.ButtonIndex == MouseButton.Left)
        {
            if (tween != null) tween.Kill();
            Finish();
        }
    }

    void Finish()
    {
        if (!playing) return;

        playing = false;
        dim.Visible = false;

        Action callback = done;
        done = null;
        callback?.Invoke();
    }
}