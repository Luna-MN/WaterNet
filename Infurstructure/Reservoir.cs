using Godot;
using System;
[Tool]
public partial class Reservoir : WaterNode
{
    [Export]
    public float MaxCapacity;
    public float StoredWater;
    public override void _Ready()
    {
        InputPosition = GetNode<Node2D>("Input").GlobalPosition;
        GetNode<GameClock>("%GameClock").OnTick += OnTick;
    }

    public override void _Process(double delta)
    {
        GetTree().Root.GetNode<MainGame>("MainGame").Info.Data.Add("Res Stored Water", StoredWater.ToString());
    }
    public override void OnTick(double tickSeconds)
    {
        base.OnTick(tickSeconds);
        float requested = InputFlowPerTick;
        float extracted = Mathf.Clamp(requested, 0f, MaxCapacity);

        StoredWater += extracted;
    }
}
