using Godot;
using System;

public partial class Card : Control
{
	[Signal]
	public delegate void ShowCardEventHandler();

	[Export]
	public Texture2D cardTexture;

	public Sprite2D tekstur;

	public override void _Ready()
	{
		tekstur = GetNode<Sprite2D>("Texture");

		ShowCard += OnShowCard;
		SetSize(new Vector2(56, 84));
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}

	private void OnShowCard()
	{
		
	}
	public override void _GuiInput(InputEvent @event)
	{
		//Tutaj animacja i zmiana tekstury
		//Wysle na dc jak chciałbym by to wygladało


		if (@event is InputEventMouseButton mbe && mbe.ButtonIndex == MouseButton.Left && mbe.Pressed)
		{
			tekstur.Texture = cardTexture;
		}
	}
}
