using Wrak.Nacha.Parsing;

namespace Wrak.Nacha.UnitTests.Parsing;

public class FieldReader_ExpectRecordType
{
    [Fact]
    public void AcceptsTheExpectedType()
    {
        new FieldReader(TestFiles.At(1, "5"), 3).ExpectRecordType('5');
    }

    [Fact]
    public void ThrowsOnAnotherType()
    {
        var ex = Assert.Throws<NachaParseException>(() => new FieldReader(TestFiles.At(1, "6"), 3).ExpectRecordType('5'));
        Assert.Equal(3, ex.LineNumber);
        Assert.Equal('6', ex.RecordType);
        Assert.Equal("Record Type Code", ex.FieldName);
        Assert.Equal(1, ex.Position);
    }
}
