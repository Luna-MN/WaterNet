using Godot;
using System;
[Tool]
public partial class Pipe : Node2D
{
    [Export]
    public Vector2[] points;
    [Export]
    public Colors.PickColor color;
}
