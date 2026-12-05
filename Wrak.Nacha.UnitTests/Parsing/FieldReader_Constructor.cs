using Wrak.Nacha.Parsing;

namespace Wrak.Nacha.UnitTests.Parsing;

public class FieldReader_Constructor
{
    [Theory]
    [InlineData(0)]
    [InlineData(93)]
    [InlineData(95)]
    public void ThrowsUnlessTheLineIs94Characters(int length)
    {
        var ex = Assert.Throws<NachaParseException>(() => new FieldReader(new string('1', length), 12));
        Assert.Equal(12, ex.LineNumber);
        Assert.Contains($"found {length}", ex.Message);
    }

    [Fact]
    public void ThrowsOnNull()
    {
        Assert.Throws<ArgumentNullException>(() => new FieldReader(null!, 1));
    }

    [Fact]
    public void ExposesTheRecordTypeCharacter()
    {
        Assert.Equal('6', new FieldReader(TestFiles.At(1, "6"), 1).RecordTypeChar);
    }
}
