using Godot;
using System;

public partial class Abstraction : WaterNode
{
	[Export] public float StoredWater;
	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}

	public void OnTick(double tickSeconds)
	{
		float requested = OutputFlowPerTick;
		float extracted = Mathf.Clamp(requested, 0f, StoredWater);

		StoredWater -= extracted;
	}
}
