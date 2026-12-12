using Godot;
using System;
using System.Collections.Generic;

public partial class Obstacles : Node2D
{
	private Kukirat mKukirat;

  private const float WALLSPACING = 400.0f;
  private const ushort MAXWALLSINFRAME = 5;
  private const short LEFTCLIP = -128;
  private const short RIGHTCLIP = 615;

  private PackedScene mWallScene = GD.Load<PackedScene>("res://scenes/wall.tscn");
   
  private Queue<Node2D> mWalls = new();
  private static readonly short[] ranks = {121, 215, 317};

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		mKukirat = GetNode<Kukirat>("../Kukirat");

		// spawn first wall
		spawnWall(new(RIGHTCLIP, ranks[GD.RandRange(0, 2)]));
	}

	private float lastSpawnTravelledDistance = 0.0f;
	private float lastTravelledDistance = 0.0f;

	public override void _Process(double delta)
	{
		if (mWalls.Count > 0 && mWalls.Peek().Position.X <= LEFTCLIP)
			mWalls.Dequeue().QueueFree();

		float deltaSpawnTravelled = mKukirat.DistanceTravelled - lastSpawnTravelledDistance;

		if (deltaSpawnTravelled >= WALLSPACING)
		{
			lastSpawnTravelledDistance = mKukirat.DistanceTravelled;
			spawnWallWave();
		}

		float deltaTravelled = mKukirat.DistanceTravelled - lastTravelledDistance;

		foreach (Node2D wall in mWalls)
			wall.Position -= new Vector2(deltaTravelled, 0.0f);

		lastTravelledDistance = mKukirat.DistanceTravelled;
	}

	private void spawnWall(Vector2 pos)
	{
		GD.Print("SPAWNING WALL");
		Node2D wall = mWallScene.Instantiate<Node2D>();

		GD.Print($"Instance: {wall}");
		GD.Print($"Position: {pos}");
		AddChild(wall);
		wall.Position = pos;

		mWalls.Enqueue(wall);
		GD.Print($"Children: {GetChildCount()}");
	}

	private void spawnWallWave()
	{
		int firstIndex = GD.RandRange(0, 2);
		spawnWall(new Vector2(RIGHTCLIP, ranks[firstIndex]));

		if (GD.RandRange(0, 2) == 0)
		{
			int secondIndex = (firstIndex + GD.RandRange(1, 2)) % ranks.Length;
			spawnWall(new Vector2(RIGHTCLIP, ranks[secondIndex]));
		}
	}

	private void popWall()
	{
		if (mWalls.Count == 0)
			return;

		mWalls.Dequeue().QueueFree();
	}
}
