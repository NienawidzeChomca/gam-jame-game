using Godot;
using System;
using System.ComponentModel.DataAnnotations;

public partial class Kukirat : CharacterBody2D
{
	[Export]
	private Crank _crank;
	[Export]
	private float _verticalSpeed = 300.0f;
	public float HorizontalSpeed = 0f;
	[Export]
	private float _horizontalMultiplier = 0.5f;
	[Export]
	private float _slowingSpeed = 10f;

    public override void _Ready()
    {
        if(_crank != null)
			_crank.Cranked += OnCrankCranked;
		else
			GD.PushWarning("No crank assigned to Kukirat :(");
    }


	public override void _PhysicsProcess(double delta)
	{
		Vector2 velocity = Velocity;

		HorizontalSpeed = Math.Max(0, HorizontalSpeed - _slowingSpeed);
		velocity.X = HorizontalSpeed;

		velocity.Y = Input.GetAxis("up", "down") * _verticalSpeed;

		Velocity = velocity;
		MoveAndSlide();
	}

	public void OnCrankCranked(float angularVelocity)
	{
		HorizontalSpeed += angularVelocity * _horizontalMultiplier;

		GD.Print($"{angularVelocity}");
	}
}
