using Wrak.Nacha.Parsing;
using Wrak.Nacha.Records;

namespace Wrak.Nacha.UnitTests.Parsing;

public class BatchHeaderRecordParser_Parse
{
    private static readonly BatchHeaderRecordParser Parser = new();
    private static readonly string PpdLine = TestFiles.Line(TestFiles.PpdPrenotes, 1);
    private static readonly string CcdLine = TestFiles.Line(TestFiles.CcdDebitsLegacyHeader, 1);

    [Fact]
    public void ParsesEveryField()
    {
        var record = Parser.Parse(CcdLine, 2);

        Assert.Equal(ServiceClassCode.MixedDebitsAndCredits, record.ServiceClassCode);
        Assert.Equal("DELTA MILLWORK", record.CompanyName);
        Assert.Equal(string.Empty, record.CompanyDiscretionaryData);
        Assert.Equal("4619375028", record.CompanyIdentification);
        Assert.Equal("CCD", record.StandardEntryClassCode);
        Assert.Equal("VENDORPMT", record.CompanyEntryDescription);
        Assert.Equal(string.Empty, record.CompanyDescriptiveDate);
        Assert.Equal(new DateTime(2022, 3, 14), record.EffectiveEntryDate);
        Assert.Equal("073", record.SettlementDate);
        Assert.Equal('1', record.OriginatorStatusCode);
        Assert.Equal("00000000", record.OriginatingDfiIdentification);
        Assert.Equal(41, record.BatchNumber);
        Assert.Equal(CcdLine, record.RawLine);
        Assert.Equal(2, record.LineNumber);
    }

    [Theory]
    [InlineData("200", ServiceClassCode.MixedDebitsAndCredits)]
    [InlineData("220", ServiceClassCode.CreditsOnly)]
    [InlineData("225", ServiceClassCode.DebitsOnly)]
    [InlineData("280", ServiceClassCode.AutomatedAccountingAdvice)]
    public void ParsesEachServiceClassCode(string text, ServiceClassCode expected)
    {
        Assert.Equal(expected, Parser.Parse(TestFiles.Put(PpdLine, 2, text), 1).ServiceClassCode);
    }

    [Fact]
    public void ParsesAFilledDescriptiveDate()
    {
        Assert.Equal("190815", Parser.Parse(PpdLine, 1).CompanyDescriptiveDate);
    }

    [Fact]
    public void ParsesABlankDescriptiveDateAsEmpty()
    {
        Assert.Equal(string.Empty, Parser.Parse(TestFiles.Put(PpdLine, 64, "      "), 1).CompanyDescriptiveDate);
    }

    [Fact]
    public void KeepsAFilledSettlementDateAsARawString()
    {
        Assert.Equal("073", Parser.Parse(CcdLine, 1).SettlementDate);
    }

    [Fact]
    public void ParsesABlankSettlementDateAsEmpty()
    {
        Assert.Equal(string.Empty, Parser.Parse(PpdLine, 1).SettlementDate);
    }

    [Fact]
    public void AcceptsAnAllZeroOdfi()
    {
        Assert.Equal("00000000", Parser.Parse(CcdLine, 1).OriginatingDfiIdentification);
    }

    [Fact]
    public void ThrowsOnIat()
    {
        var ex = Assert.Throws<NachaParseException>(() => Parser.Parse(TestFiles.Put(PpdLine, 51, "IAT"), 5));
        Assert.Contains("IAT batches are not supported", ex.Message);
        Assert.Equal(5, ex.LineNumber);
        Assert.Equal("Standard Entry Class Code", ex.FieldName);
    }

    [Theory]
    [InlineData(2, "2X0", "Service Class Code")]
    [InlineData(70, "22O314", "Effective Entry Date")]
    [InlineData(80, "0000000X", "Originating DFI Identification")]
    [InlineData(88, "00000A9", "Batch Number")]
    public void ThrowsOnMalformedFields(int position, string text, string fieldName)
    {
        var ex = Assert.Throws<NachaParseException>(() => Parser.Parse(TestFiles.Put(CcdLine, position, text), 1));
        Assert.Equal(fieldName, ex.FieldName);
        Assert.Equal(position, ex.Position);
    }

    [Fact]
    public void ThrowsOnAnotherRecordType()
    {
        Assert.Throws<NachaParseException>(() => Parser.Parse(TestFiles.Put(PpdLine, 1, "6"), 1));
    }
}
