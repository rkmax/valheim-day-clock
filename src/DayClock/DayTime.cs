using System;

namespace DayClock;

/// <summary>
///     The game's day cycle from the server time, as <c>EnvMan</c> computes it: a day of <c>dayLength</c>
///     seconds whose raw fraction 0.15..0.85 is daylight (rescaled to 0.25..0.75, 06:00..18:00) and the rest
///     night. Day N starts at raw fraction 0, which the clock shows as 00:00.
/// </summary>
public readonly struct DayTime
{
    // Raw day fractions where EnvMan.IsDay() turns true and false again.
    public const double Dawn = 0.15;
    public const double Dusk = 0.85;

    public int Day { get; }
    public bool IsNight { get; }

    /// <summary>Minutes since 00:00 on the in-game clock, 0..1439.</summary>
    public int ClockMinutes { get; }

    /// <summary>Real seconds until the next dawn (at night) or dusk (by day).</summary>
    public double SecondsToChange { get; }

    private DayTime(int day, bool isNight, int clockMinutes, double secondsToChange)
    {
        Day = day;
        IsNight = isNight;
        ClockMinutes = clockMinutes;
        SecondsToChange = secondsToChange;
    }

    public static DayTime At(double timeSeconds, long dayLength)
    {
        var day = (int)(timeSeconds / dayLength);
        var raw = timeSeconds % dayLength / dayLength;
        var isNight = raw < Dawn || raw >= Dusk;
        var next = raw < Dawn ? Dawn : raw < Dusk ? Dusk : 1 + Dawn;
        var clock = (int)(Rescale(raw) * 24 * 60) % (24 * 60);
        return new DayTime(day, isNight, clock, (next - raw) * dayLength);
    }

    /// <summary>EnvMan.RescaleDayFraction: stretches daylight to half the clock.</summary>
    private static double Rescale(double raw)
    {
        if (raw >= Dawn && raw <= Dusk) return 0.25 + (raw - Dawn) / (Dusk - Dawn) * 0.5;
        if (raw < Dawn) return raw / Dawn * 0.25;
        return 0.75 + (raw - Dusk) / (1 - Dusk) * 0.25;
    }

    public string Clock => $"{ClockMinutes / 60:00}:{ClockMinutes % 60:00}";

    /// <summary>"4:32", or "1:04:32" past an hour.</summary>
    public static string Duration(double seconds)
    {
        var total = (int)Math.Ceiling(Math.Max(0, seconds));
        var span = TimeSpan.FromSeconds(total);
        return span.TotalHours >= 1
            ? $"{(int)span.TotalHours}:{span.Minutes:00}:{span.Seconds:00}"
            : $"{span.Minutes}:{span.Seconds:00}";
    }
}
