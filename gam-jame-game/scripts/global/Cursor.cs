using Godot;
using System;

public partial class Cursor : Node
{
	public override void _Ready()
	{
		Input.SetCustomMouseCursor(GD.Load("res://assets/cursors/arrow.png"), Input.CursorShape.Arrow);
		Input.SetCustomMouseCursor(GD.Load("res://assets/cursors/drag.png"), Input.CursorShape.Drag);
		Input.SetCustomMouseCursor(GD.Load("res://assets/cursors/pointer.png"), Input.CursorShape.PointingHand);
	}
}
