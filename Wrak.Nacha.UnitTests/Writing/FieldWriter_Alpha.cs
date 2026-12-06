using Wrak.Nacha.Layouts;
using Wrak.Nacha.Writing;
using static Wrak.Nacha.UnitTests.Writing.FieldWriterTestSupport;

namespace Wrak.Nacha.UnitTests.Writing;

public class FieldWriter_Alpha
{
    [Theory]
    [InlineData("ABC", "ABC       ")]
    [InlineData("", "          ")]
    [InlineData("0123456789", "0123456789")]
    [InlineData("a b~!", "a b~!     ")]
    public void PadsOnTheRightWhenLeftJustified(string value, string expected)
    {
        var writer = Writer();
        var field = Field(4, 10);

        writer.Alpha(field, value);

        Assert.Equal(expected, Text(writer, field));
    }

    [Theory]
    [InlineData("123456789", " 123456789")]
    [InlineData("1234567890", "1234567890")]
    [InlineData("", "          ")]
    public void PadsOnTheLeftWhenRightJustified(string value, string expected)
    {
        var writer = Writer();
        var field = Field(4, 10, justification: FieldJustification.Right);

        writer.Alpha(field, value);

        Assert.Equal(expected, Text(writer, field));
    }

    [Fact]
    public void LeavesTheRestOfTheLineAlone()
    {
        var writer = Writer();

        writer.Alpha(Field(4, 3), "ABC");

        Assert.Equal('6', writer.Line[0]);
        Assert.Equal(94, writer.Line.Length);
        Assert.Equal("6  ABC", writer.Line.Substring(0, 6));
        Assert.Equal(new string(' ', 88), writer.Line.Substring(6));
    }

    [Fact]
    public void ThrowsWhenTheValueIsTooLong()
    {
        var ex = Fails(() => Writer().Alpha(Field(4, 5), "SECRET-VALUE"));

        Assert.Equal(4, ex.Position);
        Assert.Contains("12 characters", ex.Message);
        Assert.Contains("holds 5", ex.Message);
        Assert.DoesNotContain("SECRET-VALUE", ex.Message);
    }

    [Theory]
    [InlineData("AB\nCD", "U+000A")]
    [InlineData("AB\rCD", "U+000D")]
    [InlineData("AB\tCD", "U+0009")]
    [InlineData("AB\0CD", "U+0000")]
    [InlineData("ABéCD", "U+00E9")]
    [InlineData("AB\u2028CD", "U+2028")]
    [InlineData("AB\u007fCD", "U+007F")]
    public void ThrowsOnACharacterOutsidePrintableAscii(string value, string codePoint)
    {
        var ex = Fails(() => Writer().Alpha(Field(4, 10), value));

        Assert.Contains(codePoint, ex.Message);
        Assert.DoesNotContain(value, ex.Message);
    }

    [Fact]
    public void ThrowsOnNull()
    {
        Assert.Throws<ArgumentNullException>(() => Writer().Alpha(Field(4, 10), null!));
    }

    [Fact]
    public void WritesNothingWhenItThrows()
    {
        var writer = Writer();

        Assert.Throws<NachaWriteException>(() => writer.Alpha(Field(4, 10), "AB\nCD"));

        Assert.DoesNotContain(writer.WrittenFields, f => f.Start == 4);
        Assert.Equal("6" + new string(' ', 93), writer.Line);
    }
}
