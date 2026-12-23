using Godot;
using System;
[Tool]
public partial class Pipe : WaterNode
{
    [Export]
    public Vector2[] points;

    public override void _Ready()
    {
        GetNode<GameClock>("%GameClock").OnTick += OnTick;
        InputPosition = Input.GlobalPosition;
        OutputPosition = Output.GlobalPosition;
        points = new Vector2[2];
        points[0] = InputPosition;
        points[1] = OutputPosition;
    }
    public override void OnTick(double tickSeconds)
    {
        base.OnTick(tickSeconds);
        Output.InputFlow = Input.OutputFlow;
        OutputFlow = Input.OutputFlow;
        InputFlow = Input.OutputFlow;
    }
}
