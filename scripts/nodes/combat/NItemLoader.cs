using Godot;
using System;

public partial class NItemLoader : Node {
    [Export]
    ItemData[] items = [];
    public override void _EnterTree() {
        for (int i = 0; i < items.Length; i++) {
            Inventory.Instance.TryEquip(items[i].CreateItem());
        }
    }
}
