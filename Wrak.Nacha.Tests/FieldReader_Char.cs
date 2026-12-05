using static Wrak.Nacha.Tests.FieldReaderTestSupport;

namespace Wrak.Nacha.Tests;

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
