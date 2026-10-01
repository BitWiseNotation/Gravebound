using Godot;
using System;

public interface IEquippable {
    public void OnEquip(Inventory inventory);
    public void OnUnequip(Inventory inventory);

}
