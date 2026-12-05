using Wrak.Nacha.Parsing;
using Wrak.Nacha.Records;

namespace Wrak.Nacha.UnitTests.Parsing;

public class EntryDetailRecordParser_Parse
{
    private static readonly string PpdLine = TestFiles.Line(TestFiles.PpdCredits, 2);
    private static readonly string CcdLine = TestFiles.Line(TestFiles.CcdDebitsLegacyHeader, 2);
    private static readonly string CtxLine = TestFiles.Line(TestFiles.CtxThreeAddenda, 2);

    [Fact]
    public void ParsesAPpdEntry()
    {
        var record = new EntryDetailRecordParser(StandardEntryClass.Ppd).Parse(PpdLine, 3);

        Assert.Equal(22, record.TransactionCode);
        Assert.Equal("32227162", record.ReceivingDfiIdentification);
        Assert.Equal('7', record.CheckDigit);
        Assert.Equal("322271627", record.RoutingNumber);
        Assert.Equal("3310045512", record.DfiAccountNumber);
        Assert.Equal(1250.00m, record.Amount);
        Assert.Equal("STAFF-07", record.IdentificationNumber);
        Assert.Equal("MARISOL T DUARTE", record.ReceiverName);
        Assert.Equal(string.Empty, record.DiscretionaryData);
        Assert.False(record.AddendaRecordIndicator);
        Assert.Equal("061000050000001", record.TraceNumber);
        Assert.Null(record.NumberOfAddendaRecords);
        Assert.Equal(PpdLine, record.RawLine);
        Assert.Equal(3, record.LineNumber);
    }

    [Fact]
    public void ParsesACcdEntry()
    {
        var record = new EntryDetailRecordParser(StandardEntryClass.Ccd).Parse(CcdLine, 3);

        Assert.Equal(27, record.TransactionCode);
        Assert.Equal("02100008", record.ReceivingDfiIdentification);
        Assert.Equal(8412.50m, record.Amount);
        Assert.Equal("PO-55120", record.IdentificationNumber);
        Assert.Equal("NORTHGATE FREIGHT INC", record.ReceiverName);
        Assert.Equal("000000000000001", record.TraceNumber);
        Assert.Null(record.NumberOfAddendaRecords);
    }

    [Theory]
    [InlineData("WEB", "R ", "R")]
    [InlineData("WEB", "S ", "S")]
    [InlineData("TEL", "S ", "S")]
    public void ParsesTheWebAndTelPaymentTypeCode(string sec, string field, string expected)
    {
        var line = TestFiles.Put(PpdLine, 77, field);
        var record = new EntryDetailRecordParser(sec).Parse(line, 1);
        Assert.Equal(expected, record.DiscretionaryData);
        Assert.Equal("MARISOL T DUARTE", record.ReceiverName);
    }

    [Fact]
    public void ParsesACtxEntry()
    {
        var record = new EntryDetailRecordParser(StandardEntryClass.Ctx).Parse(CtxLine, 3);

        Assert.Equal(22, record.TransactionCode);
        Assert.Equal("TRD-2207", record.IdentificationNumber);
        Assert.Equal(3, record.NumberOfAddendaRecords);
        Assert.Equal("COASTAL MARINE", record.ReceiverName);
        Assert.True(record.AddendaRecordIndicator);
        Assert.Equal(725.00m, record.Amount);
        Assert.Equal("044000030000001", record.TraceNumber);
    }

    [Fact]
    public void ReadsACtxLineAsGenericWhenTheBatchIsNotCtx()
    {
        // Positions 55-76 are then one 22-character name that starts with the addenda count.
        var record = new EntryDetailRecordParser(StandardEntryClass.Ppd).Parse(CtxLine, 3);
        Assert.Null(record.NumberOfAddendaRecords);
        Assert.StartsWith("0003COASTAL MARINE", record.ReceiverName);
    }

    [Theory]
    [InlineData("0000004217", "42.17")]
    [InlineData("0000000000", "0")]
    [InlineData("0000000001", "0.01")]
    [InlineData("9999999999", "99999999.99")]
    public void ConvertsCentsToDollars(string cents, string dollars)
    {
        var record = new EntryDetailRecordParser().Parse(TestFiles.Put(PpdLine, 30, cents), 1);
        Assert.Equal(decimal.Parse(dollars, System.Globalization.CultureInfo.InvariantCulture), record.Amount);
    }

    [Theory]
    [InlineData("21", true, false)]
    [InlineData("22", true, false)]
    [InlineData("32", true, false)]
    [InlineData("27", false, true)]
    [InlineData("37", false, true)]
    [InlineData("26", false, true)]
    [InlineData("99", false, false)]
    public void ClassifiesCreditsAndDebits(string code, bool credit, bool debit)
    {
        var record = new EntryDetailRecordParser().Parse(TestFiles.Put(PpdLine, 2, code), 1);
        Assert.Equal(credit, record.IsCredit);
        Assert.Equal(debit, record.IsDebit);
    }

    [Fact]
    public void PreservesLowercaseNames()
    {
        var line = TestFiles.Line(TestFiles.CcdDebits, 2);
        var record = new EntryDetailRecordParser(StandardEntryClass.Ccd).Parse(line, 1);
        Assert.Equal("river city plumbing", record.ReceiverName);
    }

    [Fact]
    public void ParsesTheAddendaIndicator()
    {
        Assert.True(new EntryDetailRecordParser().Parse(TestFiles.Put(PpdLine, 79, "1"), 1).AddendaRecordIndicator);
    }

    [Theory]
    [InlineData(2, "2X", "Transaction Code")]
    [InlineData(4, "1234567A", "Receiving DFI Identification")]
    [InlineData(12, "X", "Check Digit")]
    [InlineData(30, "00000x0135", "Amount")]
    [InlineData(79, "2", "Addenda Record Indicator")]
    [InlineData(80, "06100005000001A", "Trace Number")]
    public void ThrowsOnMalformedFields(int position, string text, string fieldName)
    {
        var ex = Assert.Throws<NachaParseException>(() => new EntryDetailRecordParser().Parse(TestFiles.Put(PpdLine, position, text), 9));
        Assert.Equal(fieldName, ex.FieldName);
        Assert.Equal(position, ex.Position);
        Assert.Equal(9, ex.LineNumber);
    }

    [Fact]
    public void ThrowsOnANonNumericCtxAddendaCount()
    {
        var ex = Assert.Throws<NachaParseException>(() =>
            new EntryDetailRecordParser(StandardEntryClass.Ctx).Parse(TestFiles.Put(CtxLine, 55, "00X3"), 1));
        Assert.Equal("Number of Addenda Records", ex.FieldName);
    }

    [Fact]
    public void ThrowsOnAnotherRecordType()
    {
        Assert.Throws<NachaParseException>(() => new EntryDetailRecordParser().Parse(TestFiles.Put(PpdLine, 1, "7"), 1));
    }
}
