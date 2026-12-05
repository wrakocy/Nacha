using static Wrak.Nacha.UnitTests.Parsing.FieldReaderTestSupport;

namespace Wrak.Nacha.UnitTests.Parsing;

public class FieldReader_Char
{
    [Theory]
    [InlineData('A')]
    [InlineData('7')]
    [InlineData(' ')]
    public void ReturnsTheCharacter(char c)
    {
        Assert.Equal(c, Reader(34, c.ToString()).Char(Field(34, 1)));
    }
}
