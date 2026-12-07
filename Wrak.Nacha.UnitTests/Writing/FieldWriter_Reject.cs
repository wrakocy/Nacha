using Wrak.Nacha.Layouts;
using static Wrak.Nacha.UnitTests.Writing.FieldWriterTestSupport;

namespace Wrak.Nacha.UnitTests.Writing;

public class FieldWriter_Reject
{
    [Fact]
    public void CarriesTheLineRecordTypeFieldAndPosition()
    {
        var ex = Writer(12).Reject(Field(55, 10, FieldFormat.Alphanumeric), "nope");

        Assert.Equal(12, ex.LineNumber);
        Assert.Equal('6', ex.RecordType);
        Assert.Equal("Test Field", ex.FieldName);
        Assert.Equal(55, ex.Position);
        Assert.Equal("Line 12, record type '6', field 'Test Field' (position 55): nope", ex.Message);
    }
}
