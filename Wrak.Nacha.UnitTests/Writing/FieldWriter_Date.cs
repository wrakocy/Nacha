using Wrak.Nacha.Layouts;
using static Wrak.Nacha.UnitTests.Writing.FieldWriterTestSupport;

namespace Wrak.Nacha.UnitTests.Writing;

public class FieldWriter_Date
{
    [Theory]
    [InlineData(2000, 1, 1, "000101")]
    [InlineData(2026, 12, 6, "261206")]
    [InlineData(2099, 12, 31, "991231")]
    public void WritesYyMmDd(int year, int month, int day, string expected)
    {
        var writer = Writer();
        var field = Field(4, 6, FieldFormat.Date);

        writer.Date(field, new DateTime(year, month, day));

        Assert.Equal(expected, Text(writer, field));
    }

    [Theory]
    [InlineData(1999)]
    [InlineData(2100)]
    public void ThrowsOutsideTheSupportedYears(int year)
    {
        var ex = Fails(() => Writer().Date(Field(4, 6, FieldFormat.Date), new DateTime(year, 1, 1)));

        Assert.Contains("2000 and 2099", ex.Message);
        Assert.DoesNotContain(year.ToString(), ex.Message);
    }

    [Fact]
    public void ThrowsOnATimeOfDay()
    {
        var ex = Fails(() => Writer().Date(Field(4, 6, FieldFormat.Date), new DateTime(2026, 12, 6, 13, 30, 0)));

        Assert.Contains("time of day", ex.Message);
        Assert.DoesNotContain("13:30", ex.Message);
    }

    [Fact]
    public void ThrowsWhenTheFieldIsShorterThanTheFormat()
    {
        Assert.Throws<InvalidOperationException>(() => Writer().Date(Field(4, 4, FieldFormat.Date), new DateTime(2026, 12, 6)));
    }
}
