using Godot;
using System;
using System.Collections.Generic;

public partial class TurnManager : Node
{
	List<Character> TurnOrder;
	int CurrentTurnIndex = 0;
	
	public void AdvanceTurn()
	{
		if(CurrentTurnIndex < TurnOrder.Count - 1)
		{
			CurrentTurnIndex++;
		}
		else
		{
			CurrentTurnIndex =0;
		}
	}
	
	public Character GetCurrentCharacter()
	{
		return TurnOrder[CurrentTurnIndex];
	}
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
}
