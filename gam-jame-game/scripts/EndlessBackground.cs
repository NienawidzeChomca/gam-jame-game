using Godot;
using System;

public partial class EndlessBackground : Parallax2D
{
	[Export] private float _speedMultiplier = 1.0f;
	
	[Export] private Kukirat _player;
	[Export] private Sprite2D _currentSprite;
	[Export] private Sprite2D _nextSprite;

	[Export] private Texture2D[] _biomeTextures;
	[Export] private float _distanceToNextBiome;
	[Export] private float _fadeDuration = 1.5f;

	private int _currentBiomeIndex = 0;
	private bool _transition = false;
	
	public override void _Process(double delta)
	{
		if (_player == null) return;

		Vector2 offset = ScrollOffset;
		offset.X -= _player.BackgroundSpeed * (float)delta * _speedMultiplier;
		ScrollOffset = offset;

		if (!_transition && _player.DistanceTravelled >= _distanceToNextBiome)
		{
			StartBiomeTransition();
		}
	}

	public void StartBiomeTransition()
	{
		if (_biomeTextures == null || _biomeTextures.Length <= 1) return;

		_transition = true;
		_distanceToNextBiome += 15000;
		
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
}
