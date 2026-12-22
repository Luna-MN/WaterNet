using Godot;
using System.Collections.Generic;

[Tool]
public partial class TerrainGen : Node2D
{
    [Export]
    public PackedScene TerrainAreaScene;
    [Export]
    public River River;
    [Export]
    public VegetationGenerator Vegetation;
    [Export]
    public int MapSeed = 12345;
    [Export]
    public Vector2 MapSize = new Vector2(1600, 1000);

    [Export]
    public float RiverWidth = 50f;

    [Export(PropertyHint.Range, "0,4,1")]
    public int SmoothingIterations = 2;

    [Export]
    public float SampleSize = 10f;

    [Export]
    public float ContourSimplification = 1.5f;
    
    [ExportToolButton("Generate Terrain")]
    public Callable GenerateButton =>
        Callable.From(GenerateTerrain);

    private RandomNumberGenerator rng = new();

    public override void _Ready()
    {
        GenerateTerrain();
    }

    public void GenerateTerrain()
    {
        // Remove the previous generated map.
        Node2D old = GetNodeOrNull<Node2D>("GeneratedTerrain");

        if (old != null)
        {
            RemoveChild(old);
            old.QueueFree();
        }

        rng.Seed = unchecked((ulong)MapSeed);

        Node2D terrain = new Node2D();
        terrain.Name = "GeneratedTerrain";
        terrain.ZIndex = -10;
        AddChild(terrain);

        GenerateGround(terrain);
        GenerateAreas(terrain);
        GenerateRiver(terrain);
        GenerateVegetation(terrain);
    }

    private void GenerateGround(Node2D parent)
    {
        Polygon2D ground = new Polygon2D();

        ground.Polygon = new Vector2[]
        {
            Vector2.Zero,
            new Vector2(MapSize.X, 0),
            MapSize,
            new Vector2(0, MapSize.Y)
        };

        ground.Color = Colors.Terrain;

        parent.AddChild(ground);
    }
    private void GenerateAreas(Node2D parent)
    {
        if (TerrainAreaScene == null)
            return;

        Vector2I resolution = new Vector2I(
            Mathf.Max(2, Mathf.CeilToInt(MapSize.X / SampleSize)),
            Mathf.Max(2, Mathf.CeilToInt(MapSize.Y / SampleSize))
        );

        float[,] terrain = GenerateNoiseMap(
            resolution,
            MapSeed,
            0.035f,
            1.5f
        );

        GenerateContourLayer(
            parent,
            terrain,
            resolution,
            0.05f,
            Colors.TerrainType.Woodland
        );
    }
    private float[,] GenerateNoiseMap(
        Vector2I resolution,
        int seed,
        float frequency,
        float stretch)
    {
        FastNoiseLite noise = new FastNoiseLite();

        noise.Seed = seed;
        noise.Frequency = frequency;
        noise.FractalOctaves = 3;
        noise.FractalGain = 0.4f;

        float[,] map = new float[
            resolution.X, resolution.Y
        ];

        for (int y = 0; y < resolution.Y; y++)
        {
            for (int x = 0; x < resolution.X; x++)
            {
                Vector2 sample = new Vector2(
                    x * MapSize.X / resolution.X,
                    y * MapSize.Y / resolution.Y
                ) / 10f;

                map[x, y] = noise.GetNoise2D(
                    sample.X / stretch,
                    sample.Y
                );
            }
        }

        return map;
    }
    private void GenerateContourLayer(
        Node2D parent,
        float[,] heightMap,
        Vector2I resolution,
        float threshold,
        Colors.TerrainType terrainType)
    {
        Bitmap mask = new Bitmap();

        mask.Create(resolution);

        // Mark every point above the elevation threshold.
        for (int y = 0; y < resolution.Y; y++)
        {
            for (int x = 0; x < resolution.X; x++)
            {
                bool active = heightMap[x, y] >= threshold;

                mask.SetBit(x, y, active);
            }
        }

        var polygons = mask.OpaqueToPolygons(
            new Rect2I(Vector2I.Zero, resolution),
            ContourSimplification
        );

        Vector2 worldScale = new Vector2(
            MapSize.X / resolution.X,
            MapSize.Y / resolution.Y
        );

        foreach (Vector2[] polygon in polygons)
        {
            if (polygon.Length < 3)
                continue;

            Vector2[] worldPoints =
                new Vector2[polygon.Length];

            for (int i = 0; i < polygon.Length; i++)
            {
                worldPoints[i] = new Vector2(
                    polygon[i].X * worldScale.X,
                    polygon[i].Y * worldScale.Y
                );
            }

            TerrainArea area =
                TerrainAreaScene.Instantiate<TerrainArea>();

            area.Type = terrainType;
            area.ContourPoints = worldPoints;
            area.SmoothingIterations = SmoothingIterations;

            area.AreaSeed = unchecked((int)rng.Randi());

            parent.AddChild(area);
        }
    }
    private void GenerateRiver(Node2D parent)
    {
        if (River == null)
            return;
        

        River.MapSize = MapSize;
        River.RiverWidth = RiverWidth;
        River.RiverSeed = MapSeed;
        
        River.GenerateRiver();
    }
    private void GenerateVegetation(Node2D parent)
    {
        if (Vegetation == null)
            return;

        Vegetation.Generate(
            parent,
            MapSize,
            MapSeed + 300,
            River
        );
    }
}