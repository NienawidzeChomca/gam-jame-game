using Godot;
using System;

public partial class Card : TextureRect
{
	[Signal]
	public delegate void ShowCardEventHandler();
	private AnimationPlayer _animPlayer;
	[Export]
	public Texture2D _abilityTexture;
	private bool _isShown = false;

	public override void _Ready()
	{
		ShowCard += OnShowCard;
		_animPlayer = GetNode<AnimationPlayer>("AnimationPlayer");
	}

	private void OnShowCard()
	{
	}
	
	public override void _GuiInput(InputEvent @event)
	{
		if (@event is InputEventMouseButton mbe && mbe.ButtonIndex == MouseButton.Left && mbe.Pressed && !_isShown)
		{
			_animPlayer.Play("show_card");
			_isShown = true;
		}
	}
}
