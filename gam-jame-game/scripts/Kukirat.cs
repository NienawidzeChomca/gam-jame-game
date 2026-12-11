using Godot;
using System;
using System.ComponentModel.DataAnnotations;

public partial class Kukirat : CharacterBody2D
{
	[Export]
	private Crank _crank;
	[Export]
	private float _verticalSpeed = 300.0f;
	[Export]
	private float _horizontalMultiplier = 0.5f;
	[Export]
	private float _slowingSpeed = 600f;
	
	public float BackgroundSpeed = 0f;
	public float DistanceTravelled = 0f; // WAŻNE : OVERFLOW PRZY DLUZSZYCH GRACH !!!!!!!! - DK

	public override void _Ready()
	{
		if(_crank != null)
			_crank.Cranked += OnCrankCranked;
		else
			GD.PushWarning("No crank assigned to Kukirat :(");
	}


	public override void _PhysicsProcess(double delta)
	{
		float deltaTime = (float)delta;
		Vector2 velocity = Velocity;

		BackgroundSpeed = Math.Max(0, BackgroundSpeed - _slowingSpeed * deltaTime);
		DistanceTravelled += BackgroundSpeed * deltaTime;

		velocity.Y = Input.GetAxis("up", "down") * _verticalSpeed;

		Velocity = velocity;
		MoveAndSlide();
	}

	public void OnCrankCranked(float angularVelocity)
	{
		BackgroundSpeed += angularVelocity * _horizontalMultiplier;

		//GD.Print($"{angularVelocity}");
	}
}
