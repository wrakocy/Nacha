using System.Globalization;
using static Wrak.Nacha.UnitTests.Parsing.FieldReaderTestSupport;

namespace Wrak.Nacha.UnitTests.Parsing;

public class FieldReader_Date
{
    [Theory]
    [InlineData("120217", 2012, 2, 17)]
    [InlineData("240229", 2024, 2, 29)]
    [InlineData("991231", 2099, 12, 31)]
    [InlineData("000101", 2000, 1, 1)]
    public void UsesYear2000PlusYy(string text, int year, int month, int day)
    {
        var date = Reader(24, text).Date(Field(24, 6));
        Assert.Equal(new DateTime(year, month, day), date);
        Assert.Equal(DateTimeKind.Unspecified, date.Kind);
    }

    [Theory]
    [InlineData("1202AB")]
    [InlineData("      ")]
    [InlineData("121301")]
    [InlineData("120200")]
    [InlineData("230229")]
    [InlineData("120232")]
    public void ThrowsWhenNotAValidYymmdd(string text)
    {
        var ex = Fails(() => Reader(24, text).Date(Field(24, 6)));
        Assert.Equal(24, ex.Position);
    }

    [Fact]
    public void DoesNotEchoTheValue()
    {
        var ex = Fails(() => Reader(24, "121301").Date(Field(24, 6)));

        Assert.Contains("YYMMDD", ex.Message);
        Assert.DoesNotContain("121301", ex.Message);
    }

    [Fact]
    public void IgnoresTheCurrentCulture()
    {
        var original = CultureInfo.CurrentCulture;
        try
        {
            CultureInfo.CurrentCulture = new CultureInfo("ar-SA");
            Assert.Equal(new DateTime(2012, 2, 17), Reader(24, "120217").Date(Field(24, 6)));
        }
        finally
        {
            CultureInfo.CurrentCulture = original;
        }
    }
}
