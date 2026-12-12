using Godot;
using System;

public partial class DistanceBar : ProgressBar
{
    [Export] private EndlessBackground _background;

    public override void _Ready()
    {
        if (_background == null) return;
        
        Value = 0;
        _background.BiomeProgressUpdated += OnBiomeProgressUpdated;
    }

    private void OnBiomeProgressUpdated(float progressPercent)
    {
        Value = progressPercent;
    }
}
