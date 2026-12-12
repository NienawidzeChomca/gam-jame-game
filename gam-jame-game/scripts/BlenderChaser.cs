using Godot;
using System;

public partial class BlenderChaser : Node
{
    [Signal] public delegate void BlenderProgressUpdatedEventHandler(float progress);

    [Export] private Kukirat _player;
    [Export] private EndlessBackground _background;
    

    [Export] private float _speed = 250.0f;
    [Export] private float _startingDistanceBehind = 1000.0f;
    [Export] private float _maxTrackingDistance = 2000.0f;

    public float BlenderDistanceTravelled;
    public bool HasCaughtPlayer;

    public override void _Ready()
    {
        if (_player == null) return;

        BlenderDistanceTravelled = _player.DistanceTravelled - _startingDistanceBehind;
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
