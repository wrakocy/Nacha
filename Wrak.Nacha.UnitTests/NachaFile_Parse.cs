using Wrak.Nacha.Parsing;
using Wrak.Nacha.Records;

namespace Wrak.Nacha.UnitTests;

public class NachaFile_Parse
{
    [Fact]
    public void ParsesAPpdFileOfPrenotes()
    {
        var content = TestFiles.Read(TestFiles.PpdPrenotes);

        var file = NachaFile.Parse(content);

        var header = file.Header;
        Assert.Equal(new DateTime(2019, 8, 14, 7, 45, 0), header.FileCreationDateTime);
        Assert.Equal("111000025", header.ImmediateOrigin);
        Assert.Equal("071000013", header.ImmediateDestination);
        Assert.Equal("HERON LOGISTICS", header.ImmediateOriginName);
        Assert.Equal("LAKESHORE SAVINGS BANK", header.ImmediateDestinationName);
        Assert.Equal('B', header.FileIdModifier);
        Assert.Equal(content.Split('\n')[0], header.RawLine);

        var control = file.Control;
        Assert.Equal(1, control.BatchCount);
        Assert.Equal(2, control.BlockCount);
        Assert.Equal(8, control.EntryAddendaCount);
        Assert.Equal(73527231, control.EntryHash);
        Assert.Equal(0, control.TotalCreditAmount);
        Assert.Equal(0, control.TotalDebitAmount);

        var batch = Assert.Single(file.Batches);
        Assert.Equal(file.Control.BatchCount, file.Batches.Count);
        Assert.Equal("PPD", batch.Header.StandardEntryClassCode);
        Assert.Equal("HERON LOGISTICS", batch.Header.CompanyName);
        Assert.Equal("PRENOTE", batch.Header.CompanyEntryDescription);
        Assert.Equal(8, batch.Entries.Count);
        Assert.Equal("02100008", batch.Entries[0].Detail.ReceivingDfiIdentification);
        Assert.Equal(0m, batch.Entries[0].Detail.Amount);
        Assert.Equal("ELENA R VASQUEZ", batch.Entries[0].Detail.ReceiverName);
        Assert.Equal(8, batch.Control.EntryAddendaCount);
        Assert.Equal(73527231L, batch.Control.EntryHash);
        Assert.Equal(0m, batch.Control.TotalCreditAmount);
        Assert.Equal(0m, batch.Control.TotalDebitAmount);
        Assert.Equal(8, file.FillerLineCount);
    }

    [Fact]
    public void ParsesAPpdFileOfCredits()
    {
        var file = NachaFile.Parse(TestFiles.Read(TestFiles.PpdCredits));

        var header = file.Header;
        Assert.Equal(new DateTime(2023, 11, 8, 14, 32, 0), header.FileCreationDateTime);
        Assert.Equal("061000052", header.ImmediateOrigin);
        Assert.Equal("322271627", header.ImmediateDestination);
        Assert.Equal("PINEWOOD DENTAL", header.ImmediateOriginName);
        Assert.Equal("CASCADE TRUST CO", header.ImmediateDestinationName);
        Assert.Equal('A', header.FileIdModifier);

        var control = file.Control;
        Assert.Equal(1, control.BatchCount);
        Assert.Equal(1, control.BlockCount);
        Assert.Equal(3, control.EntryAddendaCount);
        Assert.Equal(43427171, control.EntryHash);
        Assert.Equal(2637.77m, control.TotalCreditAmount);
        Assert.Equal(0, control.TotalDebitAmount);

        var batch = Assert.Single(file.Batches);
        Assert.Equal("PPD", batch.Header.StandardEntryClassCode);
        Assert.Equal("PINEWOOD DENTAL", batch.Header.CompanyName);
        Assert.Equal("PAYROLL", batch.Header.CompanyEntryDescription);
        Assert.Equal(new DateTime(2023, 11, 10), batch.Header.EffectiveEntryDate);
        Assert.Equal(3, batch.Entries.Count);
        Assert.Equal("32227162", batch.Entries[0].Detail.ReceivingDfiIdentification);
        Assert.Equal(1250.00m, batch.Entries[0].Detail.Amount);
        Assert.Equal("MARISOL T DUARTE", batch.Entries[0].Detail.ReceiverName);
        Assert.Equal(987.65m, batch.Entries[1].Detail.Amount);
        Assert.Equal(400.12m, batch.Entries[2].Detail.Amount);
        Assert.Equal(2637.77m, batch.Control.TotalCreditAmount);
        Assert.Equal(0m, batch.Control.TotalDebitAmount);
    }

    [Fact]
    public void ParsesACcdFileOfDebitsWithALegacyHeader()
    {
        var file = NachaFile.Parse(TestFiles.Read(TestFiles.CcdDebitsLegacyHeader));

        var header = file.Header;
        Assert.Equal(0, header.PriorityCode);
        Assert.Equal(new DateTime(2022, 3, 11, 9, 56, 0), header.FileCreationDateTime);
        Assert.Equal("5072916384", header.ImmediateOrigin);
        Assert.Equal("091000019", header.ImmediateDestination);
        Assert.Equal("DELTA MILLWORK", header.ImmediateOriginName);
        Assert.Equal("EASTBROOK NATIONAL", header.ImmediateDestinationName);
        Assert.Equal('C', header.FileIdModifier);

        var control = file.Control;
        Assert.Equal(1, control.BatchCount);
        Assert.Equal(1, control.BlockCount);
        Assert.Equal(4, control.EntryAddendaCount);
        Assert.Equal(14800056, control.EntryHash);
        Assert.Equal(0, control.TotalCreditAmount);
        Assert.Equal(31094.59m, control.TotalDebitAmount);

        var batch = Assert.Single(file.Batches);
        Assert.Equal("CCD", batch.Header.StandardEntryClassCode);
        Assert.Equal("DELTA MILLWORK", batch.Header.CompanyName);
        Assert.Equal(4, batch.Entries.Count);
        Assert.Equal("02100008", batch.Entries[0].Detail.ReceivingDfiIdentification);
        Assert.Equal(8412.50m, batch.Entries[0].Detail.Amount);
        Assert.Equal("NORTHGATE FREIGHT INC", batch.Entries[0].Detail.ReceiverName);
        Assert.Equal(31094.59m, batch.Control.TotalDebitAmount);
        Assert.Equal(0m, batch.Control.TotalCreditAmount);
    }

    [Fact]
    public void ParsesADebitsOnlyCcdFileWithLowercaseReceiverNames()
    {
        var file = NachaFile.Parse(TestFiles.Read(TestFiles.CcdDebits));

        var header = file.Header;
        Assert.Equal(new DateTime(2024, 6, 18, 11, 5, 0), header.FileCreationDateTime);
        Assert.Equal("091000019", header.ImmediateOrigin);
        Assert.Equal("061000052", header.ImmediateDestination);
        Assert.Equal("GRANITE BUILDERS", header.ImmediateOriginName);
        Assert.Equal("TIDEWATER BANK", header.ImmediateDestinationName);
        Assert.Equal('A', header.FileIdModifier);

        var control = file.Control;
        Assert.Equal(1, control.BatchCount);
        Assert.Equal(1, control.BlockCount);
        Assert.Equal(3, control.EntryAddendaCount);
        Assert.Equal(45427168, control.EntryHash);
        Assert.Equal(0, control.TotalCreditAmount);
        Assert.Equal(14603.75m, control.TotalDebitAmount);

        var batch = Assert.Single(file.Batches);
        Assert.Equal("CCD", batch.Header.StandardEntryClassCode);
        Assert.Equal(ServiceClassCode.DebitsOnly, batch.Header.ServiceClassCode);
        Assert.Equal("GRANITE BUILDERS", batch.Header.CompanyName);
        Assert.Equal("061824", batch.Header.CompanyDescriptiveDate);
        Assert.Equal(3, batch.Entries.Count);
        Assert.Equal("32227162", batch.Entries[0].Detail.ReceivingDfiIdentification);
        Assert.Equal(3184.00m, batch.Entries[0].Detail.Amount);
        Assert.Equal("river city plumbing", batch.Entries[0].Detail.ReceiverName);
        Assert.Equal(string.Empty, batch.Entries[1].Detail.IdentificationNumber);
        Assert.Equal(14603.75m, batch.Control.TotalDebitAmount);
    }

    [Fact]
    public void ThrowsOnATruncatedFile()
    {
        var ex = Assert.Throws<NachaParseException>(() => NachaFile.Parse(TestFiles.Read(TestFiles.Truncated)));

        Assert.Equal(6, ex.LineNumber);
        Assert.Contains("Line 6", ex.Message);
        Assert.Contains("found 47", ex.Message);
    }

    [Fact]
    public void ParsesFromATextReader()
    {
        using var reader = new StringReader(TestFiles.Read(TestFiles.PpdCredits));

        var file = NachaFile.Parse(reader);

        Assert.Equal(43427171, file.Control.EntryHash);
    }

    [Fact]
    public void SetsTheSourceLineAndNumberOnEveryRecord()
    {
        var file = NachaFile.Parse(TestFiles.Read(TestFiles.CcdDebitsLegacyHeader));
        var lines = TestFiles.RecordLines(TestFiles.CcdDebitsLegacyHeader);

        Assert.Equal(lines, TestFiles.RawLines(file));
        Assert.Equal(1, file.Header.LineNumber);
        Assert.Equal(2, file.Batches[0].Header.LineNumber);
        Assert.Equal(3, file.Batches[0].Entries[0].Detail.LineNumber);
        Assert.Equal(8, file.Control.LineNumber);
    }

    [Fact]
    public void ThrowsOnNullContent()
    {
        Assert.Throws<ArgumentNullException>(() => NachaFile.Parse((string)null!));
        Assert.Throws<ArgumentNullException>(() => NachaFile.Parse((TextReader)null!));
    }
}
