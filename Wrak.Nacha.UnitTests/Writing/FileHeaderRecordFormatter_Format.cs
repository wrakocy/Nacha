using Wrak.Nacha.Layouts;
using Wrak.Nacha.Records;
using Wrak.Nacha.Writing;
using static Wrak.Nacha.UnitTests.Writing.FormatterTestSupport;

namespace Wrak.Nacha.UnitTests.Writing;

public class FileHeaderRecordFormatter_Format
{
    public static TheoryData<string> FixtureNames => Fixtures();

    [Theory]
    [MemberData(nameof(FixtureNames))]
    public void FormatsEveryFixtureHeaderBackToItsRawLine(string fixture)
    {
        var header = Parse(fixture).Header;

        Assert.Equal(header.RawLine, new FileHeaderRecordFormatter().Format(header, 1));
    }

    [Fact]
    public void WritesEveryLayoutFieldExactlyOnce()
    {
        var writer = new FileHeaderRecordFormatter().Write(PpdCredits().Header, 1);

        WritesEveryFieldOnce(writer, FileHeaderLayout.All);
    }

    [Fact]
    public void RightJustifiesTheImmediateDestinationAndOrigin()
    {
        var header = new FileHeaderRecord(1, "091000019", "1234567890", new DateTime(2026, 12, 6), null, 'A', 94, 10, '1', "BANK", "COMPANY", string.Empty);

        var line = new FileHeaderRecordFormatter().Format(header, 1);

        Assert.Equal(" 091000019", line.Substring(3, 10));
        Assert.Equal("1234567890", line.Substring(13, 10));
        Assert.Equal("    ", line.Substring(29, 4));
    }

    [Fact]
    public void ThrowsWithTheLineAndFieldForABadValue()
    {
        var good = PpdCredits().Header;
        var header = new FileHeaderRecord(good.PriorityCode, good.ImmediateDestination, good.ImmediateOrigin, good.FileCreationDate, good.FileCreationTime, good.FileIdModifier, good.RecordSize, good.BlockingFactor, good.FormatCode, good.ImmediateDestinationName, "BAD\nNAME", good.ReferenceCode);

        var ex = Assert.Throws<NachaWriteException>(() => new FileHeaderRecordFormatter().Format(header, 4));

        Assert.Equal(4, ex.LineNumber);
        Assert.Equal('1', ex.RecordType);
        Assert.Equal("Immediate Origin Name", ex.FieldName);
        Assert.Equal(64, ex.Position);
        Assert.DoesNotContain("BAD", ex.Message);
    }
}
