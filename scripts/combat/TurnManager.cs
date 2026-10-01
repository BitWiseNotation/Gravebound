using Godot;
using System;
using System.Collections.Generic;


public partial class TurnManager : Node
{
	List<Character> TurnOrder = new List<Character>();
	int CurrentTurnIndex = 0;

	public void AddCharacter(Character character)
	{
		TurnOrder.Add(character);
	}
	
	public void SortBySpeed()
	{
		TurnOrder.Sort((a,b)=> b.Speed.CompareTo(a.Speed));
	}

	public void AdvanceTurn()
	{
		if (CurrentTurnIndex < TurnOrder.Count - 1)
		{
			CurrentTurnIndex++;
		}
		else
		{
			CurrentTurnIndex = 0;
		}
	}

	public Character GetCurrentCharacter()
	{
		return TurnOrder[CurrentTurnIndex];
	}

	public override void _Ready()
	{
	}

	public override void _Process(double delta)
	{
	}
}
