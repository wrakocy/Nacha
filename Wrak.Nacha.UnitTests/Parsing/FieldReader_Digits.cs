using static Wrak.Nacha.UnitTests.Parsing.FieldReaderTestSupport;

namespace Wrak.Nacha.UnitTests.Parsing;

public class FieldReader_Digits
{
    [Fact]
    public void KeepsLeadingZeros()
    {
        Assert.Equal("00000012", Reader(4, "00000012").Digits(Field(4, 8)));
    }

    [Theory]
    [InlineData("12A45678")]
    [InlineData("1234 678")]
    [InlineData("        ")]
    [InlineData("-1234567")]
    public void ThrowsWhenNotAllDigits(string text)
    {
        var ex = Fails(() => Reader(4, text).Digits(Field(4, 8)));
        Assert.Equal(7, ex.LineNumber);
        Assert.Equal(4, ex.Position);
        Assert.Contains("position 4", ex.Message);
    }

    [Fact]
    public void NamesTheBadCharacterWithoutEchoingTheValue()
    {
        var ex = Fails(() => Reader(4, "12A45678").Digits(Field(4, 8)));

        Assert.Contains("U+0041 at position 6", ex.Message);
        Assert.DoesNotContain("12A45678", ex.Message);
    }

    [Fact]
    public void ThrowsOnAnEmptyField()
    {
        var ex = Fails(() => Reader(4, "12345678").Digits(Field(4, 0)));

        Assert.Equal(4, ex.Position);
    }

    [Fact]
    public void RejectsNonAsciiDigits()
    {
        // Arabic-Indic digits are digits to char.IsDigit but not NACHA numeric.
        Fails(() => Reader(4, "١٢٣٤٥٦٧٨").Digits(Field(4, 8)));
    }
}
