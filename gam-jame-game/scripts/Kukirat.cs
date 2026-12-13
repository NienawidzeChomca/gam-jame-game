using Godot;
using System;
using System.ComponentModel.DataAnnotations;

public partial class Kukirat : CharacterBody2D
{
	[Export] private Crank _crank;
	[Export] private float _verticalSpeed = 300.0f;
	[Export] private float _horizontalMultiplier = 0.5f;
	[Export] private float _slowingSpeed = 60f;
	[Export] private float _resistance = 0.002f;
	[Export] private float _brakingMultiplier = 0.5f;
	[Export] private HBoxContainer _heartsContainer;
	[Export] private AnimatedSprite2D sprite { get; set; }
	[Export] private CpuParticles2D particles { get; set; }

	[Export] private GameOverScreen _gameOverScreen;

	[Export] private AudioStreamPlayer _hitSound;

	[Export] private AudioStreamPlayer _windSound;
	[Export] private float _maxWindSpeed = 1500f;
	
	public float BackgroundSpeed = 0f;
	public float DistanceTravelled = 0f; // WAŻNE : OVERFLOW PRZY DLUZSZYCH GRACH !!!!!!!! - DK

	public float SpeedKmh => Math.Abs(BackgroundSpeed * 0.1f);
	private int _hp = 3;
	
	
	

	public override void _Ready()
	{
		if(_crank != null)
			_crank.Cranked += OnCrankCranked;
		else
			GD.PushWarning("No crank assigned to Kukirat :(");

		_hp = 3;
		foreach (var buff in BuffCards.Instance.ActiveBuffs)
		{
			switch (buff.BuffName)
			{
				// 	DialogueText = "+ One Bonus Life\n- Increased Blender's Speed",
				case "Heartly Donut":
					_hp += 1;
					break;
				//  "+ Increased Kukirin's Speed by 25%\n- Increased Kukirin's Slowdown Rate by 50%",
				case "Devil's Engine":
					_horizontalMultiplier *= 1.25f;
					_brakingMultiplier *= 1.5f;
					break;
				case "Happy Carrot":
					_hp += 1;
					_hp -= 1;
					break;

				case "Blended Revenge":
					DistanceTravelled = 15000f;
					_hp -= 1;
					break;
			}
		}
		UpdateHearts();
		particles.Emitting = false;


		_windSound.VolumeDb = -80f;
		_windSound.Play();
	}


	public override void _PhysicsProcess(double delta)
	{
		float deltaTime = (float)delta;

		// natural slowdown
		BackgroundSpeed *= Mathf.Pow(0.9f, deltaTime);
		
		// prevents backwards movement
		BackgroundSpeed = Mathf.Max(0f, BackgroundSpeed);
		
		// avoid tiny leftover speeds
		if (BackgroundSpeed < 0.1f) BackgroundSpeed = 0f;
		
		DistanceTravelled += BackgroundSpeed * deltaTime;
		
		GD.Print("PLAYER POSITION: " + DistanceTravelled);
		
		// vertical movement
		Vector2 velocity = Velocity;
		velocity.Y = Input.GetAxis("up", "down") * _verticalSpeed;

		Velocity = velocity;
		GD.Print(BackgroundSpeed);
		if (BackgroundSpeed <= 0.1)
		{
			if (sprite.Animation != "idle")
			{
				sprite.Play("idle");
			}
			particles.Emitting = false;
		} 
		else if (BackgroundSpeed > 0.1)
		{
			if (sprite.Animation != "ride")
			{
				sprite.Play("ride");
			}
			particles.Emitting = true;
		}
		MoveAndSlide();

		float speedRatio = Mathf.Clamp(BackgroundSpeed / _maxWindSpeed, 0f, 1f);

		if (speedRatio <= 0.01f) _windSound.VolumeDb = -80f;
		else
		{
			_windSound.VolumeDb = Mathf.LinearToDb(speedRatio);
			_windSound.PitchScale = Mathf.Lerp(0.8f, 1.3f, speedRatio);
		}
	}

	public void OnCrankCranked(float angularVelocity)
	{
		if (angularVelocity > 0f)
		{
			// increase resistance with speed
			float efficiency = 1.0f / (1.0f + BackgroundSpeed * _resistance);

			BackgroundSpeed += angularVelocity * _horizontalMultiplier * efficiency;
		} 
		else if(angularVelocity < 0f)
		{
			// braking
			BackgroundSpeed += angularVelocity * _horizontalMultiplier * _brakingMultiplier;
		}
	}

	public void OnObstaclesBodyEntered(Node2D body)
	{
		_hitSound.Play();
		_hp = Mathf.Max(0, _hp - 1);
		UpdateHearts();
		

		float newSpeed = BackgroundSpeed * 0.7f;
		Tween tween = CreateTween();
		tween.SetEase(Tween.EaseType.Out);
		tween.TweenProperty(this, nameof(BackgroundSpeed), newSpeed, 0.5f);

		if (_hp <= 0)
		{
			Restart();
		}
	}

	private void UpdateHearts()
	{
		if (_heartsContainer == null)
		{
			GD.PushError("BLAD");
			return;
		}

		for (int i = 0; i < _heartsContainer.GetChildCount(); i++)
		{
			if (_heartsContainer.GetChild(i) is CanvasItem heart)
			{
				heart.Visible = i < _hp;
			}
		}
	}

	private void Restart()
	{
		_gameOverScreen.ShowGameOver();
	}
}
