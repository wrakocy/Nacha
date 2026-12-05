using Wrak.Nacha.Records;

namespace Wrak.Nacha.UnitTests.Records;

public class StandardEntryClass_IsSupported
{
    [Theory]
    [InlineData("PPD", true)]
    [InlineData("CCD", true)]
    [InlineData("CTX", true)]
    [InlineData("WEB", true)]
    [InlineData("TEL", true)]
    [InlineData("COR", true)]
    [InlineData("IAT", false)]
    [InlineData("ZZZ", false)]
    [InlineData("ppd", false)]
    [InlineData("", false)]
    public void ReportsTheSupportedCodes(string code, bool expected)
    {
        Assert.Equal(expected, StandardEntryClass.IsSupported(code));
    }

    [Fact]
    public void NullIsNotSupported()
    {
        Assert.False(StandardEntryClass.IsSupported(null));
    }
}
