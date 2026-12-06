namespace Wrak.Nacha.UnitTests;

public class CharText_DescribeRecordType
{
    [Theory]
    [InlineData('5', "'5'")]
    [InlineData('!', "'!'")]
    [InlineData('~', "'~'")]
    [InlineData(' ', "U+0020")]
    [InlineData('\u007f', "U+007F")]
    [InlineData('\u001b', "U+001B")]
    [InlineData('é', "U+00E9")]
    public void QuotesAPrintableCharacterAndNamesAnyOtherByCodePoint(char c, string expected)
    {
        Assert.Equal(expected, CharText.DescribeRecordType(c));
    }
}
