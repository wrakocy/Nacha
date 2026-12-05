using static Wrak.Nacha.UnitTests.Parsing.FieldReaderTestSupport;

namespace Wrak.Nacha.UnitTests.Parsing;

public class FieldReader_OptionalDate
{
    [Fact]
    public void BlankIsNull()
    {
        Assert.Null(Reader(22, "      ").OptionalDate(Field(22, 6)));
    }

    [Fact]
    public void DigitsAreADate()
    {
        Assert.Equal(new DateTime(2024, 5, 16), Reader(22, "240516").OptionalDate(Field(22, 6)));
    }

    [Fact]
    public void PartlyBlankThrows()
    {
        Fails(() => Reader(22, "2405  ").OptionalDate(Field(22, 6)));
    }
}
