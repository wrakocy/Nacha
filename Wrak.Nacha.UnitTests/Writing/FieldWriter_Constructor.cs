using Wrak.Nacha.Layouts;
using Wrak.Nacha.Writing;

namespace Wrak.Nacha.UnitTests.Writing;

public class FieldWriter_Constructor
{
    [Fact]
    public void WritesTheRecordTypeAndNothingElse()
    {
        var writer = new FieldWriter('5', 3);

        Assert.Equal("5" + new string(' ', 93), writer.Line);
        Assert.Equal(RecordLayout.RecordType.Name, Assert.Single(writer.WrittenFields).Name);
    }

    [Fact]
    public void RejectsARecordTypeOutsidePrintableAscii()
    {
        var ex = Assert.Throws<NachaWriteException>(() => new FieldWriter('\n', 3));

        Assert.Equal(3, ex.LineNumber);
        Assert.Equal("Record Type Code", ex.FieldName);
        Assert.DoesNotContain((char)10, ex.Message);
    }
}
