using Godot;
using System;
using System.Drawing;

public partial class MagicRat : AnimatedSprite2D
{
	private Control _control;
	[Export] private AnimationPlayer _animPlayer;
	[Export] private Button _proceedBtn;
	[Export] private Card[] _cards;
	private bool _isShown = false;
	private int _cardsShown = 0;

	public override void _Ready()
	{
		_control = GetNode<Control>("Control");
		_control.GuiInput += OnControlGuiInput;
		BuffCards.Instance.RefreshBuffs();
		if (_cards != null)
		{
			foreach (Card card in _cards)
			{
				card.ShowCard += CardShownReceive;
			}
		}
	}

	public void _WriteSpeech(int line)
	{
		//Tu będą dymki
	}

	private async void OnControlGuiInput(InputEvent @event)
	{
		if (@event is InputEventMouseButton mbe && mbe.ButtonIndex == MouseButton.Left && mbe.Pressed)
		{
			_control.MouseFilter = Control.MouseFilterEnum.Ignore;
			_animPlayer.Play("cards_draw");
			await ToSignal(_animPlayer, AnimationPlayer.SignalName.AnimationFinished);
		}
	}

	public void CardShownReceive()
	{
		_proceedBtn.Visible = true;
		_cardsShown++;
	}

	public void ProceedPressed()
	{
		// Changing scene: TBA
		GetNode<SceneManager>("/root/SceneManager").ChangeSceneToWorld();
	}

}
