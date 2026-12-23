using Godot;
using System;

[Tool]
public partial class PipeLine : Line2D
{
    private Pipe pipe;
    [Export]
    public Colors.PickColor pickColor;
    public override void _Ready()
    {
        pipe = GetParent<Pipe>();
    }
    
    public override void _Process(double delta)
    {
        if (pickColor != Colors.PickColor.None && Name == "Fill")
        {
            Gradient = new Gradient()
            {
                Colors = [Colors.GetColor(pipe.InputWaterColor), Colors.GetColor(pipe.OutputWaterColor)]
            };
        }

        if (pipe != null && pipe.points != null)
        {
            Points = pipe.points;
        }
    }
}