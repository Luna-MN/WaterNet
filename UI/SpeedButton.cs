using Godot;
using System;

public partial class SpeedButton : Button
{
    [Export]
    public int Speed = 1;
    
    public override void _Pressed()
    {
        GetTree().Root.GetNode<GameClock>("MainGame/GameClock").SetSpeed(Speed);
    }
}
