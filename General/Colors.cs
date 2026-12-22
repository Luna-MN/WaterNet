using Godot;
using System;

public static class Colors
{
    public static readonly Color TreatedWater = new Color("#198FC9");
    public static readonly Color RawWater = new Color("#538B46");
    public static readonly Color Pipe = new Color("#F9FAF8");
    public static readonly Color TerrainWater = new Color("#69B8CB");
    public static readonly Color Terrain = new Color("#E9DFCF");
    public static readonly Color Field = new Color("#D4D2B4");
    public static readonly Color Woodland = new Color("#BFC8A8");
    public static readonly Color Tree = new Color("#879D78");
    public static readonly Color Hill = new Color("#B5C09F");
    public static readonly Color HillShadow = new Color("#8A9975");
    public static readonly Color Urban = new Color("#D7D4E6");
    public static readonly Color Building = new Color("#B5B4CD");
    public static readonly Color Tree1 = new Color("#808080");
    public static readonly Color Tree2 = new Color("#879D78");
    public static readonly Color Tree3 = new Color("#A1B18F");
    //UI
    public static readonly Color UIText = new Color("#131B3A");
    public static readonly Color UIDark = new Color("#45505E");
    public static readonly Color UIMuted = new Color("#6C717F");
    public static readonly Color UIPanel = new Color("#ECEAEB");
    public static readonly Color UICard = new Color("#F3F1F0");
    public static readonly Color UIRecessed = new Color("#D4D3D5");
    public static readonly Color UIAccent = new Color("#5E85A5");
    public static readonly Color UIWhite = new Color("#FFFFFF");
    public static Color GetColor(PickColor p)
    {
        switch (p)
        {
            case PickColor.TreatedWater:
                return TreatedWater;
            case PickColor.RawWater:
                return RawWater;
            case PickColor.Pipe:
                return Pipe;
            case PickColor.TerrainWater:
                return TerrainWater;
            default:
                return Godot.Colors.Black;
        }
    }
    public enum PickColor
    {
        TreatedWater,
        RawWater,
        Pipe,
        TerrainWater,
        None,
    }
    public enum TerrainType
    {
        Field,
        Woodland,
        Hill,
        Urban,
        Lake,
        HillShade
    }           
    public enum UIColor
    {
        Text,
        Dark,
        Muted,
        Panel,
        Card,
        Recessed,
        Accent,
        White
    }
    public static Color GetTerrainColor(TerrainType type)
    {
        return type switch
        {
            TerrainType.Field => Field,
            TerrainType.Woodland => Woodland,
            TerrainType.Hill => Hill,
            TerrainType.Urban => Urban,
            TerrainType.Lake => TerrainWater,
            TerrainType.HillShade => HillShadow,

            _ => Godot.Colors.Black
        };
    }

    public static Color GetUIColor(UIColor type)
    {
        return type switch
        {
            UIColor.Text => UIText,
            UIColor.Dark => UIDark,
            UIColor.Muted => UIMuted,
            UIColor.Panel => UIPanel,
            UIColor.Card => UICard,
            UIColor.Recessed => UIRecessed,
            UIColor.Accent => UIAccent,
            UIColor.White => UIWhite,
            _ => Godot.Colors.Black
        };
    }
}
