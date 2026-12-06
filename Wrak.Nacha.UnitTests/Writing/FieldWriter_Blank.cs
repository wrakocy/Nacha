using static Wrak.Nacha.UnitTests.Writing.FieldWriterTestSupport;

namespace Wrak.Nacha.UnitTests.Writing;

public class FieldWriter_Blank
{
    [Fact]
    public void LeavesTheFieldAsSpacesAndRecordsIt()
    {
        var writer = Writer();
        var field = Field(4, 5);

        writer.Blank(field);

        Assert.Equal("     ", Text(writer, field));
        Assert.Single(writer.WrittenFields, f => f.Start == 4);
    }

    [Fact]
    public void ClearsAnEarlierValue()
    {
        var writer = Writer();
        var field = Field(4, 5);

        writer.Alpha(field, "ABCDE");
        writer.Blank(field);

        Assert.Equal("     ", Text(writer, field));
    }
}
