using Wrak.Nacha.Parsing;

namespace Wrak.Nacha.UnitTests.Parsing;

public class FileHeaderRecordParser_Parse
{
    private static readonly FileHeaderRecordParser Parser = new();
    private static readonly string PrenotesLine = TestFiles.Line(TestFiles.PpdPrenotes, 0);
    private static readonly string CreditsLine = TestFiles.Line(TestFiles.PpdCredits, 0);
    private static readonly string LegacyLine = TestFiles.Line(TestFiles.CcdDebitsLegacyHeader, 0);

    [Fact]
    public void ParsesEveryField()
    {
        var record = Parser.Parse(CreditsLine, 1);

        Assert.Equal(1, record.PriorityCode);
        Assert.Equal("322271627", record.ImmediateDestination);
        Assert.Equal("061000052", record.ImmediateOrigin);
        Assert.Equal(new DateTime(2023, 11, 8), record.FileCreationDate);
        Assert.Equal(new TimeSpan(14, 32, 0), record.FileCreationTime);
        Assert.Equal(new DateTime(2023, 11, 8, 14, 32, 0), record.FileCreationDateTime);
        Assert.Equal('A', record.FileIdModifier);
        Assert.Equal(94, record.RecordSize);
        Assert.Equal(10, record.BlockingFactor);
        Assert.Equal('1', record.FormatCode);
        Assert.Equal("CASCADE TRUST CO", record.ImmediateDestinationName);
        Assert.Equal("PINEWOOD DENTAL", record.ImmediateOriginName);
        Assert.Equal(string.Empty, record.ReferenceCode);
    }

    [Fact]
    public void KeepsTheSourceLineAndNumber()
    {
        var record = Parser.Parse(CreditsLine, 4);

        Assert.Equal(CreditsLine, record.RawLine);
        Assert.Equal(4, record.LineNumber);
    }

    [Fact]
    public void AcceptsPriorityCode00()
    {
        Assert.Equal(0, Parser.Parse(LegacyLine, 1).PriorityCode);
    }

    [Fact]
    public void RemovesTheLeadingBlankFromARoutingNumberOrigin()
    {
        var record = Parser.Parse(PrenotesLine, 1);

        Assert.Equal("111000025", record.ImmediateOrigin);
        Assert.Equal("071000013", record.ImmediateDestination);
    }

    [Fact]
    public void KeepsATenDigitOriginWhole()
    {
        Assert.Equal("5072916384", Parser.Parse(LegacyLine, 1).ImmediateOrigin);
    }

    [Fact]
    public void BlankTimeIsNullAndTheDateTimeIsMidnight()
    {
        var record = Parser.Parse(TestFiles.Put(CreditsLine, 30, "    "), 1);

        Assert.Null(record.FileCreationTime);
        Assert.Equal(new DateTime(2023, 11, 8), record.FileCreationDateTime);
    }

    [Fact]
    public void ParsesTheReferenceCode()
    {
        Assert.Equal("REF-0001", Parser.Parse(TestFiles.Put(CreditsLine, 87, "REF-0001"), 1).ReferenceCode);
    }

    [Fact]
    public void PreservesLowercaseNames()
    {
        var record = Parser.Parse(TestFiles.Put(CreditsLine, 64, "lower case name"), 1);

        Assert.Equal("lower case name", record.ImmediateOriginName);
    }

    [Fact]
    public void ThrowsOnANonDigitDate()
    {
        var ex = Assert.Throws<NachaParseException>(() => Parser.Parse(TestFiles.Put(CreditsLine, 24, "23I108"), 8));

        Assert.Equal("File Creation Date", ex.FieldName);
        Assert.Equal(24, ex.Position);
        Assert.Equal(8, ex.LineNumber);
        Assert.Equal('1', ex.RecordType);
    }

    [Fact]
    public void ThrowsOnANonNumericPriorityCode()
    {
        var ex = Assert.Throws<NachaParseException>(() => Parser.Parse(TestFiles.Put(CreditsLine, 2, "0X"), 1));

        Assert.Equal("Priority Code", ex.FieldName);
    }

    [Fact]
    public void ThrowsOnAnotherRecordType()
    {
        var ex = Assert.Throws<NachaParseException>(() => Parser.Parse(TestFiles.Put(CreditsLine, 1, "5"), 1));

        Assert.Equal("Record Type Code", ex.FieldName);
    }

    [Fact]
    public void ThrowsOnAWrongLengthLine()
    {
        Assert.Throws<NachaParseException>(() => Parser.Parse(CreditsLine.Substring(0, 93), 1));
    }
}
