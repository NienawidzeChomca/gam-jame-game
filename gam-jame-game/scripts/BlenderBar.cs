using Godot;
using System;

public partial class BlenderBar : ProgressBar
{
	[Export] private BlenderChaser _blenderChaser;
	[Export] private Sprite2D _blenderPositionSprite;
	public override void _Ready()
	{
		if (_blenderChaser == null) return;

		Value = 0;
		_blenderChaser.BlenderProgressUpdated += OnBlenderProgressUpdated;
	}

	private void OnBlenderProgressUpdated(float progress)
	{
		Value = progress;
		if (Value <= 0)
		{
			var modulate = _blenderPositionSprite.SelfModulate;
			modulate.A = 0;
			_blenderPositionSprite.SelfModulate = modulate;
		}
		else
		{
			var modulate = _blenderPositionSprite.SelfModulate;
			modulate.A = 1;
			_blenderPositionSprite.SelfModulate = modulate;
		}
		_blenderPositionSprite.GlobalPosition = GetExactFillTipGlobal();
	}
	
	public Vector2 GetExactFillTipGlobal()
	{
		StyleBox bgStyle = GetThemeStylebox("background");
		float leftMargin = bgStyle.GetMargin(Side.Left);
		float rightMargin = bgStyle.GetMargin(Side.Right);

		float usableWidth = Size.X - (leftMargin + rightMargin);
		float currentX = leftMargin + (usableWidth * (float)Ratio);

		return GlobalPosition + new Vector2(currentX, Size.Y * 0.5f);
	}
}
