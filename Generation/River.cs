using Godot;

[Tool]
public partial class River : Line2D
{
    [Export]
    public int RiverSeed = 12345;

    [Export]
    public Vector2 MapSize = new Vector2(1600, 1000);

    [Export]
    public float RiverWidth = 60f;

    [ExportToolButton("Generate River")]
    public Callable GenerateButton =>
        Callable.From(GenerateRiver);

    private RandomNumberGenerator rng = new();

    public override void _Ready()
    {
        Points = [];
        GenerateRiver();
    }

    public void GenerateRiver()
    {
        rng.Seed = unchecked((ulong)RiverSeed);

        Width = RiverWidth;
        DefaultColor = Colors.TerrainWater;

        Antialiased = true;
        JointMode = LineJointMode.Round;
        RoundPrecision = 32;

        Vector2[] anchors =
        {
            new Vector2(0.00f, 0.25f),
            new Vector2(0.18f, 0.36f),
            new Vector2(0.23f, 0.64f),
            new Vector2(0.42f, 0.68f),
            new Vector2(0.57f, 0.52f),
            new Vector2(0.65f, 0.28f),
            new Vector2(0.81f, 0.19f),
            new Vector2(0.83f, 0.00f)
        };

        // Randomise the internal control points.
        for (int i = 1; i < anchors.Length - 1; i++)
        {
            anchors[i] += new Vector2(
                rng.RandfRange(-0.08f, 0.08f),
                rng.RandfRange(-0.06f, 0.06f)
            );
        }

        // Convert into world coordinates.
        for (int i = 0; i < anchors.Length; i++)
        {
            anchors[i] *= MapSize;
        }

        Curve2D curve = new Curve2D();

        curve.BakeInterval = 2f;

        for (int i = 0; i < anchors.Length; i++)
        {
            Vector2 tangent;

            if (i == 0)
            {
                tangent = Vector2.Right *
                    MapSize.X * 0.07f;
            }
            else if (i == anchors.Length - 1)
            {
                tangent = Vector2.Up *
                    MapSize.Y * 0.10f;
            }
            else
            {
                tangent =
                    (anchors[i + 1] - anchors[i - 1])
                    / 6f;
            }

            curve.AddPoint(
                anchors[i],
                -tangent,
                tangent
            );
        }

        Vector2[] points = curve.GetBakedPoints();

        bool flipX = rng.RandiRange(0, 1) == 1;
        bool flipY = rng.RandiRange(0, 1) == 1;

        for (int i = 0; i < points.Length; i++)
        {
            if (flipX)
                points[i].X = MapSize.X - points[i].X;

            if (flipY)
                points[i].Y = MapSize.Y - points[i].Y;
        }

        Points = points;
    }
}