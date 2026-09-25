# Putrescent

A turn-based, roguelike dungeon crawler built in Godot 4.7 (C#/.NET). Solo player character, rotating weekly dungeons, permadeath, and a corruption-driven story about weapons forged from the flesh of an ancient world-devouring entity.

**Team:** BitWiseNotation (programming/systems) + TB_uni (art/graphics)

---

## Tech Stack

- **Engine:** Godot 4.7.2 (Mono/.NET build — C#, not GDScript)
- **Language:** C#
- **Version control:** Git + GitHub, with Git LFS for large binary assets


---

## Project Structure

```
/scripts
  /entities        → Character.cs (the base fighter class — player and enemies both become this)
  /resources        → Data-driven Resource classes (Skill, Weapon, StatusEffect, EnemyData, Zone, WeaponFragment)
    /resources_data  → Actual .tres data files (real skills, weapons, enemies, status effects)
  /combat            → CombatSystem.cs, PendingAction.cs — combat resolution logic
  /core               → TurnManager.cs, CombatLoader.cs — turn order and system bootstrapping
  TestHarness.cs       → Throwaway test scaffolding, not part of the real game
/addons
  debug_draw_3d        → Third-party Godot addon 
```

---

## Core Classes — What Each One Does

### `Character.cs` (plain C# class, not a Godot Node)
The base "fighter" — both the player and every enemy become a `Character` instance at runtime.

- `Health`, `Corruption`, `Speed`, `Accuracy`, `Evasion` — core stats
- `AvailableZones` (`List<Zone>`) — this specific character's own set of targetable body zones. Each character defines its own zones rather than sharing one fixed list, so a human, a spider, or a boss can each have a completely different zone layout.
- `DisabledZones` (`Dictionary<Zone, bool>`) — tracks which zones are currently disabled (e.g. a severed limb)
- `EquippedWeapon`, `ConsecutiveClashLosses` — support the weapon-clash mechanic, where losing repeated clashes can shatter a weapon
- `ActiveEffects` (`List<StatusEffect>`) — currently active status effects on this character
- `TakeDamage()`, `IsDead()`, `ApplyStatus()`, `IsZoneDisabled()` — core methods
- **Events:** `OnDamageTaken`, `OnDeath`, `OnStatusApplied` — hooks for art/sound to subscribe to without touching combat logic directly

`Character` is kept as a lightweight plain class (not a Node) since it doesn't need `_Ready()`/`_Process()` — it just needs to exist and hold state, whether or not it's part of the active scene tree.

### `CombatSystem.cs` (singleton, not a Node)
The combat resolver. Accessed globally via `CombatSystem.Instance`, initialized once via `CombatSystem.Load()`.

- `UseSkill(attacker, skill, target)` — applies a skill's damage and status effect to a target
- **Event:** `OnSkillUsed` — fires the moment a skill is used, before damage lands, so attack animations/sound can trigger at the right time
- `GetDodgeChance(zoneMatched, defender, attacker)` — computes dodge probability based on whether the defender guessed the attacker's target zone correctly, and whether the defender's Evasion beats the attacker's Accuracy

As a singleton rather than a Node, `CombatSystem` avoids unnecessary scene-tree overhead — there's only ever one instance for the whole game. `CombatLoader.cs` is a small `Node` whose only job is calling `CombatSystem.Load()` once at startup.

### `TurnManager.cs` (a Node)
Tracks turn order for a fight.

- `AddCharacter(character)` — adds a fighter to the turn queue
- `SortBySpeed()` — sorts the turn queue by Speed, highest first, called once after all characters are added
- `AdvanceTurn()`, `GetCurrentCharacter()` — cycle through whose turn it currently is

### `CombatLoader.cs` (a Node)
Calls `CombatSystem.Load()` in `_Ready()`. Attach this to the main scene root so `CombatSystem.Instance` exists before anything else tries to use it.

---

## Resource Classes (data templates — each becomes real `.tres` files in the editor)

All use `[GlobalClass]` so they show up in Godot's "Create New Resource" search.

### `Skill.cs`
`SkillName`, `StaminaCost`, `Damage`, `StressDamage`, `AppliedEffect` (a StatusEffect reference), `RequiresTwoHands`, `ClashPower` (used in weapon-clash resolution).

### `StatusEffect.cs`
`EffectName`, `Duration`, `DamangePerRound`, `DamangeMultiplier` (used for effects like Frost that increase incoming damage rather than dealing direct damage).

### `Weapon.cs`
`WeaponName`, `Type` (enum: Sword/Katana/Bow/Dagger), `WeaponBaseDamage`, `Damage` (DamageType enum), `AccuracyModifier`, `CritChance`, `WeaponRange`, `WeaponLevel`, `WeaponRarity` (enum: Common/Uncommon/Rare/Legendary), `WeaponSpecialEffect` (StatusEffect reference), `SpecialEffectProcChance`, `Description`.

### `EnemyData.cs`
`EnemyName`, `Health`, `BaseDamage`, `Speed`, `AvailableSkills` (Skill[]). Includes `CreateCharacter()`, a factory method that builds a real, usable `Character` instance from this data sheet.

### `Zone.cs`
Represents one targetable body zone on a character. `ZoneName` (string), `Position` (int — where this zone sits in a creature's own vertical zone layout, used for "aim highest/lowest" targeting rules), `Tags` (`Array<string>` — flexible category labels like "Hand", "Head", "Vital", so gameplay rules can check by category rather than by a specific zone name).

Each `Character` holds its own `List<Zone>` rather than sharing one global, fixed set — this lets any creature, human, multi-limbed, or otherwise, define exactly the zones that make sense for its own body.

### `WeaponFragment.cs`
`FragmentName`, `CorrespondingWeaponType` (matches `Weapon.cs`'s `WeaponType` enum), `FlavorText`, `Icon`. Represents a corrupted fragment that can be fused into a matching weapon of sufficient rarity.

### `PendingAction.cs` (in `combat/`)
Represents one side's committed choice before a combat exchange resolves: `Actor`, `TargetZone`, `Type` (enum: Attack/Parry/Defend/Dodge), `UsedSkill`. Used for combat exchanges where both sides commit an action before either is revealed.

---

## Current .tres Data Files

- **Status effects:** Poison, Fire, Bleed, Frost
- **Player skills:** Cleave, Iaido Strike, Poison Shot, Backstab, Firebrand, Second Wind
- **Enemy skills:** Bite, Poison Touch, Crushing Blow
- **Weapons:** Sword, Katana, Bow, Dagger
- **Enemies:** CryptRat, BoneCultist, GraveWretch (Dungeon 1 roster)

---

## Current State

**Working:**
- Full data-driven combat — a Skill's damage and status effect apply correctly to a target Character via `CombatSystem`
- `EnemyData → Character` conversion via `CreateCharacter()`
- `TurnManager` sorts and cycles turns correctly by Speed
- A basic `CombatUI.tscn` scene with health display and a working attack loop, alternating turns between player and enemy, with a functioning win/death state
- All combat events (`OnDamageTaken`, `OnDeath`, `OnStatusApplied`, `OnSkillUsed`) fire correctly and are ready for art/sound hooks

**Designed but not yet active in gameplay** (the data structures exist so future systems can be added without reworking existing classes):
- Zone-based attack/defend targeting
- Limb disabling / prosthetics
- Weapon clash resolution
- Dodge resolution (the probability math is complete; nothing calls it in a live combat exchange yet)
- Skill Active/Passive typing
- Corruption, weapon fragment fusion, and permadeath loss — documented separately as full-game-scope systems

---
