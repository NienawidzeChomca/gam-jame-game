using Godot;
using System;

public partial class Card : TextureRect
{
	[Signal] public delegate void ShowCardEventHandler();
	private AnimationPlayer _animPlayer;
	[Export] private int _cardIndex;
	[Export] public Texture2D _abilityTexture;
	private bool _isShown = false;

	public override void _Ready()
	{
		_animPlayer = GetNode<AnimationPlayer>("AnimationPlayer");
	}
	
	public override void _GuiInput(InputEvent @event)
	{
		if (@event is InputEventMouseButton mbe && mbe.ButtonIndex == MouseButton.Left && mbe.Pressed && !_isShown)
		{
			_animPlayer.Play("show_card");
			_isShown = true;
			BuffCards.Instance.AddCardByIndex(_cardIndex);

			EmitSignal(SignalName.ShowCard);
		}
	}

	public void SwapTexture()
	{
		Texture = BuffCards.Instance.BuffsQueue[_cardIndex].Icon;
	}
}
