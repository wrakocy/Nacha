using Wrak.Nacha.Layouts;
using static Wrak.Nacha.UnitTests.Writing.FieldWriterTestSupport;

namespace Wrak.Nacha.UnitTests.Writing;

public class FieldWriter_OptionalTime
{
    [Theory]
    [InlineData(0, 0, "0000")]
    [InlineData(9, 5, "0905")]
    [InlineData(23, 59, "2359")]
    public void WritesHhMm(int hours, int minutes, string expected)
    {
        var writer = Writer();
        var field = Field(4, 4, FieldFormat.Time);

        writer.OptionalTime(field, new TimeSpan(hours, minutes, 0));

        Assert.Equal(expected, Text(writer, field));
    }

    [Fact]
    public void WritesBlanksForNull()
    {
        var writer = Writer();
        var field = Field(4, 4, FieldFormat.Time);

        writer.OptionalTime(field, null);

        Assert.Equal("    ", Text(writer, field));
    }

    [Fact]
    public void ThrowsOnTwentyFourHours()
    {
        var ex = Fails(() => Writer().OptionalTime(Field(4, 4, FieldFormat.Time), TimeSpan.FromHours(24)));

        Assert.Contains("under 24:00", ex.Message);
        Assert.DoesNotContain("1.00:00:00", ex.Message);
    }

    [Fact]
    public void ThrowsOnANegativeTime()
    {
        var ex = Fails(() => Writer().OptionalTime(Field(4, 4, FieldFormat.Time), TimeSpan.FromMinutes(-1)));

        Assert.DoesNotContain("-00:01", ex.Message);
    }

    [Theory]
    [InlineData(TimeSpan.TicksPerSecond)]
    [InlineData(1)]
    public void ThrowsOnSecondsOrFractions(long extraTicks)
    {
        var time = TimeSpan.FromTicks(TimeSpan.TicksPerHour + extraTicks);

        var ex = Fails(() => Writer().OptionalTime(Field(4, 4, FieldFormat.Time), time));

        Assert.Contains("seconds", ex.Message);
        Assert.DoesNotContain("01:00", ex.Message);
    }
}
