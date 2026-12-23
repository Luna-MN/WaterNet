using Godot;
using System;
[Tool]
public partial class Abstraction : WaterNode
{
	[Export] public float StoredWater;

	public override void _Ready()
	{
		OutputPosition = GetNode<Node2D>("Output").GlobalPosition;
		GetNode<GameClock>("%GameClock").OnTick += OnTick;
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		GetTree().Root.GetNode<MainGame>("MainGame").Info.Data.Add("BH Stored Water", StoredWater.ToString());
	}

	public override void OnTick(double tickSeconds)
	{
		base.OnTick(tickSeconds);
		float requested = OutputFlowPerTick;
		float extracted = Mathf.Clamp(requested, 0f, StoredWater);

		StoredWater -= extracted;
	}
}
