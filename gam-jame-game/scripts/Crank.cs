using Godot;
using System;

public partial class Crank : Node2D
{
	[Signal]
	public delegate void CrankedEventHandler(float angularVelocity);

	private bool _isGrabbing;
	private double _velocity;
	private double _previousRotation;
	private bool _isInArea;

	public override void _Ready()
	{
		_previousRotation = Rotation;
	}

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
			if (_isGrabbing)
			{
				_isGrabbing = false;
				if(_isInArea)
					Input.SetDefaultCursorShape(Input.CursorShape.PointingHand);
				else
					Input.SetDefaultCursorShape(Input.CursorShape.Arrow);
			}
		}

		double angleDif = Mathf.AngleDifference(_previousRotation, Rotation);

		_velocity = angleDif/delta;

		_previousRotation = Rotation;

		if (!Mathf.IsZeroApprox(_velocity))
		{
			EmitSignal(SignalName.Cranked, (float)_velocity);
		}
	}

	private void MouseAreaEntered()
	{
		_isInArea = true;
		Input.SetDefaultCursorShape(Input.CursorShape.PointingHand);
	}

	private void MouseAreaExited()
	{
		_isInArea = false;
		if (!_isGrabbing)
		{
			Input.SetDefaultCursorShape(Input.CursorShape.Arrow);
		}
	}

	private void OnGrabAreaInput(Node viewport, InputEvent @event, long shapeIdx)
	{
		if (@event is InputEventMouseButton mouseEvent && mouseEvent.Pressed && mouseEvent.ButtonIndex == MouseButton.Left)
		{
			_isGrabbing = true;
			Input.SetDefaultCursorShape(Input.CursorShape.Drag);
		}
	}
}
