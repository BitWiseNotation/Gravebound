using Godot;
using System;
using System.Collections.Generic;
using System.Linq;

public class CombatContext {
    Character player;
    List<Character> enemies;

    public IReadOnlyList<Character> characters { 
        get {
            var list = enemies?.ToList();
            list.Add(player);
            return list;
        }
    }


}
