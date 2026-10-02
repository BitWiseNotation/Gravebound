using Godot;
using System;
using System.Collections.Generic;
using System.Linq;

public class CombatSystem {
	public static CombatSystem Instance { get; private set; }
    public Action OnStartCombat { get; internal set; }

    public event Action<Character, SkillData, Character> OnSkillUsed;


	Character player;
	List<Character> enemies = new List<Character>();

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
		else if(zoneMatched && !evasionWins)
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
			float roll = (float)GD.RandRange(0.0,1.0);
			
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
				if (defender.ConsecutiveClashLosses >=3)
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
		else if( defenderAction.Type == ActionType.Defend && zoneMatched)
		{
			//clean block - no damage for now
			return "Blocked! No Damage taken" ;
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

    internal void StartCombat(EnemyData[] enemyData) {
		//Create Player
		player = new Character();
		player.SetPlayer();

        for (int i = 0; i < enemyData.Length; i++) {
            var enemy = enemyData[i].CreateCharacter();
            enemies.Add(enemy);
        }

		OnStartCombat?.Invoke();
    }

    internal bool IsSkillUsed(Skill skill) {
        foreach (var character in Characters) {
            if(character.UsesSkill(skill))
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
