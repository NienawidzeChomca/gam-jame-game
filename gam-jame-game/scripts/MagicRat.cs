using Godot;
using System;
using System.Drawing;

public partial class MagicRat : AnimatedSprite2D
{
	[Export]
	private Label _label;
	[Export]
	private Card[] _cards = new Card[3];
	public override void _Ready()
	{
		_WriteSpeech(3);
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}

	public void _WriteSpeech(int line)
	{
		switch (line) {
			case 1:
				_label.Text = "xd";
				break;
			default:
				foreach (var item in _cards)
				{
					item.EmitSignal(Card.SignalName.ShowCard);
				}
				break;
		}
	}
}
