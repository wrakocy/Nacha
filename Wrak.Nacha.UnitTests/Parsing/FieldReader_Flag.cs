using static Wrak.Nacha.UnitTests.Parsing.FieldReaderTestSupport;

namespace Wrak.Nacha.UnitTests.Parsing;

public class FieldReader_Flag
{
    [Theory]
    [InlineData("0", false)]
    [InlineData("1", true)]
    public void ReadsZeroAndOne(string text, bool expected)
    {
        Assert.Equal(expected, Reader(79, text).Flag(Field(79, 1)));
    }

    [Theory]
    [InlineData("2")]
    [InlineData(" ")]
    [InlineData("Y")]
    public void ThrowsOtherwise(string text)
    {
        var ex = Fails(() => Reader(79, text).Flag(Field(79, 1)));
        Assert.Equal(79, ex.Position);
    }
}
