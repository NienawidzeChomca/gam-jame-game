using Godot;
using System;
using System.Drawing;

public partial class MagicRat : AnimatedSprite2D
{
	[Export]
	private Label _label;
	[Export]
	private Card[] _cards = new Card[3];
	private int[] cardStarts = [38, 132, 226];
	private Control _control;
	private bool isShowed = false;
	public override void _Ready()
	{
		_control = GetNode<Control>("Control");
        _control.GuiInput += OnControlGuiInput;

		for (int i = 0; i < 3; i++)
		{
			_cards[i].GlobalPosition = new Vector2(cardStarts[i], (!isShowed ? 200 : 46));
		}
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}

	public void _WriteSpeech(int line)
	{
		//Tu będą dymki
	}

	private void OnControlGuiInput(InputEvent @event)
    {

		//Tutaj animacja powinna być
		//Wykonuje sie przy kliknięciu w kule

        if (@event is InputEventMouseButton mbe && mbe.ButtonIndex == MouseButton.Left && mbe.Pressed)
        {
			for (int i = 0; i < 3; i++)
			{
				_cards[i].GlobalPosition = new Vector2(cardStarts[i], (isShowed ? 200 : 46));
			}
			isShowed = !isShowed;
        }
    }
	
}

