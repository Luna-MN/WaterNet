using Godot;
using System;

public partial class GameClock : Node
{
    // how many seconds per game day
    [Export]
    public double RealSecondsPerGameDay = 30;

    // in game minutes per tick
    [Export]
    public double TickMinutes = 5;
    
    // game speed
    [Export]
    public double Speed = 1;
    
    // if the clock is paused
    public bool IsPaused { get; private set; }

    // simulated game seconds
    public double ElapsedGameSeconds { get; private set; }
    
    // how many seconds per game day
    public const double SecondsPerDay = 86400;

    // game seconds since the game started
    private double accumulatedSeconds;

    // event that happens when the game clock ticks
    public event Action<double> OnTick;
    // event that happens when a new game day starts
    public event Action<int> OnNewDay;

    // The current in game day
    public int Day =>
        (int)(ElapsedGameSeconds / SecondsPerDay) + 1;

    // The current hour of the in game day
    public int Hour =>
        (int)(ElapsedGameSeconds / 3600) % 24;
    
    // The current minute of the in game day
    public int Minute =>
        (int)(ElapsedGameSeconds / 60) % 60;
    // 24 hour formatted time
    public string FormattedTime24 =>
        $"Day {Day} | {Hour:00}:{Minute:00}";
    // 12 hour formatted time
    public string FormatterTime12 =>
        $"Day {Day} | {Hour % 12:00}:{Minute:00} {(Hour < 12 ? "AM" : "PM")}";
    // how many ticks per second
    public double TicksPerSecond =>
        IsPaused ? 0 :
            (SecondsPerDay / RealSecondsPerGameDay)
            / (TickMinutes * 60)
            * Speed;
    public override void _Process(double delta)
    {
        if (IsPaused || Speed <= 0)
            return;

        if (RealSecondsPerGameDay <= 0 || TickMinutes <= 0)
            return;

        double timeMultiplier =
            SecondsPerDay / RealSecondsPerGameDay;

        accumulatedSeconds +=
            delta * timeMultiplier * Speed;

        double tickSeconds = TickMinutes * 60;

        while (accumulatedSeconds >= tickSeconds)
        {
            accumulatedSeconds -= tickSeconds;

            AdvanceTick(tickSeconds);
        }
    }

    private void AdvanceTick(double tickSeconds)
    {
        int previousDay = Day;

        ElapsedGameSeconds += tickSeconds;

        OnTick?.Invoke(tickSeconds);

        if (Day != previousDay)
            OnNewDay?.Invoke(Day);
    }

    public void SetSpeed(double speed)
    {
        Speed = Math.Max(0, speed);
    }

    public void Pause()
    {
        IsPaused = true;
    }

    public void Resume()
    {
        IsPaused = false;
    }

    public void TogglePause()
    {
        IsPaused = !IsPaused;
    }

    public void ResetClock()
    {
        ElapsedGameSeconds = 0;
        accumulatedSeconds = 0;
    }
}