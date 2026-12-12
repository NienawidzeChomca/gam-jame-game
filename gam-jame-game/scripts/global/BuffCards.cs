using Godot;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

public partial class BuffCards : Node
{
	public static BuffCards Instance { get; private set; }
	public enum Buff
	{
		Placeholder1,
		Placeholder2,
		Placeholder3,
		Placeholder4
	}

	public HashSet<Buff> ActiveBuffs = new();

	public Buff[] BuffsQueue = new Buff[3];

	public override void _Ready()
    {
        Instance = this;
    }

	public Buff[] GetRandomBuffSet(int n)
	{
		if (n <= 0) return [];

		Buff[] allBuffs = Enum.GetValues<Buff>();

		if (n > allBuffs.Length)
		{
			n = allBuffs.Length;
			GD.PushError("GetRandomBuffSet function requested more buffs than available");
		}

		for(int i = 0; i < n; i++)
		{
			int randIndex = GD.RandRange(i, allBuffs.Length - 1);
			(allBuffs[i], allBuffs[randIndex]) = (allBuffs[randIndex], allBuffs[i]);
		}

		return allBuffs[..n];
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
		GD.Print(BuffsQueue[index]);
	}
}
