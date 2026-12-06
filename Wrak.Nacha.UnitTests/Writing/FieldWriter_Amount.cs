using System.Globalization;
using Wrak.Nacha.Layouts;
using static Wrak.Nacha.UnitTests.Writing.FieldWriterTestSupport;

namespace Wrak.Nacha.UnitTests.Writing;

public class FieldWriter_Amount
{
    [Theory]
    [InlineData("0", "0000000000")]
    [InlineData("0.01", "0000000001")]
    [InlineData("12.50", "0000001250")]
    [InlineData("12.5", "0000001250")]
    [InlineData("99999999.99", "9999999999")]
    public void WritesWholeCentsZeroFilled(string amount, string expected)
    {
        var writer = Writer();
        var field = Field(4, 10, FieldFormat.Amount);

        writer.Amount(field, decimal.Parse(amount, CultureInfo.InvariantCulture));

        Assert.Equal(expected, Text(writer, field));
    }

    [Theory]
    [InlineData("-0.01")]
    [InlineData("100000000.00")]
    public void ThrowsWhenNegativeOrTooLarge(string amount)
    {
        var ex = Fails(() => Writer().Amount(Field(4, 10, FieldFormat.Amount), decimal.Parse(amount, CultureInfo.InvariantCulture)));

        Assert.Contains("10 digit", ex.Message);
        Assert.DoesNotContain(amount, ex.Message);
    }

    [Theory]
    [InlineData("1.005")]
    [InlineData("0.001")]
    public void ThrowsOnAFractionOfACent(string amount)
    {
        var ex = Fails(() => Writer().Amount(Field(4, 10, FieldFormat.Amount), decimal.Parse(amount, CultureInfo.InvariantCulture)));

        Assert.Contains("fraction of a cent", ex.Message);
        Assert.DoesNotContain(amount, ex.Message);
    }

    [Fact]
    public void ThrowsWhenTheCentsOverflowTheField()
    {
        var ex = Fails(() => Writer().Amount(Field(4, 12, FieldFormat.Amount), 10_000_000_000.00m));

        Assert.DoesNotContain("10000000000", ex.Message);
    }

    [Fact]
    public void ThrowsInsteadOfOverflowingOnTheExtremes()
    {
        var max = Fails(() => Writer().Amount(Field(4, 10, FieldFormat.Amount), decimal.MaxValue));
        var min = Fails(() => Writer().Amount(Field(4, 10, FieldFormat.Amount), decimal.MinValue));

        Assert.Contains("10 digit", max.Message);
        Assert.Contains("10 digit", min.Message);
        Assert.DoesNotContain("79228162514264337593543950335", max.Message);
    }
}
