using Godot;
using System;

public partial class Crank : Node2D
{
	private void OnGrabAreaInput(Node viewport, InputEvent @event, int shapeIdx)
	{
		if (@event is InputEventMouseButton mouseEvent && mouseEvent.Pressed && mouseEvent.ButtonIndex == MouseButton.Left)
		{
			GD.Print("Hello world!");
		}
	}
}
