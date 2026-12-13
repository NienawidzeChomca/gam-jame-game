using Godot;
using System;

public partial class Card : TextureRect
{
	[Signal] public delegate void ShowCardEventHandler();
	private AnimationPlayer _animPlayer;
	[Export] private int _cardIndex;
	[Export] public Texture2D _abilityTexture;
	[Export] public Label _desc;
	private bool _isShown = false;

	public override void _Ready()
	{
		_animPlayer = GetNode<AnimationPlayer>("AnimationPlayer");
		MouseEntered += OnMouseEntered;
        MouseExited += OnMouseExited;
	}
	
	public override void _GuiInput(InputEvent @event)
	{
		if (@event is InputEventMouseButton mbe && mbe.ButtonIndex == MouseButton.Left && mbe.Pressed && !_isShown)
		{
			_animPlayer.Play("show_card");
			_isShown = true;
			BuffCards.Instance.AddCardByIndex(_cardIndex);

			EmitSignal(SignalName.ShowCard);
			_desc.Text = BuffCards.Instance.AllBuffs[_cardIndex].DialogueText;
		}
	}
	private void OnMouseEntered() {
		if(_isShown) {
			_desc.Text = BuffCards.Instance.AllBuffs[_cardIndex].DialogueText;
		}
	}
	private void OnMouseExited() {
		_desc.Text = "";
	}

	public void SwapTexture()
	{
		Texture = BuffCards.Instance.BuffsQueue[_cardIndex].Icon;
	}
}
