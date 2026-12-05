using static Wrak.Nacha.UnitTests.Parsing.FieldReaderTestSupport;

namespace Wrak.Nacha.UnitTests.Parsing;

public class FieldReader_Amount
{
    [Theory]
    [InlineData("000000004217", "42.17")]
    [InlineData("000000000000", "0")]
    [InlineData("000000000005", "0.05")]
    [InlineData("000002637770", "26377.70")]
    public void ConvertsCentsToDollars(string text, string expected)
    {
        Assert.Equal(decimal.Parse(expected, System.Globalization.CultureInfo.InvariantCulture), Reader(21, text).Amount(Field(21, 12)));
    }

    [Fact]
    public void ThrowsOnNonDigits()
    {
        Fails(() => Reader(21, "0000000002.2").Amount(Field(21, 12)));
    }
}
