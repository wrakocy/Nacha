using static Wrak.Nacha.UnitTests.Parsing.FieldReaderTestSupport;

namespace Wrak.Nacha.UnitTests.Parsing;

public class FieldReader_Alpha
{
    [Theory]
    [InlineData(" 065503681", "065503681")]
    [InlineData("ABC       ", "ABC")]
    [InlineData("  A B C   ", "A B C")]
    [InlineData("          ", "")]
    public void TrimsBothEnds(string field, string expected)
    {
        var reader = Reader(14, field);
        Assert.Equal(expected, reader.Alpha(Field(14, 10)));
    }

    [Fact]
    public void ReadsOnlyTheFieldsPositions()
    {
        var reader = Reader(5, "XYZ");
        Assert.Equal("XYZ", reader.Alpha(Field(5, 3)));
        Assert.Equal(string.Empty, reader.Alpha(Field(8, 3)));
    }
}
