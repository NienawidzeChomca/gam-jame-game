using Godot;
using System;
using System.Reflection.Metadata;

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

	[ExportGroup("elements")]
	[Export] private Parallax2D _elementsParallax;
	[Export] private float _elementsSpeedMultiplier = 1.0f;
	[Export] private AnimatedSprite2D _currentElementsSprite;
	[Export] private AnimatedSprite2D _nextElementsSprite;

	[ExportGroup("(three) biome animation names")] 
	[Export] private string _biome1Anim = "biome1";
	[Export] private string _biome2Anim = "biome2";
	[Export] private string _biome3Anim = "biome3";
	
	[Export] private float _distancePerBiome = 15000f;
	[Export] private float _fadeDuration = 1.5f;

	[Export] private Sprite2D _bossFightBarSprite;
	[Export] private BlenderChaser _blenderChaser;
	[Export] private BlenderBar _blenderBar;

	[ExportGroup("Audiophiles")] 

	[Export] private AudioStream biome1Stream { get; set; }
	[Export] private AudioStream biome2Stream { get; set; }
	[Export] private AudioStream biome3Stream { get; set; }
	[Export] private AudioStreamPlayer music { get; set; }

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
		_currentElementsSprite.Play(_biome1Anim);

		_nextSprite.Modulate = new Color(1, 1, 1, 0);
		_nextElementsSprite.Modulate = new Color(1, 1, 1, 0);

		if (biome1Stream != null)
		{
			music.Stream = biome1Stream;
		}
		music.Play();
	}
	
	public override void _Process(double delta)
	{
		if (_player == null) return;

		switch (_currentBiomeIndex)
		{
			case 1:
				if (music.Stream != biome1Stream || !music.Playing)
				{
					music.Stream = biome1Stream;
					music.Play();
				}
				break;

			case 2:
				if (music.Stream != biome2Stream || !music.Playing)
				{
					music.Stream = biome2Stream;
					music.Play();
				}
				break;

			case 3:
				if (music.Stream != biome3Stream || !music.Playing)
				{
					music.Stream = biome3Stream;
					music.Play();
				}

				if (_player.DistanceTravelled >= _nextThreshold)
				{
					GetNode<SceneManager>("/root/SceneManager").ChangeSceneToRestart();
				}
				break;
		}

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

		if (_elementsParallax != null)
		{
			Vector2 elementsOffset = _elementsParallax.ScrollOffset;
			elementsOffset.X -= _player.BackgroundSpeed * (float)delta * _elementsSpeedMultiplier;
			_elementsParallax.ScrollOffset = elementsOffset;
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

		if (_nextElementsSprite != null)
		{
			_nextElementsSprite.Play(targetAnimation);
			tween.TweenProperty(_nextElementsSprite, "modulate:a", 1.0f, _fadeDuration);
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
	if (_currentSprite != null && _nextSprite != null)
	{
		_currentSprite.Play(newAnimation);
		_currentSprite.Frame = _nextSprite.Frame;
		_currentSprite.FrameProgress = _nextSprite.FrameProgress;
	
		Color color = _nextSprite.Modulate;
		color.A = 0;
		_nextSprite.Modulate = color;
		_nextSprite.Stop();
	}
	
	// road
	if (_currentRoadSprite != null && _nextRoadSprite != null)
	{
		_currentRoadSprite.Play(newAnimation);
		_currentRoadSprite.Frame = _nextRoadSprite.Frame;
		_currentRoadSprite.FrameProgress = _nextRoadSprite.FrameProgress;
		
		Color color2 = _nextRoadSprite.Modulate;
		color2.A = 0;
		_nextRoadSprite.Modulate = color2;
		_nextRoadSprite.Stop();
	}
	
	// elements
	if (_currentElementsSprite != null && _nextElementsSprite != null)
	{
		_currentElementsSprite.Play(newAnimation);
		_currentElementsSprite.Frame = _nextElementsSprite.Frame;
		_currentElementsSprite.FrameProgress = _nextElementsSprite.FrameProgress;
		
		Color color3 = _nextElementsSprite.Modulate;
		color3.A = 0;
		_nextElementsSprite.Modulate = color3;
		_nextElementsSprite.Stop();
	}
	
	_transition = false;
}
	public float GetBiomeProgressPercent(float distanceTravelled)
	{
		if (_currentBiomeIndex >= 3) return 0f; 
		float distanceInCurrentBiome = distanceTravelled - _previousThreshold;
		return Mathf.Clamp((distanceInCurrentBiome / _distancePerBiome) * 100f, 0f, 100f);
	}
}
