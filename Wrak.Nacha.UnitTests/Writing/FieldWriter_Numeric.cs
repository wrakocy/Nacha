using Wrak.Nacha.Layouts;
using static Wrak.Nacha.UnitTests.Writing.FieldWriterTestSupport;

namespace Wrak.Nacha.UnitTests.Writing;

public class FieldWriter_Numeric
{
    [Theory]
    [InlineData(0, "000000")]
    [InlineData(7, "000007")]
    [InlineData(123456, "123456")]
    [InlineData(999999, "999999")]
    public void ZeroFillsOnTheLeft(long value, string expected)
    {
        var writer = Writer();
        var field = Field(4, 6, FieldFormat.Numeric);

        writer.Numeric(field, value);

        Assert.Equal(expected, Text(writer, field));
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(1000000)]
    [InlineData(long.MaxValue)]
    public void ThrowsWhenTheValueDoesNotFit(long value)
    {
        var ex = Fails(() => Writer().Numeric(Field(4, 6, FieldFormat.Numeric), value));

        Assert.Contains("6 digit", ex.Message);
        Assert.DoesNotContain(value.ToString(), ex.Message);
    }

    [Fact]
    public void ThrowsWhenTheFieldIsWiderThanA64BitValue()
    {
        Assert.Throws<InvalidOperationException>(() => Writer().Numeric(Field(4, 19, FieldFormat.Numeric), 1));
    }
}
