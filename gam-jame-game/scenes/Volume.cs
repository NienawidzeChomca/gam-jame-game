using Godot;
using System;

public partial class Volume : HSlider
{
	private int _master;
	public override void _Ready()
	{
		_master = AudioServer.GetBusIndex("Master");
		Value = Mathf.DbToLinear(AudioServer.GetBusVolumeDb(_master));
		ValueChanged += OnVolumeChanged;
	}

	private void OnVolumeChanged(double newVolume)
	{
		float volumeDb = Mathf.LinearToDb((float)newVolume);
		AudioServer.SetBusVolumeDb(_master, volumeDb);
		
		AudioServer.SetBusMute(_master, newVolume <= 0);
	}
}
