using Wrak.Nacha.Layouts;
using static Wrak.Nacha.UnitTests.Writing.FieldWriterTestSupport;

namespace Wrak.Nacha.UnitTests.Writing;

public class FieldWriter_Flag
{
    [Theory]
    [InlineData(false, "0")]
    [InlineData(true, "1")]
    public void WritesZeroOrOne(bool value, string expected)
    {
        var writer = Writer();
        var field = Field(4, 1, FieldFormat.Numeric);

        writer.Flag(field, value);

        Assert.Equal(expected, Text(writer, field));
    }
}
