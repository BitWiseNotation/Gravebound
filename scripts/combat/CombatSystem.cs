using Godot;
using System;
using System.Collections.Generic;
using System.Linq;

public enum TurnPhase
{
	PlayerChoice,
	PlayerDefends,
	PlayerAttacks,
	Finished
}

public enum PlayerAction
{
	None,
	Skills,
	Brace
}

public class CombatSystem {
	public static CombatSystem Instance { get; private set; }
	public Action OnStartCombat { get; internal set; }

	public event Action<Character, SkillData, Character> OnSkillUsed;
	public event Action OnRoundResolved;
	public event Action OnChoiceChanged;
	public bool CombatOver { get; private set; }
	public TurnPhase Phase { get; private set; } = TurnPhase.Finished;
	public PlayerAction ChosenAction { get; private set; } = PlayerAction.None;

	public int IntentRevealRounds { get; private set; }
	public bool HasIntentPerk => Inventory.Instance.HasPerk(PerkType.IntentOnCrit);
	public bool IntentVisible => HasIntentPerk && IntentRevealRounds > 0;

	public ActionType PlayerDefenseType { get; private set; } = ActionType.Defend;
	public ZoneData PlayerDefenseZone { get; private set; }

	public string PhaseText
	{
		get
		{
			switch (Phase)
			{
				case TurnPhase.PlayerChoice:
					if (ChosenAction == PlayerAction.Skills)
						return "YOUR TURN: drag skills onto the enemy, then Confirm.";
					if (ChosenAction == PlayerAction.Brace)
						return "YOUR TURN: pick a defense and a zone, then Confirm.";
					return "YOUR TURN: choose an action.";
				case TurnPhase.PlayerDefends:
					return "ENEMY TURN: it attacks! Pick a defense and a zone, then Confirm.";
				case TurnPhase.PlayerAttacks:
					return "ENEMY TURN: it is defending. Drag skills onto it, then Confirm.";
				default:
					return "Combat over.";
			}
		}
	}

	public void ChoosePlayerAction(PlayerAction action)
	{
		if (Phase != TurnPhase.PlayerChoice) return;
		ChosenAction = action;
		if (action != PlayerAction.Brace) PlayerDefenseZone = null;
		OnChoiceChanged?.Invoke();
	}

	public void SetPlayerDefense(ActionType type, ZoneData zone)
	{
		PlayerDefenseType = type;
		PlayerDefenseZone = zone;
	}

	public void GrantIntentReveal(int rounds)
	{
		IntentRevealRounds = Math.Max(IntentRevealRounds, rounds);
	}

	Character player;
	List<Character> enemies = new List<Character>();
	TurnManager turns = new TurnManager();
	Dictionary<Character, PendingAction> intents = new Dictionary<Character, PendingAction>();

	public TurnManager Turns { get => turns; }
	public Character Player { get => player; }
	public IReadOnlyList<Character> Enemies { get => enemies; }
	public IReadOnlyList<Character> Characters {
		get {
			var list = enemies.ToList();
			list.Add(player);
			return list;
		}
	}

	public static void Load()
	{
		Instance = new CombatSystem();
	}

	public PendingAction GetIntent(Character enemy)
	{
		intents.TryGetValue(enemy, out PendingAction intent);
		return intent;
	}

	PendingAction RandomAttack(Character enemy)
	{
		PendingAction attack = new PendingAction();
		attack.Actor = enemy;
		attack.Type = ActionType.Attack;
		attack.UsedSkill = enemy.AvailableSkills[GD.RandRange(0, enemy.AvailableSkills.Length - 1)];
		attack.TargetZone = player.AvailableZones[GD.RandRange(0, player.AvailableZones.Count - 1)];
		return attack;
	}

	void PlanIntent(Character enemy)
	{
		intents.Remove(enemy);
		if (player == null || enemy.IsDead) return;

		bool canAttack = enemy.AvailableSkills.Length > 0 && player.AvailableZones.Count > 0;
		bool canDefend = enemy.AvailableZones.Count > 0;
		if (!canAttack && !canDefend) return;

		bool attack = canAttack && (!canDefend || GD.Randf() < 0.65f);
		intents[enemy] = attack ? RandomAttack(enemy) : PickEnemyDefense(enemy);
	}

	void PlanAllIntents()
	{
		intents.Clear();
		foreach (var enemy in enemies) PlanIntent(enemy);
	}

	public void UseSkill(Character attacker, SkillData skill, Character target)
	{
		OnSkillUsed?.Invoke(attacker, skill, target);

		target.TakeDamage(skill.Damage);
		if (skill.AppliedEffect != null)
		{
			target.ApplyStatus(skill.AppliedEffect);
		}
	}

	public float GetDodgeChance(bool zoneMatched, Character defender, Character attacker)
	{
		bool evasionWins = defender.Evasion > attacker.Accuracy;

		if (zoneMatched && evasionWins)
		{
			return 1.0f;    // 100% chacnes to dodge
		}
		else if (zoneMatched && !evasionWins)
		{
			return 0.20f;       //20% chances to dodge
		}
		else if (!zoneMatched && evasionWins)
		{
			return 0.30f;     // 30% chacne to dodge
		}
		else
		{
			return 0.08f;
		}
	}

	//basic odds roll method against the dodgechances to link all parts together 
	// like matchZone, ClashPower, fallback(just a normal hit)

	public string ResolveExchange(PendingAction attackerAction, PendingAction defenderAction)
	{
		Character attacker = attackerAction.Actor;
		Character defender = defenderAction.Actor;
		SkillData skill = attackerAction.UsedSkill;

		bool zoneMatched = attackerAction.TargetZone.Position == defenderAction.TargetZone.Position;

		//First, fire the "skill used" event, same as exiting useskill does
		OnSkillUsed?.Invoke(attacker, skill, defender);

		if (defenderAction.Type == ActionType.Dodge)
		{
			float dodgeChance = GetDodgeChance(zoneMatched, defender, attacker);
			float roll = (float)GD.RandRange(0.0, 1.0);

			if (roll < dodgeChance)
			{
				// Dodge succeede , no damage
				return "Dodged";
			}
			else
			{
				//dodge fails take the hit normally
				defender.TakeDamage(skill.Damage);
				if (skill.AppliedEffect != null)
				{
					defender.ApplyStatus(skill.AppliedEffect);
				}
				return "Dodge failed - hit for " + skill.Damage + " damage!";
			}
		}
		else if (defenderAction.Type == ActionType.Parry && zoneMatched)
		{
			// A clash - comapre raw power
			if (skill.ClashPower > defenderAction.UsedSkill.ClashPower)
			{
				//defender loses the clash
				defender.ConsecutiveClashLosses++;
				if (defender.ConsecutiveClashLosses >= 3)
				{
					//defender.EquippedWeapon = null; // weapon shatters
					defender.ConsecutiveClashLosses = 0;
					return "Clash lost — weapon SHATTERED! Took " + skill.Damage + " damage!";
				}
				defender.TakeDamage(skill.Damage);
				return "Clash lost — took " + skill.Damage + " damage! (" + defender.ConsecutiveClashLosses + "/3 losses)";
			}
			else
			{
				//Defender wins the clash - no damage, reset their loss streak
				defender.ConsecutiveClashLosses = 0;
				//attacker.StunnedTurns = 1;
				return "Parried ! No damage taken.";
			}
		}
		else if (defenderAction.Type == ActionType.Defend && zoneMatched)
		{
			//clean block - no damage for now
			return "Blocked! No Damage taken";
		}
		else
		{
			// no defense matched -normal hit
			defender.TakeDamage(skill.Damage);
			if (skill.AppliedEffect != null)
			{
				defender.ApplyStatus(skill.AppliedEffect);
			}
			return "Hit for " + skill.Damage + " damage!";
		}
	}

	internal void StartCombat(EnemyData[] enemyData)
	{
		enemies.Clear();
		turns.Clear();
		CombatOver = false;
		PlayerDefenseZone = null;
		ChosenAction = PlayerAction.None;
		IntentRevealRounds = 0;

		player = new Character();
		player.SetPlayer();
		ZoneData[] playerZones = new ZoneData[] {
			GD.Load<ZoneData>("res://resources/zones/humanoid_common/legs.tres"),
			GD.Load<ZoneData>("res://resources/zones/humanoid_common/torso.tres"),
			GD.Load<ZoneData>("res://resources/zones/humanoid_common/arms.tres"),
			GD.Load<ZoneData>("res://resources/zones/humanoid_common/head.tres"),
		};
		player.Init(playerZones, 100, 12);

		for (int i = 0; i < enemyData.Length; i++)
		{
			enemies.Add(enemyData[i].CreateCharacter());
		}

		turns.AddCharacter(player);
		foreach (var enemy in enemies)
		{
			turns.AddCharacter(enemy);
		}
		turns.SortBySpeed();

		PlanAllIntents();
		BeginTurn();
		OnStartCombat?.Invoke();
	}

	void BeginTurn()
	{
		if (CombatOver)
		{
			Phase = TurnPhase.Finished;
			return;
		}

		Character actor = turns.GetCurrentCharacter();
		if (actor.IsPlayer)
		{
			Phase = TurnPhase.PlayerChoice;
			return;
		}

		PendingAction intent = GetIntent(actor);
		if (intent == null)
		{
			turns.AdvanceTurn();
			BeginTurn();
			return;
		}

		Phase = intent.Type == ActionType.Attack ? TurnPhase.PlayerDefends : TurnPhase.PlayerAttacks;
	}

	public void ConfirmTurn()
	{
		if (CombatOver || player == null) return;

		Character actor = turns.GetCurrentCharacter();
		bool enemyTurn = !actor.IsPlayer;
		PendingAction intent = enemyTurn ? GetIntent(actor) : null;

		if (Phase == TurnPhase.PlayerChoice)
		{
			if (ChosenAction == PlayerAction.Skills)
			{
				if (!HasPlacedSkills())
				{
					GD.Print("Drag at least one skill onto the enemy first.");
					return;
				}
				ResolvePlayerAttacks(enemy => PickEnemyDefense(enemy));
			}
			else if (ChosenAction == PlayerAction.Brace)
			{
				if (PlayerDefenseZone == null)
				{
					GD.Print("Pick a defense and a zone first.");
					return;
				}
				ResolveEnemyCounterAttack();
			}
			else
			{
				GD.Print("Choose an action first.");
				return;
			}
		}
		else if (Phase == TurnPhase.PlayerDefends)
		{
			SpendReveal();
			string result = ResolveExchange(intent, BuildPlayerDefense());
			GD.Print("Enemy uses " + intent.UsedSkill.SkillName + " on your " + intent.TargetZone.ZoneName + ": " + result);
		}
		else if (Phase == TurnPhase.PlayerAttacks)
		{
			if (!HasPlacedSkills())
			{
				GD.Print("The enemy is defending. Drag a skill onto it first.");
				return;
			}
			SpendReveal();
			ResolvePlayerAttacks(enemy => enemy == actor ? intent : PickEnemyDefense(enemy));
		}
		else
		{
			return;
		}

		if (enemyTurn) PlanIntent(actor);
		EndTurn();
	}

	void EndTurn()
	{
		foreach (var c in Characters) c.ClearSkills();
		PlayerDefenseZone = null;
		ChosenAction = PlayerAction.None;
		CheckCombatOver();
		if (!CombatOver) turns.AdvanceTurn();
		BeginTurn();
		OnRoundResolved?.Invoke();
	}

	void SpendReveal()
	{
		if (IntentRevealRounds > 0) IntentRevealRounds--;
	}

	bool HasPlacedSkills()
	{
		return enemies.Any(e => !e.IsDead && e.ActiveSkills.Count > 0);
	}

	void ResolvePlayerAttacks(Func<Character, PendingAction> defenseFor)
	{
		foreach (var enemy in enemies)
		{
			if (enemy.IsDead) continue;

			foreach (var placed in enemy.ActiveSkills.ToList())
			{
				if (enemy.IsDead) break;

				ZoneData zone = enemy.AvailableZones.FirstOrDefault(z => z.Position == placed.slot);
				if (zone == null)
				{
					GD.Print(placed.data.SkillName + " was placed on slot " + placed.slot + " but the enemy has no zone there.");
					continue;
				}

				PendingAction attack = new PendingAction();
				attack.Actor = player;
				attack.TargetZone = zone;
				attack.Type = ActionType.Attack;
				attack.UsedSkill = placed.data;

				int healthBefore = enemy.Health;
				string result = ResolveExchange(attack, defenseFor(enemy));
				GD.Print("Player uses " + placed.data.SkillName + " on enemy " + zone.ZoneName + ": " + result);

				if (enemy.Health < healthBefore && GD.Randf() < placed.data.CritChance)
				{
					GD.Print("Critical hit!");
					if (Inventory.Instance.TryGetPerk(PerkType.IntentOnCrit, out Perk perk))
					{
						GrantIntentReveal(perk.data.RevealRounds);
						GD.Print("Enemy intent revealed for " + perk.data.RevealRounds + " enemy turns.");
					}
				}
			}
		}
	}

	void ResolveEnemyCounterAttack()
	{
		Character enemy = enemies.FirstOrDefault(e => !e.IsDead && e.AvailableSkills.Length > 0);
		if (enemy == null || player.AvailableZones.Count == 0)
		{
			GD.Print("Nothing attacked while you braced.");
			return;
		}

		PendingAction attack = RandomAttack(enemy);
		string result = ResolveExchange(attack, BuildPlayerDefense());
		GD.Print("You brace. Enemy uses " + attack.UsedSkill.SkillName + " on your " + attack.TargetZone.ZoneName + ": " + result);
	}

	PendingAction PickEnemyDefense(Character enemy)
	{
		PendingAction defense = new PendingAction();
		defense.Actor = enemy;

		if (enemy.AvailableZones.Count == 0)
		{
			defense.TargetZone = new ZoneData { Position = -1 };
			defense.Type = ActionType.Defend;
			return defense;
		}

		ActionType[] options = { ActionType.Dodge, ActionType.Parry, ActionType.Defend };
		ActionType choice = options[GD.RandRange(0, options.Length - 1)];
		SkillData clashSkill = enemy.AvailableSkills.Length > 0 ? enemy.AvailableSkills[0] : null;

		if (choice == ActionType.Parry && clashSkill == null) choice = ActionType.Defend;

		defense.TargetZone = enemy.AvailableZones[GD.RandRange(0, enemy.AvailableZones.Count - 1)];
		defense.Type = choice;
		defense.UsedSkill = clashSkill;
		return defense;
	}

	PendingAction BuildPlayerDefense()
	{
		PendingAction defense = new PendingAction();
		defense.Actor = player;

		if (PlayerDefenseZone == null)
		{
			defense.TargetZone = new ZoneData { Position = -1 };
			defense.Type = ActionType.Defend;
			return defense;
		}

		defense.TargetZone = PlayerDefenseZone;
		defense.Type = PlayerDefenseType;

		if (PlayerDefenseType == ActionType.Parry)
		{
			SkillData clash = Inventory.Instance.EquippedSkills
				.Select(s => s.data)
				.OrderByDescending(d => d.ClashPower)
				.FirstOrDefault();

			if (clash == null) defense.Type = ActionType.Defend;
			else defense.UsedSkill = clash;
		}
		return defense;
	}

	void CheckCombatOver()
	{
		if (player.IsDead)
		{
			CombatOver = true;
			GD.Print("You were defeated...");
		}
		else if (enemies.All(e => e.IsDead))
		{
			CombatOver = true;
			GD.Print("Victory!");
		}
	}

	internal bool IsSkillUsed(Skill skill) {
		foreach (var character in Characters) {
			if (character.UsesSkill(skill))
			{
				return true;
			}
		}
		return false;
	}

	internal void RemoveSkill(Skill skill)
	{
		foreach (var character in Characters)
		{
			character.RemoveSkill(skill);
		}
	}
}
