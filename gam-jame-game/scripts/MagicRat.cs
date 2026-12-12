using Godot;
using System;
using System.Drawing;

public partial class MagicRat : AnimatedSprite2D
{
	private Control _control;
	[Export] private AnimationPlayer _animPlayer;
	[Export] private Button _proceedBtn;
	private bool _isShown = false;
	
	public override void _Ready()
	{
		_control = GetNode<Control>("Control");
		_control.GuiInput += OnControlGuiInput;
		BuffCards.Instance.RefreshBuffs();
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

	public async void ProceedPressed()
	{
		_proceedBtn.Visible = false;

		_animPlayer.PlayBackwards("cards_draw");
		await ToSignal(_animPlayer, AnimationPlayer.SignalName.AnimationFinished);

		_control.MouseFilter = Control.MouseFilterEnum.Stop;
	}
	
}
