using Wrak.Nacha.Parsing;
using Wrak.Nacha.Records;

namespace Wrak.Nacha.UnitTests.Parsing;

public class BatchControlRecordParser_Parse
{
    private static readonly BatchControlRecordParser Parser = new();
    private static readonly string CreditsLine = TestFiles.Line(TestFiles.PpdCreditsNoDebits, 4);
    private static readonly string DebitsLine = TestFiles.Line(TestFiles.CcdDebitsNoCredits1, 6);
    private static readonly string PpdLine = TestFiles.Line(TestFiles.PpdNoCreditsOrDebits, 10);

    [Fact]
    public void ParsesEveryField()
    {
        var record = Parser.Parse(CreditsLine, 5);

        Assert.Equal(ServiceClassCode.MixedDebitsAndCredits, record.ServiceClassCode);
        Assert.Equal(2, record.EntryAddendaCount);
        Assert.Equal(111111110L, record.EntryHash);
        Assert.Equal(0m, record.TotalDebitAmount);
        Assert.Equal(2.82m, record.TotalCreditAmount);
        Assert.Equal("9000000001", record.CompanyIdentification);
        Assert.Equal(string.Empty, record.MessageAuthenticationCode);
        Assert.Equal("55512345", record.OriginatingDfiIdentification);
        Assert.Equal(90, record.BatchNumber);
        Assert.Equal(CreditsLine, record.RawLine);
        Assert.Equal(5, record.LineNumber);
    }

    [Fact]
    public void ParsesDebitTotals()
    {
        var record = Parser.Parse(DebitsLine, 7);
        Assert.Equal(32143.92m, record.TotalDebitAmount);
        Assert.Equal(0m, record.TotalCreditAmount);
        Assert.Equal(47660213L, record.EntryHash);
    }

    [Fact]
    public void KeepsAHashWithLeadingZerosAsANumber()
    {
        Assert.Equal(137163116L, Parser.Parse(PpdLine, 1).EntryHash);
    }

    [Fact]
    public void ParsesTheMessageAuthenticationCode()
    {
        var record = Parser.Parse(TestFiles.Put(CreditsLine, 55, "ABCDEFGHIJKLMNOPQRS"), 1);
        Assert.Equal("ABCDEFGHIJKLMNOPQRS", record.MessageAuthenticationCode);
    }

    [Theory]
    [InlineData(2, "2X0", "Service Class Code")]
    [InlineData(5, "00002X", "Entry/Addenda Count")]
    [InlineData(11, "01111111X0", "Entry Hash")]
    [InlineData(21, "00000000028X", "Total Debit Entry Dollar Amount")]
    [InlineData(33, "00000000028X", "Total Credit Entry Dollar Amount")]
    [InlineData(80, "5551234X", "Originating DFI Identification")]
    [InlineData(88, "00000X0", "Batch Number")]
    public void ThrowsOnMalformedFields(int position, string text, string fieldName)
    {
        var ex = Assert.Throws<NachaParseException>(() => Parser.Parse(TestFiles.Put(CreditsLine, position, text), 4));
        Assert.Equal(fieldName, ex.FieldName);
        Assert.Equal(position, ex.Position);
    }

    [Fact]
    public void ThrowsOnAnotherRecordType()
    {
        Assert.Throws<NachaParseException>(() => Parser.Parse(TestFiles.Put(CreditsLine, 1, "9"), 1));
    }
}
