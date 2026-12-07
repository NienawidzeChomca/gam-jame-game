using Godot;
using System;
using System.Reflection;

public partial class Crank : Node2D
{
	private bool _isGrabbing;
	private double _velocity;
	private double _previousRotation;

	public override void _PhysicsProcess(double delta)
	{
		if (Input.IsMouseButtonPressed(MouseButton.Left))
		{
			if (_isGrabbing)
			{
				LookAt(GetGlobalMousePosition());
			}
		}
		else
		{
			_isGrabbing = false;
		}

		double angleDif = Mathf.AngleDifference(_previousRotation, Rotation);

		_velocity = angleDif/delta;

		_previousRotation = Rotation;

		GD.Print($"Velocity: {_velocity}");
	}

	private void MouseAreaEntered()
	{
		Input.SetDefaultCursorShape(Input.CursorShape.PointingHand);
	}

	private void MouseAreaExited()
	{
		Input.SetDefaultCursorShape(Input.CursorShape.Arrow);
	}

	private void OnGrabAreaInput(Node viewport, InputEvent @event, long shapeIdx)
	{
		if (@event is InputEventMouseButton mouseEvent && mouseEvent.Pressed && mouseEvent.ButtonIndex == MouseButton.Left)
		{
			_isGrabbing = true;
		}
	}
}