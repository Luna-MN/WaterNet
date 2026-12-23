using Godot;
using System;

public partial class WaterNode : Node2D
{

    /// <summary> Input node </summary>
    public WaterNode Input;
    /// <summary> Flow measured in Ml/d </summary>
    public float InputFlow;
    /// <summary> Pressure measured in mAOD </summary>
    public float InputPressure;
    /// <summary> Input Water Color </summary>
    [Export]
    public Colors.PickColor InputWaterColor;
    
    /// <summary> Output node </summary>
    public WaterNode Output;
    /// <summary> Flow measured in Ml/d </summary>
    public float OutputFlow;
    /// <summary> Pressure measured in mAOD </summary>
    public float OutputPressure;
    /// <summary>Output Water Color</summary>
    [Export]
    public Colors.PickColor OutputWaterColor;
}
