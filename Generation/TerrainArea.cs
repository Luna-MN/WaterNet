using Godot;
using System.Collections.Generic;

[Tool]
public partial class TerrainArea : Node2D
{
    [Export]
    public Shader WoodlandShader;

    [Export]
    public Colors.TerrainType Type = Colors.TerrainType.Field;

    [Export]
    public int AreaSeed = 12345;

    [Export]
    public Vector2 Radius = new Vector2(200, 150);

    [Export]
    public int PolygonDetail = 24;

    [Export(PropertyHint.Range, "0,4,1")]
    public int SmoothingIterations = 2;

    [Export(PropertyHint.Range, "0,1,0.05")]
    public float TerrainIrregularity = 0.85f;
    
    [Export(PropertyHint.Range, "0,100,1")]
    public float CornerRadius = 30f;


    [Export(PropertyHint.Range, "0,1,0.01")]
    public float ShadingChance = 0.5f;

    [Export]
    public Color WoodlandDarkColor = Colors.HillShadow;
    [ExportToolButton("Generate Shape")]
    public Callable GenerateButton =>
        Callable.From(GenerateShape);

    private RandomNumberGenerator rng = new();
    public Vector2[] ContourPoints = null;
    private Polygon2D shape;

    public override void _Ready()
    {
        GenerateShape();
    }

    public void GenerateShape()
    {
        rng.Seed = unchecked((ulong)AreaSeed);

        shape = GetNode<Polygon2D>("Shape");

        Polygon2D shading = GetNodeOrNull<Polygon2D>("Shading");

        if (shading != null)
            shading.Visible = false;

        if (ContourPoints != null)
        {
            shape.Polygon = RoundCorners(
                ContourPoints,
                CornerRadius
            );
        }
        else
        {
            shape.Polygon = GeneratePoints();
        }

        shape.Color = Colors.GetTerrainColor(Type);
        shape.Antialiased = true;

        GenerateWoodlandShading();
    }

    private Vector2[] GeneratePoints()
    {
        int detail = Mathf.Max(12, PolygonDetail);

        Vector2[] points = new Vector2[detail];

        float phase1 = rng.RandfRange(0, Mathf.Tau);
        float phase2 = rng.RandfRange(0, Mathf.Tau);
        float phase3 = rng.RandfRange(0, Mathf.Tau);

        for (int i = 0; i < detail; i++)
        {
            float angle = Mathf.Tau * i / detail;

            float shape = 0.62f
                + Mathf.Cos(angle * 2 + phase1) * 0.12f
                + Mathf.Cos(angle * 3 + phase2) * 0.20f
                + Mathf.Cos(angle * 5 + phase3) * 0.06f;

            float variation = Mathf.Lerp(
                1.0f,
                shape,
                TerrainIrregularity
            );

            points[i] = new Vector2(
                Mathf.Cos(angle) * Radius.X * variation,
                Mathf.Sin(angle) * Radius.Y * variation
            );
        }

        return SmoothPolygon(
            points,
            SmoothingIterations
        );
    }

    private Vector2[] SmoothPolygon(
        Vector2[] points,
        int iterations)
    {
        List<Vector2> result = new(points);

        for (int i = 0; i < iterations; i++)
        {
            List<Vector2> smoothed = new();

            for (int j = 0; j < result.Count; j++)
            {
                Vector2 current = result[j];
                Vector2 next = result[(j + 1) % result.Count];

                smoothed.Add(current.Lerp(next, 0.25f));
                smoothed.Add(current.Lerp(next, 0.75f));
            }

            result = smoothed;
        }

        return result.ToArray();
    }
    private Vector2[] RoundCorners(
        Vector2[] points,
        float radius,
        int resolution = 12)
    {
        List<Vector2> rounded = new();

        if (points.Length < 3 || radius <= 0)
            return points;

        for (int i = 0; i < points.Length; i++)
        {
            Vector2 previous =
                points[(i - 1 + points.Length) % points.Length];

            Vector2 current = points[i];

            Vector2 next =
                points[(i + 1) % points.Length];

            float distance = Mathf.Min(
                radius,
                Mathf.Min(
                    current.DistanceTo(previous) * 0.45f,
                    current.DistanceTo(next) * 0.45f
                )
            );

            Vector2 start = current +
                            (previous - current).Normalized() * distance;

            Vector2 end = current +
                          (next - current).Normalized() * distance;

            for (int j = 0; j <= resolution; j++)
            {
                float t = j / (float)resolution;

                Vector2 point = start.Lerp(current, t)
                    .Lerp(current.Lerp(end, t), t);

                rounded.Add(point);
            }
        }

        return rounded.ToArray();
    }
    private void GenerateWoodlandShading()
    {
        shape.Material = null;

        if (Type != Colors.TerrainType.Woodland)
            return;

        if (WoodlandShader == null)
            return;

        RandomNumberGenerator shadeRng = new();
        shadeRng.Seed = unchecked((ulong)AreaSeed);

        // Not every woodland area needs shading.
        if (shadeRng.Randf() > ShadingChance)
            return;

        Vector2[] points = shape.Polygon;

        if (points.Length < 3)
            return;

        float minY = float.MaxValue;
        float maxY = float.MinValue;

        foreach (Vector2 point in points)
        {
            minY = Mathf.Min(minY, point.Y);
            maxY = Mathf.Max(maxY, point.Y);
        }

        float strength = shadeRng.RandfRange(0.3f, 0.7f);
        float coverage = shadeRng.RandfRange(0.4f, 0.7f);

        ShaderMaterial material = new()
        {
            Shader = WoodlandShader
        };

        material.SetShaderParameter("top_y", minY);
        material.SetShaderParameter("bottom_y", maxY);
        material.SetShaderParameter("strength", strength);
        material.SetShaderParameter("coverage", coverage);
        material.SetShaderParameter("dark_color", WoodlandDarkColor);

        shape.Material = material;
    }
}