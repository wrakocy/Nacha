using Wrak.Nacha.Layouts;
using static Wrak.Nacha.UnitTests.Writing.FieldWriterTestSupport;

namespace Wrak.Nacha.UnitTests.Writing;

public class FieldWriter_Char
{
    [Theory]
    [InlineData('A', false)]
    [InlineData(' ', false)]
    [InlineData('~', false)]
    [InlineData('7', true)]
    [InlineData('0', true)]
    public void WritesThePrintableCharacter(char value, bool numeric)
    {
        var writer = Writer();
        var field = Field(4, 1, numeric ? FieldFormat.Numeric : FieldFormat.Alphanumeric);

        writer.Char(field, value);

        Assert.Equal(value.ToString(), Text(writer, field));
    }

    [Theory]
    [InlineData('\n', "U+000A")]
    [InlineData('é', "U+00E9")]
    [InlineData('\u007f', "U+007F")]
    public void ThrowsOnANonPrintableCharacter(char value, string codePoint)
    {
        var ex = Fails(() => Writer().Char(Field(4, 1), value));

        Assert.Contains(codePoint, ex.Message);
        Assert.DoesNotContain(value.ToString(), ex.Message, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData('A', "U+0041")]
    [InlineData(' ', "U+0020")]
    public void ThrowsOnANonDigitInANumericField(char value, string codePoint)
    {
        var ex = Fails(() => Writer().Char(Field(4, 1, FieldFormat.Numeric), value));

        Assert.Contains(codePoint, ex.Message);
        Assert.Contains("not a digit", ex.Message);
        Assert.DoesNotContain($"'{value}'", ex.Message, StringComparison.Ordinal);
    }
}
