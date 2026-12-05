using static Wrak.Nacha.UnitTests.Parsing.FieldReaderTestSupport;

namespace Wrak.Nacha.UnitTests.Parsing;

public class FieldReader_Numeric
{
    [Theory]
    [InlineData("0137163116", 137163116L)]
    [InlineData("0000000000", 0L)]
    [InlineData("9999999999", 9999999999L)]
    public void ParsesDigits(string text, long expected)
    {
        Assert.Equal(expected, Reader(22, text).Numeric(Field(22, 10)));
    }

    [Fact]
    public void ThrowsOnNonDigits()
    {
        var ex = Fails(() => Reader(22, "01371X3116").Numeric(Field(22, 10)));
        Assert.Equal(22, ex.Position);
    }

    [Fact]
    public void IntegerParsesDigits()
    {
        Assert.Equal(1234, Reader(2, "001234").Integer(Field(2, 6)));
    }

    [Fact]
    public void IntegerThrowsWhenTheValueDoesNotFitAnInt()
    {
        Assert.Throws<OverflowException>(() => Reader(2, "9999999999").Integer(Field(2, 10)));
    }
}
