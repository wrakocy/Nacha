using static Wrak.Nacha.UnitTests.Parsing.FieldReaderTestSupport;

namespace Wrak.Nacha.UnitTests.Parsing;

public class FieldReader_OptionalTime
{
    [Theory]
    [InlineData("0910", 9, 10)]
    [InlineData("1707", 17, 7)]
    [InlineData("0000", 0, 0)]
    [InlineData("2359", 23, 59)]
    public void ParsesHhmm(string text, int hours, int minutes)
    {
        Assert.Equal(new TimeSpan(hours, minutes, 0), Reader(30, text).OptionalTime(Field(30, 4)));
    }

    [Fact]
    public void BlankIsNull()
    {
        Assert.Null(Reader(30, "    ").OptionalTime(Field(30, 4)));
    }

    [Theory]
    [InlineData("2400")]
    [InlineData("1260")]
    [InlineData("12AB")]
    [InlineData("12  ")]
    public void ThrowsWhenInvalid(string text)
    {
        var ex = Fails(() => Reader(30, text).OptionalTime(Field(30, 4)));
        Assert.Equal(30, ex.Position);
    }

    [Fact]
    public void DoesNotEchoTheValue()
    {
        var ex = Fails(() => Reader(30, "2400").OptionalTime(Field(30, 4)));

        Assert.Contains("HHMM", ex.Message);
        Assert.DoesNotContain("2400", ex.Message);
    }
}
