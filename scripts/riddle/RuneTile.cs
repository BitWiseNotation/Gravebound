using Godot;

public partial class RuneTile : Label
{
    public string Rune { get; set; } = "";

    public RuneTile()
    {
        MouseFilter = MouseFilterEnum.Stop;
        MouseDefaultCursorShape = CursorShape.PointingHand;
        MouseEntered += OnEnter;
        MouseExited += OnExit;
    }

    void OnEnter()
    {
        Modulate = new Color(1f, 0.85f, 0.4f);
    }

    void OnExit()
    {
        Modulate = new Color(1f, 1f, 1f);
    }

    public override Variant _GetDragData(Vector2 atPosition)
    {
        Label preview = new Label();
        preview.Text = Text;
        preview.AddThemeFontOverride("font", GetThemeFont("font"));
        preview.AddThemeFontSizeOverride("font_size", 44);
        SetDragPreview(preview);
        return Rune;
    }
}