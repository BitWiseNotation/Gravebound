using Godot;
using System;
using Godot.Collections;

public partial class Zone : Resource
{
	[Export]
	public string ZoneName = "";
	
	[Export]
	public int Position;
	
	[Export]
	public Array<string> Tags = new Array<string>();
	
}
