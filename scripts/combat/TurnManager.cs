using System;
using System.Collections.Generic;

public class TurnManager
{
	List<Character> turnOrder = new List<Character>();
	int currentTurnIndex = 0;

	public IReadOnlyList<Character> TurnOrder => turnOrder;

	public void AddCharacter(Character character)
	{
		turnOrder.Add(character);
	}

	public void Clear()
	{
		turnOrder.Clear();
		currentTurnIndex = 0;
	}

	public void SortBySpeed()
	{
		turnOrder.Sort((a, b) => b.Speed.CompareTo(a.Speed));
		currentTurnIndex = 0;
	}

	public Character GetCurrentCharacter()
	{
		if (turnOrder.Count == 0) return null;
		return turnOrder[currentTurnIndex];
	}

	public void AdvanceTurn()
	{
		if (turnOrder.Count == 0) return;

		for (int i = 0; i < turnOrder.Count; i++)
		{
			currentTurnIndex = (currentTurnIndex + 1) % turnOrder.Count;
			if (!turnOrder[currentTurnIndex].IsDead)
			{
				return;
			}
		}
	}
}
