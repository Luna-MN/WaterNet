using Godot;
using System;

public partial class MainGame : Node2D
{
    [Export]
    public GameClock GameClock;
    [Export]
    public SimulationEngine SimulationEngine;
    public Info Info;

    public override void _Ready()
    {
        GameClock.OnTick += SimulationEngine.SimulateTick;
        GameClock.OnNewDay += SimulationEngine.SimulateDay;
    }

    public override void _Process(double delta)
    {
        Info = GetNode<Info>("%Info");
        Info.Data.Add("Time 24", GameClock.FormattedTime24);
        Info.Data.Add("Time 12", GameClock.FormatterTime12);
        Info.Data.Add("Ticks per second", GameClock.TicksPerSecond.ToString());
    }
}