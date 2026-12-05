using Wrak.Nacha.Parsing;
using Wrak.Nacha.Records;

namespace Wrak.Nacha.UnitTests.Parsing;

public class AddendaRecordParser_Parse
{
    private static readonly AddendaRecordParser Parser = new();
    private static readonly string PaymentLine = TestFiles.Line(TestFiles.MultiBatch, 7);
    private static readonly string NocLine = TestFiles.Line(TestFiles.Noc, 3);
    private static readonly string ReturnLine = TestFiles.Line(TestFiles.Return, 3);

    [Fact]
    public void ParsesAPaymentAddenda()
    {
        var record = Assert.IsType<PaymentAddendaRecord>(Parser.Parse(PaymentLine, 8));

        Assert.Equal(5, record.AddendaTypeCode);
        Assert.Equal("RQ-3301 SETTLED IN FULL", record.PaymentRelatedInformation);
        Assert.Equal(1, record.AddendaSequenceNumber);
        Assert.Equal(3, record.EntryDetailSequenceNumber);
        Assert.Equal(RecordType.Addenda, record.RecordType);
        Assert.Equal(PaymentLine, record.RawLine);
        Assert.Equal(8, record.LineNumber);
    }

    [Fact]
    public void ParsesANotificationOfChangeAddenda()
    {
        var record = Assert.IsType<NotificationOfChangeAddendaRecord>(Parser.Parse(NocLine, 4));

        Assert.Equal(98, record.AddendaTypeCode);
        Assert.Equal("C01", record.ChangeCode);
        Assert.Equal("322271620000118", record.OriginalEntryTraceNumber);
        Assert.Equal("32227162", record.OriginalReceivingDfiIdentification);
        Assert.Equal("8400000099", record.CorrectedData);
        Assert.Equal("011000130000001", record.TraceNumber);
    }

    [Fact]
    public void ParsesAReturnAddenda()
    {
        var record = Assert.IsType<ReturnAddendaRecord>(Parser.Parse(ReturnLine, 4));

        Assert.Equal(99, record.AddendaTypeCode);
        Assert.Equal("R03", record.ReturnReasonCode);
        Assert.Equal("071000010000204", record.OriginalEntryTraceNumber);
        Assert.Null(record.DateOfDeath);
        Assert.Equal("07200032", record.OriginalReceivingDfiIdentification);
        Assert.Equal("NO ACCOUNT/UNABLE TO LOCATE ACCOUNT", record.AddendaInformation);
        Assert.Equal("072000320000001", record.TraceNumber);
    }

    [Fact]
    public void ParsesADateOfDeath()
    {
        var record = Assert.IsType<ReturnAddendaRecord>(Parser.Parse(TestFiles.Put(ReturnLine, 22, "240229"), 1));
        Assert.Equal(new DateTime(2024, 2, 29), record.DateOfDeath);
    }

    [Fact]
    public void ThrowsOnAnInvalidDateOfDeath()
    {
        var ex = Assert.Throws<NachaParseException>(() => Parser.Parse(TestFiles.Put(ReturnLine, 22, "249999"), 1));
        Assert.Equal("Date of Death", ex.FieldName);
    }

    [Theory]
    [InlineData("02")]
    [InlineData("00")]
    [InlineData("97")]
    public void ThrowsOnAnUnknownTypeCode(string typeCode)
    {
        var ex = Assert.Throws<NachaParseException>(() => Parser.Parse(TestFiles.Put(PaymentLine, 2, typeCode), 6));
        Assert.Contains($"Unknown addenda type code '{typeCode}'", ex.Message);
        Assert.Equal("Addenda Type Code", ex.FieldName);
        Assert.Equal(2, ex.Position);
        Assert.Equal(6, ex.LineNumber);
    }

    [Theory]
    [InlineData("10")]
    [InlineData("11")]
    [InlineData("12")]
    [InlineData("13")]
    [InlineData("14")]
    [InlineData("15")]
    [InlineData("16")]
    [InlineData("17")]
    [InlineData("18")]
    public void ThrowsNotSupportedOnIatTypeCodes(string typeCode)
    {
        var ex = Assert.Throws<NachaParseException>(() => Parser.Parse(TestFiles.Put(PaymentLine, 2, typeCode), 1));
        Assert.Contains("not supported", ex.Message);
        Assert.Contains("IAT", ex.Message);
    }

    [Fact]
    public void ThrowsOnANonNumericTypeCode()
    {
        Assert.Throws<NachaParseException>(() => Parser.Parse(TestFiles.Put(PaymentLine, 2, "0X"), 1));
    }

    [Fact]
    public void ThrowsOnANonNumericSequenceNumber()
    {
        var ex = Assert.Throws<NachaParseException>(() => Parser.Parse(TestFiles.Put(PaymentLine, 84, "00A1"), 1));
        Assert.Equal("Addenda Sequence Number", ex.FieldName);
    }

    [Fact]
    public void ThrowsOnAnotherRecordType()
    {
        Assert.Throws<NachaParseException>(() => Parser.Parse(TestFiles.Put(PaymentLine, 1, "6"), 1));
    }
}
