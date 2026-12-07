using DayClock;
using Xunit;

public class DayTimeTests
{
    private const long Length = 1800;

    [Fact]
    public void Daylight_runs_from_six_to_eighteen_and_counts_down_to_night()
    {
        var dawn = DayTime.At(312 * Length + 0.15 * Length, Length);
        Assert.Equal(312, dawn.Day);
        Assert.False(dawn.IsNight);
        Assert.Equal("06:00", dawn.Clock);
        Assert.Equal(0.70 * Length, dawn.SecondsToChange, 3);

        var noon = DayTime.At(312 * Length + 0.5 * Length, Length);
        Assert.Equal("12:00", noon.Clock);
    }

    [Fact]
    public void Night_counts_down_to_the_next_morning_across_midnight()
    {
        var evening = DayTime.At(312 * Length + 0.90 * Length, Length);
        Assert.True(evening.IsNight);
        Assert.Equal(0.25 * Length, evening.SecondsToChange, 3);

        var afterMidnight = DayTime.At(313 * Length + 0.05 * Length, Length);
        Assert.True(afterMidnight.IsNight);
        Assert.Equal(313, afterMidnight.Day);
        Assert.Equal(0.10 * Length, afterMidnight.SecondsToChange, 3);
    }

    [Theory]
    [InlineData(272.2, "4:33")]
    [InlineData(59.0, "0:59")]
    [InlineData(3725.0, "1:02:05")]
    public void Duration_reads_like_a_timer(double seconds, string expected) =>
        Assert.Equal(expected, DayTime.Duration(seconds));
}
