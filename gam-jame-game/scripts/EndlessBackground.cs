using Godot;
using System;

public partial class EndlessBackground : Parallax2D
{
	[Signal]
	public delegate void BiomeProgressUpdatedEventHandler(float progressPercent);
	
	[Export] private float _speedMultiplier = 1.0f;
	
	[Export] private Kukirat _player;
	[Export] private Sprite2D _currentSprite;
	[Export] private Sprite2D _nextSprite;

	[Export] private Texture2D[] _biomeTextures;
	[Export] private float _distancePerBiome = 15000f;
	[Export] private float _fadeDuration = 1.5f;

	public float BiomeProgressPercent = 0f;

	private int _currentBiomeIndex = 0;
	private bool _transition = false;
	private float _previousThreshold = 0f;
	private float _nextThreshold = 15000f;

	public override void _Ready()
	{
		_previousThreshold = 0f;
		_nextThreshold = _distancePerBiome;
	}
	
	public override void _Process(double delta)
	{
		if (_player == null) return;

		if (_player.BackgroundSpeed > 0f)
		{
			Vector2 offset = ScrollOffset;
			offset.X -= _player.BackgroundSpeed * (float)delta * _speedMultiplier;
			ScrollOffset = offset;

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
		if (_biomeTextures == null || _biomeTextures.Length <= 1) return;

		_transition = true;

		_previousThreshold = _nextThreshold;
		_nextThreshold += _distancePerBiome;
		
		// picks next biome and loops back to 0 at the end
		int nextIndex = (_currentBiomeIndex + 1) % _biomeTextures.Length;
		_nextSprite.Texture = _biomeTextures[nextIndex];

		Tween tween = CreateTween();
		tween.TweenProperty(_nextSprite, "modulate:a", 1.0f, _fadeDuration);
		tween.TweenCallback(Callable.From(() => FinishBiomeTransition(nextIndex)));
	}

	private void FinishBiomeTransition(int newIndex)
	{
		_currentBiomeIndex = newIndex;
		_currentSprite.Texture = _biomeTextures[_currentBiomeIndex];
	
		Color color = _nextSprite.Modulate;
		color.A = 0;
		_nextSprite.Modulate = color;
		
		_transition = false;
	}

	public float GetBiomeProgressPercent(float distanceTravelled)
	{
		float distanceInCurrentBiome = distanceTravelled - _previousThreshold;
		return Mathf.Clamp((distanceInCurrentBiome / _distancePerBiome) * 100f, 0f, 100f);
	}
}
