using Godot;
using System;

public partial class Card : Node2D
{
	[Signal]
	public delegate void ShowCardEventHandler();
	[Export] public Vector2 TargetScale = new Vector2(2f, 2f);
    [Export] public float Smoothness = 5f;
	public override void _Ready()
	{
		ShowCard += OnShowCard;
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}

	private void OnShowCard()
	{
		float weight = Mathf.Clamp((float)1 * Smoothness, 0f, 1f);
        Scale = Scale.Lerp(TargetScale, weight);
	}
}
