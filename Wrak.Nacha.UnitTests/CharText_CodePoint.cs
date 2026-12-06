namespace Wrak.Nacha.UnitTests;

public class CharText_CodePoint
{
    [Theory]
    [InlineData('A', "U+0041")]
    [InlineData('é', "U+00E9")]
    [InlineData('\u001b', "U+001B")]
    [InlineData('€', "U+20AC")]
    public void DescribesTheCharacter(char c, string expected)
    {
        Assert.Equal(expected, CharText.CodePoint(c));
    }
}
