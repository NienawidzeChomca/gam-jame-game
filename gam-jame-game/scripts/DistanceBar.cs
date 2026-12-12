using Godot;
using System;

public partial class DistanceBar : ProgressBar
{
    [Export] private EndlessBackground _background;
    [Export] private Sprite2D _playerPositionSprite;

    public override void _Ready()
    {
        if (_background == null) return;
        
        Value = 0;
        _background.BiomeProgressUpdated += OnBiomeProgressUpdated;
    }

    private void OnBiomeProgressUpdated(float progressPercent)
    {
        Value = progressPercent;
        _playerPositionSprite.GlobalPosition = GetExactFillTipGlobal();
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
