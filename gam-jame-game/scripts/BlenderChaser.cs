using Godot;
using System;

public partial class BlenderChaser : Node
{
	[Signal] public delegate void BlenderProgressUpdatedEventHandler(float progress);

	[Export] private Kukirat _player;
	[Export] private EndlessBackground _background;
	

	[Export] private float _speed = 500.0f;
	[Export] private float _startingDistanceBehind = 5000.0f;
	[Export] private float _maxTrackingDistance = 2000.0f;

	[Export] private GameOverScreen _gameOverScreen;

	public float BlenderDistanceTravelled;
	public bool HasCaughtPlayer;

	public override void _Ready()
	{
		if (_player == null) return;

		BlenderDistanceTravelled = _player.DistanceTravelled - _startingDistanceBehind;
		foreach (var buff in BuffCards.Instance.ActiveBuffs)
		{
			if (buff.BuffName == "Heartly Donut") _speed *= 1.25f;
		}
	}

	public override void _PhysicsProcess(double delta)
	{
		if (_player == null) return;

		BlenderDistanceTravelled += _speed * (float)delta;

		float distanceBehind = _player.DistanceTravelled - BlenderDistanceTravelled;

		if (distanceBehind <= 0f)
		{
			BlenderDistanceTravelled = _player.DistanceTravelled;
			HasCaughtPlayer = true;
			GD.Print("Blender caught ze rat Lol");
			_gameOverScreen.ShowGameOver();
		}
		else
		{
			HasCaughtPlayer = false;
			GD.Print("BLENDER POSITION: " + BlenderDistanceTravelled);
		}

		float progress = _background.GetBiomeProgressPercent(BlenderDistanceTravelled);

		EmitSignal(SignalName.BlenderProgressUpdated, progress);
	}
}
