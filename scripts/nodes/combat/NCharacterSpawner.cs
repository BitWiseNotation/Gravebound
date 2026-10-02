using Godot;
using System;

namespace Putrescence.Core.Nodes.Combat;
public partial class NCharacterSpawner : Control {
    [Export]
    Control PlayerSpawn;
    [Export]
    Control EnemySpawn;

    [Export]
    NSkillDragPreview dragPreview;

    [Export]
    PackedScene CharacterScene;

    [Export]
    PackedScene PlayerVisuals;
    [Export]
    PackedScene EnemyVisuals;


    public override void _EnterTree() {
        CombatSystem.Instance.OnStartCombat += SpawnCharacters;
    }

    private void SpawnCharacters() {
        var combat = CombatSystem.Instance;
        var player = SpawnCharacterNode(combat.Player, PlayerSpawn.Position, PlayerVisuals.Instantiate<NCharacterVisuals>());

        var enemies = combat.Enemies;

        for (int i = 0; i < enemies.Count; i++) {
            var enemy = SpawnCharacterNode(enemies[i], EnemySpawn.Position, EnemyVisuals.Instantiate<NCharacterVisuals>());
        }
    }


    private NCharacter SpawnCharacterNode(Character character, Vector2 position, NCharacterVisuals visuals)
    {
        var characterNode = CharacterScene.Instantiate<NCharacter>();
        characterNode.Init(character, dragPreview);
        characterNode.Position = position;
        AddChild(characterNode);

        characterNode.AddChild(visuals);
        visuals.Position = Vector2.Zero;
        return characterNode;
    }
}
