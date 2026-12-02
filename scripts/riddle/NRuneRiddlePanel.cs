using Godot;
using System;
using System.Collections.Generic;

public partial class NRuneRiddlePanel : CanvasLayer
{
    public event Action<bool> Finished;

    const string FontPath = "res://assets/fonts/NotoSansRunic-Regular.ttf";

    Control root;
    Label titleLabel;
    VBoxContainer poemBox;
    HBoxContainer slotsRow;
    Label statusLabel;
    PanelContainer keyPanel;
    Font runeFont;

    List<RuneSlot> slots = new List<RuneSlot>();
    List<string> expected = new List<string>();
    bool open;

    public override void _Ready()
    {
        Layer = 20;
        if (ResourceLoader.Exists(FontPath)) runeFont = GD.Load<Font>(FontPath);
        Build();
        root.Visible = false;
    }

    void Build()
    {
        root = new Control();
        root.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
        root.MouseFilter = Control.MouseFilterEnum.Stop;
        AddChild(root);

        ColorRect dim = new ColorRect();
        dim.Color = new Color(0f, 0f, 0f, 0.82f);
        dim.MouseFilter = Control.MouseFilterEnum.Stop;
        dim.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
        root.AddChild(dim);

        CenterContainer center = new CenterContainer();
        center.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
        root.AddChild(center);

        PanelContainer panel = new PanelContainer();
        panel.CustomMinimumSize = new Vector2(860f, 0f);
        center.AddChild(panel);

        MarginContainer margin = new MarginContainer();
        margin.AddThemeConstantOverride("margin_left", 28);
        margin.AddThemeConstantOverride("margin_right", 28);
        margin.AddThemeConstantOverride("margin_top", 24);
        margin.AddThemeConstantOverride("margin_bottom", 24);
        panel.AddChild(margin);

        VBoxContainer box = new VBoxContainer();
        box.AddThemeConstantOverride("separation", 14);
        margin.AddChild(box);

        titleLabel = new Label();
        titleLabel.HorizontalAlignment = HorizontalAlignment.Center;
        box.AddChild(titleLabel);

        Label hint = new Label();
        hint.Text = "Drag runes from the text into the slots. Click a filled slot to clear it.";
        hint.HorizontalAlignment = HorizontalAlignment.Center;
        box.AddChild(hint);

        poemBox = new VBoxContainer();
        poemBox.AddThemeConstantOverride("separation", 6);
        box.AddChild(poemBox);

        slotsRow = new HBoxContainer();
        slotsRow.Alignment = BoxContainer.AlignmentMode.Center;
        slotsRow.AddThemeConstantOverride("separation", 10);
        box.AddChild(slotsRow);

        statusLabel = new Label();
        statusLabel.HorizontalAlignment = HorizontalAlignment.Center;
        box.AddChild(statusLabel);

        HBoxContainer buttons = new HBoxContainer();
        buttons.Alignment = BoxContainer.AlignmentMode.Center;
        buttons.AddThemeConstantOverride("separation", 16);
        box.AddChild(buttons);

        Button keyButton = new Button();
        keyButton.Text = "Rune Key";
        keyButton.Pressed += ToggleKey;
        buttons.AddChild(keyButton);

        Button clearButton = new Button();
        clearButton.Text = "Clear";
        clearButton.Pressed += ClearAll;
        buttons.AddChild(clearButton);

        Button submitButton = new Button();
        submitButton.Text = "Speak the word";
        submitButton.Pressed += Submit;
        buttons.AddChild(submitButton);

        keyPanel = new PanelContainer();
        keyPanel.Visible = false;
        box.AddChild(keyPanel);

        MarginContainer keyMargin = new MarginContainer();
        keyMargin.AddThemeConstantOverride("margin_left", 10);
        keyMargin.AddThemeConstantOverride("margin_right", 10);
        keyMargin.AddThemeConstantOverride("margin_top", 10);
        keyMargin.AddThemeConstantOverride("margin_bottom", 10);
        keyPanel.AddChild(keyMargin);

        GridContainer grid = new GridContainer();
        grid.Columns = 13;
        grid.AddThemeConstantOverride("h_separation", 14);
        grid.AddThemeConstantOverride("v_separation", 6);
        keyMargin.AddChild(grid);

        for (int i = 0; i < RuneAlphabet.Count; i++)
        {
            VBoxContainer cell = new VBoxContainer();

            Label letter = new Label();
            letter.Text = ((char)('A' + i)).ToString();
            letter.HorizontalAlignment = HorizontalAlignment.Center;
            cell.AddChild(letter);

            Label rune = new Label();
            rune.Text = RuneAlphabet.RuneAt(i);
            rune.HorizontalAlignment = HorizontalAlignment.Center;
            if (runeFont != null) rune.AddThemeFontOverride("font", runeFont);
            rune.AddThemeFontSizeOverride("font_size", 26);
            cell.AddChild(rune);

            grid.AddChild(cell);
        }
    }

    void ToggleKey()
    {
        keyPanel.Visible = !keyPanel.Visible;
    }

    void ClearAll()
    {
        foreach (RuneSlot slot in slots) slot.Clear();
        statusLabel.Text = "";
    }

    void ClearChildren(Node parent)
    {
        foreach (Node child in parent.GetChildren())
        {
            parent.RemoveChild(child);
            child.QueueFree();
        }
    }

    public void Open(Room room)
    {
        expected = RuneAlphabet.ToRuneList(room.RiddleAnswer);

        titleLabel.Text = string.IsNullOrWhiteSpace(room.NodeName) ? "A Riddle" : room.NodeName;
        statusLabel.Text = "";
        keyPanel.Visible = false;

        BuildPoem(room.RiddleText);
        BuildSlots();

        root.Visible = true;
        open = true;
    }

    void BuildPoem(string text)
    {
        ClearChildren(poemBox);

        string[] lines = text.Replace("\\n", "/").Split(new[] { '/', '\n' }, StringSplitOptions.RemoveEmptyEntries);

        foreach (string rawLine in lines)
        {
            string line = rawLine.Trim();
            if (line == "") continue;

            HBoxContainer row = new HBoxContainer();
            row.Alignment = BoxContainer.AlignmentMode.Center;
            row.AddThemeConstantOverride("separation", 2);
            poemBox.AddChild(row);

            foreach (char c in line)
            {
                string rune = RuneAlphabet.ToRune(c);

                if (rune != null)
                {
                    RuneTile tile = new RuneTile();
                    tile.Rune = rune;
                    tile.Text = rune;
                    if (runeFont != null) tile.AddThemeFontOverride("font", runeFont);
                    tile.AddThemeFontSizeOverride("font_size", 34);
                    row.AddChild(tile);
                }
                else if (c == ' ')
                {
                    Control gap = new Control();
                    gap.CustomMinimumSize = new Vector2(18f, 0f);
                    gap.MouseFilter = Control.MouseFilterEnum.Ignore;
                    row.AddChild(gap);
                }
                else
                {
                    Label mark = new Label();
                    mark.Text = c.ToString();
                    mark.AddThemeFontSizeOverride("font_size", 34);
                    row.AddChild(mark);
                }
            }
        }
    }

    void BuildSlots()
    {
        ClearChildren(slotsRow);
        slots.Clear();

        for (int i = 0; i < expected.Count; i++)
        {
            RuneSlot slot = new RuneSlot();
            slot.SetFont(runeFont, 40);
            slotsRow.AddChild(slot);
            slots.Add(slot);
        }
    }

    void Submit()
    {
        if (!open) return;

        for (int i = 0; i < slots.Count; i++)
        {
            if (slots[i].Rune == "")
            {
                statusLabel.Text = "Fill every slot.";
                return;
            }
        }

        bool correct = true;
        for (int i = 0; i < slots.Count; i++)
        {
            if (slots[i].Rune != expected[i]) correct = false;
        }

        Close(correct);
    }

    void Close(bool solved)
    {
        open = false;
        root.Visible = false;
        keyPanel.Visible = false;
        Finished?.Invoke(solved);
    }
}