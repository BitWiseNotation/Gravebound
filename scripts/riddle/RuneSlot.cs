using Godot;
using System;

public partial class RuneSlot : PanelContainer
{
    public string Rune { get; private set; } = "";
    public event Action Changed;

    Label label;

    public RuneSlot()
    {
        CustomMinimumSize = new Vector2(72f, 80f);
        MouseFilter = MouseFilterEnum.Stop;

        label = new Label();
        label.HorizontalAlignment = HorizontalAlignment.Center;
        label.VerticalAlignment = VerticalAlignment.Center;
        label.MouseFilter = MouseFilterEnum.Ignore;
        AddChild(label);
    }

    public void SetFont(Font font, int size)
    {
        if (font != null) label.AddThemeFontOverride("font", font);
        label.AddThemeFontSizeOverride("font_size", size);
    }

    public void Clear()
    {
        Rune = "";
        label.Text = "";
        Changed?.Invoke();
    }

    public override bool _CanDropData(Vector2 atPosition, Variant data)
    {
        return data.VariantType == Variant.Type.String;
    }

    public override void _DropData(Vector2 atPosition, Variant data)
    {
        Rune = data.AsString();
        label.Text = Rune;
        Changed?.Invoke();
    }

    public override void _GuiInput(InputEvent @event)
    {
        if (@event is InputEventMouseButton mouse && mouse.Pressed && mouse.ButtonIndex == MouseButton.Left)
        {
            if (Rune != "") Clear();
        }
    }
}