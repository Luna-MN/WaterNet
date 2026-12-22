using Godot;
using System;
using System.Collections.Generic;

public partial class Info : Control
{
    [Export]
    public RichTextLabel Label { get; private set; }

    public Dictionary<string, string> Data { get; private set; } = new Dictionary<string, string>();
    public override void _Process(double delta)
    {
        Label.Text = "";
        foreach (var item in Data)
        {
            Label.Text += $"{item.Key}: {item.Value}\n";
        }
        Data.Clear();
    }
}
