using Godot;
using System;

public partial class EndlessBackground : Parallax2D
{
	[Signal]
	public delegate void BiomeProgressUpdatedEventHandler(float progressPercent);
	
	[Export] private float _speedMultiplier = 1.0f;
	
	[Export] private Kukirat _player;
	[Export] private AnimatedSprite2D _currentSprite;
	[Export] private AnimatedSprite2D _nextSprite;

	[ExportGroup("road")] 
	[Export] private Parallax2D _roadParallax;
	[Export] private float _roadSpeedMultiplier = 1.5f;
	[Export] private AnimatedSprite2D _currentRoadSprite;
	[Export] private AnimatedSprite2D _nextRoadSprite;

	[ExportGroup("(three) biome animation names")] 
	[Export] private string _biome1Anim = "default";
	[Export] private string _biome2Anim = "default";
	[Export] private string _biome3Anim = "default";
	
	[Export] private float _distancePerBiome = 15000f;
	[Export] private float _fadeDuration = 1.5f;

	[Export] private Sprite2D _bossFightBarSprite;
	[Export] private BlenderChaser _blenderChaser;
	[Export] private BlenderBar _blenderBar;

	public float BiomeProgressPercent = 0f;

	private int _currentBiomeIndex = 1;
	private bool _transition = false;
	private float _previousThreshold = 0f;
	private float _nextThreshold = 15000f;

	public override void _Ready()
	{
		_previousThreshold = 0f;
		_nextThreshold = _distancePerBiome;
		
		_currentSprite.Play(_biome1Anim);
		_currentRoadSprite.Play(_biome1Anim);
		
	}
	
	public override void _Process(double delta)
	{
		if (_player == null) return;

		if (_player.BackgroundSpeed > 0f)
		{
			Vector2 offset = ScrollOffset;
			offset.X -= _player.BackgroundSpeed * (float)delta * _speedMultiplier;
			ScrollOffset = offset;

			Vector2 roadOffset = _roadParallax.ScrollOffset;
			roadOffset.X -= _player.BackgroundSpeed * (float)delta * _roadSpeedMultiplier;
			_roadParallax.ScrollOffset = roadOffset;
			
			float distanceInCurrentBiome =  _player.DistanceTravelled - _previousThreshold;
			BiomeProgressPercent = Mathf.Clamp((distanceInCurrentBiome / _distancePerBiome) * 100f, 0f, 100f);
			
			EmitSignal(SignalName.BiomeProgressUpdated, BiomeProgressPercent);
		}

		if (!_transition && _player.DistanceTravelled >= _nextThreshold)
		{
			StartBiomeTransition();
		}
	}

	public void StartBiomeTransition()
	{
		if (_currentBiomeIndex >= 3) return;

		_transition = true;
		_previousThreshold = _nextThreshold;
		_nextThreshold += _distancePerBiome;
		
		// picks next biome and loops back to 1 at the end
		int targetBiome = _currentBiomeIndex + 1;
		string targetAnimation = targetBiome == 2 ? _biome2Anim : _biome3Anim;

		Tween tween = CreateTween();
		tween.SetParallel(true);

		if (_nextSprite != null)
		{
			_nextSprite.Play(targetAnimation);
			tween.TweenProperty(_nextSprite, "modulate:a", 1.0f, _fadeDuration);
		}

		if (_nextRoadSprite != null)
		{
			_nextRoadSprite.Play(targetAnimation);
			tween.TweenProperty(_nextRoadSprite, "modulate:a", 1.0f, _fadeDuration);
		}

		tween.Chain().TweenCallback(Callable.From(() => FinishBiomeTransition(targetBiome, targetAnimation)));
		

		if (targetBiome == 3)
		{
			Color color = _bossFightBarSprite.Modulate;
			color.A = 1;
			_bossFightBarSprite.Modulate = color;
			
			//this is a horrible solution but it works.
			_blenderBar.QueueFree();
			_blenderChaser.QueueFree();
		}
	}

	private void FinishBiomeTransition(int newBiome, string newAnimation)
	{
		_currentBiomeIndex = newBiome;
		
		// background
		
		if (_currentSprite == null) return;
		if (_nextSprite == null) return;
		
		_currentSprite.Play(newAnimation);
		_currentSprite.Frame = _nextSprite.Frame;
		_currentSprite.FrameProgress = _nextSprite.FrameProgress;
	
		Color color = _nextSprite.Modulate;
		color.A = 0;
		_nextSprite.Modulate = color;
		_nextSprite.Stop();
		
		// road
		
		if (_currentRoadSprite == null) return;
		if (_nextRoadSprite == null) return;
		
		_currentRoadSprite.Play(newAnimation);
		_currentRoadSprite.Frame = _nextRoadSprite.Frame;
		_currentRoadSprite.FrameProgress = _nextRoadSprite.FrameProgress;
		
		Color color2 = _nextSprite.Modulate;
		color2.A = 0;
		_nextRoadSprite.Modulate = color2;
		_nextRoadSprite.Stop();
		
		_transition = false;
		
	}

	public float GetBiomeProgressPercent(float distanceTravelled)
	{
		if (_currentBiomeIndex >= 3) return 0f; 
		float distanceInCurrentBiome = distanceTravelled - _previousThreshold;
		return Mathf.Clamp((distanceInCurrentBiome / _distancePerBiome) * 100f, 0f, 100f);
	}
}
