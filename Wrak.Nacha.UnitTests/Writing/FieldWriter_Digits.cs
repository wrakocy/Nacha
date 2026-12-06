using Wrak.Nacha.Layouts;
using static Wrak.Nacha.UnitTests.Writing.FieldWriterTestSupport;

namespace Wrak.Nacha.UnitTests.Writing;

public class FieldWriter_Digits
{
    [Theory]
    [InlineData("12345678", "12345678")]
    [InlineData("00000012", "00000012")]
    public void WritesTheDigitsAsGiven(string value, string expected)
    {
        var writer = Writer();
        var field = Field(4, 8, FieldFormat.Numeric);

        writer.Digits(field, value);

        Assert.Equal(expected, Text(writer, field));
    }

    [Theory]
    [InlineData("1234567")]
    [InlineData("123456789")]
    [InlineData("")]
    public void ThrowsWhenTheLengthIsNotExact(string value)
    {
        var ex = Fails(() => Writer().Digits(Field(4, 8, FieldFormat.Numeric), value));

        Assert.Contains("exactly 8", ex.Message);
        if (value.Length > 0)
        {
            Assert.DoesNotContain(value, ex.Message);
        }
    }

    [Theory]
    [InlineData("1234567A", "U+0041")]
    [InlineData("1234 678", "U+0020")]
    [InlineData("-1234567", "U+002D")]
    [InlineData("1234567٣", "U+0663")]
    public void ThrowsOnANonDigit(string value, string codePoint)
    {
        var ex = Fails(() => Writer().Digits(Field(4, 8, FieldFormat.Numeric), value));

        Assert.Contains(codePoint, ex.Message);
        Assert.DoesNotContain(value, ex.Message);
    }

    [Fact]
    public void ThrowsOnNull()
    {
        Assert.Throws<ArgumentNullException>(() => Writer().Digits(Field(4, 8, FieldFormat.Numeric), null!));
    }
}
