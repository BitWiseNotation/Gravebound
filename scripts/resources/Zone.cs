using Godot;
using System;
using Godot.Collections;

[GlobalClass]
public partial class Zone : Resource
{
	[Export]
	public string ZoneName = "";
	
	[Export]
	public int Position;
	
	[Export]
	public Array<string> Tags = new Array<string>();
	
}
