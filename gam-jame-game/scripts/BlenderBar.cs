using Godot;
using System;

public partial class BlenderBar : ProgressBar
{
	[Export] private BlenderChaser _blenderChaser;
	public override void _Ready()
	{
		if (_blenderChaser == null) return;

		Value = 0;
		_blenderChaser.BlenderProgressUpdated += OnBlenderProgressUpdated;
	}

	private void OnBlenderProgressUpdated(float progress)
	{
		Value = progress;
	}
}
