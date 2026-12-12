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
				BuffName = "Placeholder1",
				DialogueText = "Desc Placeholder1",
				Icon = GD.Load<Texture2D>("res://assets/mexican wall.png")
			},
			new Buff{
				BuffName = "Placeholder2",
				DialogueText = "Desc Placeholder1",
				Icon = GD.Load<Texture2D>("res://assets/mexican wall.png")
			},
			new Buff{
				BuffName = "Placeholder3",
				DialogueText = "Desc Placeholder1",
				Icon = GD.Load<Texture2D>("res://assets/mexican wall.png")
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
