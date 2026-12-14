using Godot;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

public partial class BuffCards : Node
{
	public static BuffCards Instance { get; private set; }
	[Export] public Buff[] AllBuffs { get; set; }

	public HashSet<Buff> ActiveBuffs = new();

	public Buff[] BuffsQueue = new Buff[3];

	public override void _Ready()
    {
        Instance = this;

		AllBuffs = [
			new Buff{
				BuffName = "Heartly Donut",
				DialogueText = "+ One Bonus Life\n- Increased Blender's Speed",
				Icon = GD.Load<Texture2D>("res://assets/1.png")
			},
			new Buff{
				BuffName = "Devil's Engine",
				DialogueText = "+ Increased Kukirin's Speed by 25%\n- Increased Kukirin's Slowdown Rate by 50%",
				Icon = GD.Load<Texture2D>("res://assets/2.png")
			},
			new Buff{
				BuffName = "Happy Carrot",
				DialogueText = "+ One Bonus Life\n- One Less Life",
				Icon = GD.Load<Texture2D>("res://assets/3.png")
			},
			new Buff{
				BuffName = "Blended Revenge",
				DialogueText = "+ Skip Half of the First Biome\n- One Less Life",
				Icon = GD.Load<Texture2D>("res://assets/4.png")
			}
		];
    }

	public Buff[] GetRandomBuffSet(int n)
	{
		if (n <= 0) return [];

		if (n > AllBuffs.Length)
		{
			n = AllBuffs.Length;
			GD.PushError("GetRandomBuffSet function requested more buffs than available");
		}

		for(int i = 0; i < n; i++)
		{
			int randIndex = GD.RandRange(i, AllBuffs.Length - 1);
			(AllBuffs[i], AllBuffs[randIndex]) = (AllBuffs[randIndex], AllBuffs[i]);
		}

		return AllBuffs[..n];
	}

	public void RefreshBuffs()
	{
		ActiveBuffs = [];
		BuffsQueue = GetRandomBuffSet(3);
	}

	public void AddCardByIndex(int index)
	{
		index = Math.Min(index, BuffsQueue.Length - 1);
		index = Math.Max(index, 0);

		ActiveBuffs.Add(BuffsQueue[index]);
		GD.Print(BuffsQueue[index].BuffName);
	}
}
