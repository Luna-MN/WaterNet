using Godot;
using System;

public partial class GameClock : Node
{
    /// <summary>The number of real seconds in a game day at normal speed.</summary>
    [Export]
    public double RealSecondsPerGameDay = 30;

    /// <summary>The number of game minutes per tick.</summary>
    [Export]
    public double TickMinutes = 5;
    
    /// <summary>The clock speed multiplier, where 1 is normal speed.</summary>
    [Export]
    public double Speed = 1;
    
    /// <summary>Gets whether the clock is paused.</summary>
    public bool IsPaused { get; private set; }

    /// <summary>Gets the total game seconds elapsed through completed ticks.</summary>
    public double ElapsedGameSeconds { get; private set; }
    
    /// <summary>The number of game seconds in a day.</summary>
    public const double SecondsPerDay = 86400;

    /// <summary>Game seconds accumulated toward the next tick.</summary>
    private double accumulatedSeconds;

    /// <summary>Raised on each tick with the number of game seconds advanced.</summary>
    public event Action<double> OnTick;
    /// <summary>Raised when the day changes, passing the new day number.</summary>
    public event Action<int> OnNewDay;

    /// <summary>Gets the current game day, starting at 1.</summary>
    public int Day =>
        (int)(ElapsedGameSeconds / SecondsPerDay) + 1;

    /// <summary>Gets the current game hour, from 0 to 23.</summary>
    public int Hour =>
        (int)(ElapsedGameSeconds / 3600) % 24;
    
    /// <summary>Gets the minute of the current game hour, from 0 to 59.</summary>
    public int Minute =>
        (int)(ElapsedGameSeconds / 60) % 60;
    /// <summary>Gets the game day and time in 24-hour format.</summary>
    public string FormattedTime24 =>
        $"Day {Day} | {Hour:00}:{Minute:00}";
    /// <summary>Gets the game day and time with an AM or PM indicator.</summary>
    public string FormatterTime12 =>
        $"Day {Day} | {Hour % 12:00}:{Minute:00} {(Hour < 12 ? "AM" : "PM")}";
    /// <summary>Gets the number of ticks per real second at the current speed, or zero when paused.</summary>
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