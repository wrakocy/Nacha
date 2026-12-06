using Wrak.Nacha.Parsing;

namespace Wrak.Nacha.UnitTests.Parsing;

public class NachaParseException_Message
{
    [Fact]
    public void IncludesLineRecordTypeFieldAndPosition()
    {
        var ex = new NachaParseException("expected digits", 6, '5', "Batch Number", 88);
        Assert.Equal("Line 6, record type '5', field 'Batch Number' (position 88): expected digits", ex.Message);
    }

    [Fact]
    public void IsJustTheDetailWithoutALocation()
    {
        Assert.Equal("The content is empty.", new NachaParseException("The content is empty.").Message);
    }

    [Fact]
    public void LeavesOutWhatIsNotKnown()
    {
        Assert.Equal("Line 3: boom", new NachaParseException("boom", 3).Message);
        Assert.Equal("Line 3, record type '6': boom", new NachaParseException("boom", 3, '6').Message);
        Assert.Equal("field 'Amount': boom", new NachaParseException("boom", fieldName: "Amount").Message);
    }

    [Theory]
    [InlineData('\u001b', "Line 3, record type U+001B: boom")]
    [InlineData('é', "Line 3, record type U+00E9: boom")]
    [InlineData(' ', "Line 3, record type U+0020: boom")]
    public void NamesAnUnprintableRecordTypeByCodePoint(char recordType, string expected)
    {
        Assert.Equal(expected, new NachaParseException("boom", 3, recordType).Message);
    }

    [Fact]
    public void ExposesTheLocationAsProperties()
    {
        var ex = new NachaParseException("x", 9, '7', "Addenda Type Code", 2);
        Assert.Equal(9, ex.LineNumber);
        Assert.Equal('7', ex.RecordType);
        Assert.Equal("Addenda Type Code", ex.FieldName);
        Assert.Equal(2, ex.Position);
    }

    [Fact]
    public void IsANachaException()
    {
        Assert.IsAssignableFrom<NachaException>(new NachaParseException("x"));
    }
}
