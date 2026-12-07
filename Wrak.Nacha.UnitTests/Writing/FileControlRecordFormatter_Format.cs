using Wrak.Nacha.Layouts;
using Wrak.Nacha.Records;
using Wrak.Nacha.Writing;
using static Wrak.Nacha.UnitTests.Writing.FormatterTestSupport;

namespace Wrak.Nacha.UnitTests.Writing;

public class FileControlRecordFormatter_Format
{
    public static TheoryData<string> FixtureNames => Fixtures();

    [Theory]
    [MemberData(nameof(FixtureNames))]
    public void FormatsEveryFixtureFileControlBackToItsRawLine(string fixture)
    {
        var control = Parse(fixture).Control;

        Assert.Equal(control.RawLine, new FileControlRecordFormatter().Format(control, 10));
    }

    [Fact]
    public void WritesEveryLayoutFieldExactlyOnce()
    {
        var writer = new FileControlRecordFormatter().Write(PpdCredits().Control, 10);

        WritesEveryFieldOnce(writer, FileControlLayout.All);
    }

    [Fact]
    public void WritesTheReservedFieldAsBlanks()
    {
        var line = new FileControlRecordFormatter().Format(PpdCredits().Control, 10);

        Assert.Equal(new string(' ', 39), line.Substring(55, 39));
    }

    [Fact]
    public void ThrowsWithTheLineAndFieldForABadValue()
    {
        var good = PpdCredits().Control;
        var control = new FileControlRecord(good.BatchCount, good.BlockCount, good.EntryAddendaCount, -5, good.TotalDebitAmount, good.TotalCreditAmount);

        var ex = Assert.Throws<NachaWriteException>(() => new FileControlRecordFormatter().Format(control, 12));

        Assert.Equal(12, ex.LineNumber);
        Assert.Equal('9', ex.RecordType);
        Assert.Equal("Entry Hash", ex.FieldName);
        Assert.Equal(22, ex.Position);
    }
}
