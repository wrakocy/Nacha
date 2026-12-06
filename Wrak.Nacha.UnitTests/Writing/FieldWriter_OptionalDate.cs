using Wrak.Nacha.Layouts;
using static Wrak.Nacha.UnitTests.Writing.FieldWriterTestSupport;

namespace Wrak.Nacha.UnitTests.Writing;

public class FieldWriter_OptionalDate
{
    [Fact]
    public void WritesADate()
    {
        var writer = Writer();
        var field = Field(4, 6, FieldFormat.Date);

        writer.OptionalDate(field, new DateTime(2026, 12, 6));

        Assert.Equal("261206", Text(writer, field));
    }

    [Fact]
    public void WritesBlanksForNull()
    {
        var writer = Writer();
        var field = Field(4, 6, FieldFormat.Date);

        writer.OptionalDate(field, null);

        Assert.Equal("      ", Text(writer, field));
        Assert.Single(writer.WrittenFields, f => f.Start == 4);
    }

    [Fact]
    public void ThrowsOnAnInvalidDate()
    {
        var ex = Fails(() => Writer().OptionalDate(Field(4, 6, FieldFormat.Date), new DateTime(1999, 1, 1)));

        Assert.DoesNotContain("1999", ex.Message);
    }
}
