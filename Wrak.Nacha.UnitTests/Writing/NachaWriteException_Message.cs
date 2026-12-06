using Wrak.Nacha.Writing;

namespace Wrak.Nacha.UnitTests.Writing;

public class NachaWriteException_Message
{
    [Fact]
    public void IsTheDetailAloneWithNoLocation()
    {
        var ex = new NachaWriteException("boom");

        Assert.Equal("boom", ex.Message);
        Assert.Null(ex.LineNumber);
        Assert.Null(ex.RecordType);
        Assert.Null(ex.FieldName);
        Assert.Null(ex.Position);
    }

    [Fact]
    public void PrefixesTheFullLocation()
    {
        var ex = new NachaWriteException("boom", 3, '6', "Receiver Name", 55);

        Assert.Equal("Line 3, record type '6', field 'Receiver Name' (position 55): boom", ex.Message);
        Assert.Equal(3, ex.LineNumber);
        Assert.Equal('6', ex.RecordType);
        Assert.Equal("Receiver Name", ex.FieldName);
        Assert.Equal(55, ex.Position);
    }

    [Theory]
    [InlineData('\u001b', "Line 3, record type U+001B: boom")]
    [InlineData(' ', "Line 3, record type U+0020: boom")]
    public void NamesAnUnprintableRecordTypeByCodePoint(char recordType, string expected)
    {
        Assert.Equal(expected, new NachaWriteException("boom", 3, recordType).Message);
    }

    [Fact]
    public void IsANachaException()
    {
        Assert.IsAssignableFrom<NachaException>(new NachaWriteException("boom"));
    }
}
