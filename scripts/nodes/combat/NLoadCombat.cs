using Godot;
using System;
using System.Collections.Generic;

public partial class NLoadCombat : Button
{
    [Export]
    EnemyData[] EnemyData { get; set; }
    public override void _Pressed()
    {
        CombatSystem.Instance.StartCombat(EnemyData);
    }
}
