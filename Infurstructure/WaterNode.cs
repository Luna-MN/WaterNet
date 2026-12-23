using Godot;
using System;

[GlobalClass]
public partial class WaterNode : Node2D
{

    /// <summary> Input node </summary>
    [Export]
    public WaterNode Input;
    /// <summary> Flow measured in Ml/d </summary>
    [Export]
    public float InputFlow;
    public Vector2 InputPosition;
    public float InputFlowPerTick;
    /// <summary> Pressure measured in mAOD </summary>
    [Export]
    public float InputPressure;
    /// <summary> Input Water Color </summary>
    [Export]
    public Colors.PickColor InputWaterColor;
    
    /// <summary> Output node </summary>
    [Export]
    public WaterNode Output;
    /// <summary> Flow measured in Ml/d </summary>
    [Export]
    public float OutputFlow;
    public Vector2 OutputPosition;
    public float OutputFlowPerTick;
    /// <summary> Pressure measured in mAOD </summary>
    [Export]
    public float OutputPressure;
    /// <summary>Output Water Color</summary>
    [Export]
    public Colors.PickColor OutputWaterColor;

    public virtual void OnTick(double tickSeconds)
    {
        OutputFlowPerTick = (float)(OutputFlow * tickSeconds / GameClock.SecondsPerDay);
        InputFlowPerTick = (float)(InputFlow * tickSeconds / GameClock.SecondsPerDay);
    }
}