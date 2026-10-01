using Godot;
using System;

[GlobalClass]
public abstract partial class ItemData : Resource {

    [Export]
    public string Name { get; private set; }
    [Export]
    public string Description = "";
    [Export]
    public Texture2D icon;
    public abstract Item CreateItem();
}
