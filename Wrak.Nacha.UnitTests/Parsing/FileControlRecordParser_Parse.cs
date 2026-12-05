using Wrak.Nacha.Parsing;

namespace Wrak.Nacha.UnitTests.Parsing;

public class FileControlRecordParser_Parse
{
    private static readonly FileControlRecordParser Parser = new();
    private static readonly string CreditsLine = TestFiles.Line(TestFiles.PpdCreditsNoDebits, 5);
    private static readonly string PpdLine = TestFiles.Line(TestFiles.PpdNoCreditsOrDebits, 11);
    private static readonly string DebitsLine = TestFiles.Line(TestFiles.CcdDebitsNoCredits2, 6);

    [Fact]
    public void ParsesEveryField()
    {
        var record = Parser.Parse(CreditsLine, 6);

        Assert.Equal(1, record.BatchCount);
        Assert.Equal(1, record.BlockCount);
        Assert.Equal(2, record.EntryAddendaCount);
        Assert.Equal(111111110L, record.EntryHash);
        Assert.Equal(0m, record.TotalDebitAmount);
        Assert.Equal(2.82m, record.TotalCreditAmount);
        Assert.Equal(CreditsLine, record.RawLine);
        Assert.Equal(6, record.LineNumber);
    }

    [Fact]
    public void ParsesTwoBlocksAndALeadingZeroHash()
    {
        var record = Parser.Parse(PpdLine, 1);
        Assert.Equal(2, record.BlockCount);
        Assert.Equal(8, record.EntryAddendaCount);
        Assert.Equal(137163116L, record.EntryHash);
    }

    [Fact]
    public void ParsesDebitTotals()
    {
        var record = Parser.Parse(DebitsLine, 1);
        Assert.Equal(108260.50m, record.TotalDebitAmount);
        Assert.Equal(36418578L, record.EntryHash);
    }

    [Theory]
    [InlineData(2, "00000X", "Batch Count")]
    [InlineData(8, "00000X", "Block Count")]
    [InlineData(14, "0000000X", "Entry/Addenda Count")]
    [InlineData(22, "000000000X", "Entry Hash")]
    [InlineData(32, "00000000000X", "Total Debit Entry Dollar Amount in File")]
    [InlineData(44, "00000000000X", "Total Credit Entry Dollar Amount in File")]
    public void ThrowsOnMalformedFields(int position, string text, string fieldName)
    {
        var ex = Assert.Throws<NachaParseException>(() => Parser.Parse(TestFiles.Put(CreditsLine, position, text), 4));
        Assert.Equal(fieldName, ex.FieldName);
        Assert.Equal(position, ex.Position);
    }

    [Fact]
    public void IgnoresTheReservedFieldContents()
    {
        Assert.Equal(1, Parser.Parse(TestFiles.Put(CreditsLine, 60, "anything"), 1).BatchCount);
    }

    [Fact]
    public void ThrowsOnAnotherRecordType()
    {
        Assert.Throws<NachaParseException>(() => Parser.Parse(TestFiles.Put(CreditsLine, 1, "8"), 1));
    }
}
