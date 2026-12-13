using Godot;
using System;

public partial class Fullscreen : CheckBox
{
	public override void _Ready()
	{
		DisplayServer.WindowMode current = DisplayServer.WindowGetMode();
		ButtonPressed = (current == DisplayServer.WindowMode.Fullscreen ||
		                 current == DisplayServer.WindowMode.ExclusiveFullscreen);
		
		Toggled += OnToggle;
	}

	private void OnToggle(bool toggledOn)
	{
		if(toggledOn) DisplayServer.WindowSetMode(DisplayServer.WindowMode.Fullscreen);
		if(!toggledOn) DisplayServer.WindowSetMode(DisplayServer.WindowMode.Windowed);
	}
}
