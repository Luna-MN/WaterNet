using Godot;
using System.Collections.Generic;

[Tool]
public partial class VegetationGenerator : Node2D
{
    [Export]
    public PackedScene TreeScene;

    [Export]
    public int ClusterCount = 18;

    [Export]
    public int MinTrees = 3;

    [Export]
    public int MaxTrees = 8;

    [Export]
    public float ClusterRadius = 55f;

    [Export]
    public float MinTreeSpacing = 18f;

    [Export]
    public float RiverBuffer = 15f;

    private RandomNumberGenerator rng = new();

    private List<Polygon2D> woodland = new();

    private List<Vector2> treePositions = new();

    private River river;

    private Vector2[] riverPoints;

    public void Generate(
        Node2D terrainRoot,
        Vector2 mapSize,
        int seed,
        River riverNode)
    {
        if (TreeScene == null)
            return;

        ClearTrees();

        rng.Seed = unchecked((ulong)seed);

        woodland.Clear();
        treePositions.Clear();

        // Use the supplied river reference.
        river = riverNode;
        riverPoints = river != null ? river.Points : null;

        // Find woodland areas.
        foreach (Node child in terrainRoot.GetChildren())
        {
            if (child is TerrainArea area &&
                area.Type == Colors.TerrainType.Woodland)
            {
                woodland.Add(
                    area.GetNode<Polygon2D>("Shape")
                );
            }
        }

        // Generate tree clusters.
        for (int cluster = 0; cluster < ClusterCount; cluster++)
        {
            for (int attempt = 0; attempt < 100; attempt++)
            {
                Vector2 centre = new Vector2(
                    rng.RandfRange(0, mapSize.X),
                    rng.RandfRange(0, mapSize.Y)
                );

                Vector2 worldPosition =
                    terrainRoot.ToGlobal(centre);

                if (!IsValidPosition(worldPosition))
                    continue;

                GenerateCluster(
                    terrainRoot,
                    centre,
                    mapSize
                );

                break;
            }
        }
    }
    private void ClearTrees()
    {
        foreach (Node child in GetChildren())
        {
            RemoveChild(child);
            child.QueueFree();
        }
    }
    private void GenerateCluster(
        Node2D terrainRoot,
        Vector2 centre,
        Vector2 mapSize)
    {
        int count = rng.RandiRange(MinTrees, MaxTrees);

        int created = 0;

        for (int i = 0; i < count * 10; i++)
        {
            if (created >= count)
                break;

            float angle = rng.RandfRange(0, Mathf.Tau);

            float distance =
                Mathf.Sqrt(rng.Randf()) * ClusterRadius;

            Vector2 offset = new Vector2(
                Mathf.Cos(angle),
                Mathf.Sin(angle)
            ) * distance;

            Vector2 position = centre + offset;

            if (!new Rect2(Vector2.Zero, mapSize)
                .HasPoint(position))
            {
                continue;
            }

            Vector2 worldPosition =
                terrainRoot.ToGlobal(position);

            if (!IsValidPosition(worldPosition))
                continue;

            Node2D tree = TreeScene.Instantiate<Node2D>();

            tree.Position = ToLocal(worldPosition);

            float scale = rng.RandfRange(0.75f, 1.25f);

            tree.Scale = new Vector2(scale, scale);

            tree.Modulate = Colors.Tree1.Lerp(
                Colors.Tree2,
                rng.Randf()
            );

            AddChild(tree);

            treePositions.Add(worldPosition);

            created++;
        }
    }

    private bool IsValidPosition(Vector2 worldPosition)
    {
        bool insideWoodland = false;

        foreach (Polygon2D polygon in woodland)
        {
            Vector2 localPosition =
                polygon.ToLocal(worldPosition);

            if (Geometry2D.IsPointInPolygon(
                localPosition,
                polygon.Polygon))
            {
                insideWoodland = true;
                break;
            }
        }

        if (!insideWoodland)
            return false;

        // Prevent trees overlapping the river.
        if (river != null && riverPoints != null)
        {
            Vector2 localPosition =
                river.ToLocal(worldPosition);

            for (int i = 0; i < riverPoints.Length - 1; i++)
            {
                Vector2 closest =
                    Geometry2D.GetClosestPointToSegment(
                        localPosition,
                        riverPoints[i],
                        riverPoints[i + 1]
                    );

                if (localPosition.DistanceTo(closest) <
                    river.Width / 2f + RiverBuffer)
                {
                    return false;
                }
            }
        }

        // Prevent trees overlapping each other.
        foreach (Vector2 other in treePositions)
        {
            if (worldPosition.DistanceTo(other) <
                MinTreeSpacing)
            {
                return false;
            }
        }

        return true;
    }
}