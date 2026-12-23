using Godot;
using System;

public partial class SpeedButton : Button
{
    [Export]
    public double Speed = 1;

    private GameClock _clock;

    public override void _Ready()
    {
        ToggleMode = true;
        _clock = GetNode<GameClock>("/root/MainGame/GameClock");
    }

    public override void _Pressed()
    {
        _clock.SetSpeed(Speed);
    }

    public override void _Process(double delta)
    {
        SetPressedNoSignal(_clock.Speed == Speed);
    }
}
