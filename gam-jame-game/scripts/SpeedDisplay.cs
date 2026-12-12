using Godot;
using System;

public partial class SpeedDisplay : Label
{
	[Export] private Kukirat _player;
	public override void _Process(double delta)
	{
		if (_player == null) return;

		Text = $"{_player.SpeedKmh:0} km/h";
	}
}
