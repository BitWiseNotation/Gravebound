using Godot;
using System;
using Godot.Collections;

[GlobalClass]
public partial class ZoneData : Resource
{
	[Export]
	public string ZoneName = "";
	
	[Export]
	public int Position;
	
	[Export]
	public string[] Tags = [];
	
}

public class ZoneInstance {

}
