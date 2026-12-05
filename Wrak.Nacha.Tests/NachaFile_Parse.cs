using Wrak.Nacha.Parsing;
using Wrak.Nacha.Records;

namespace Wrak.Nacha.Tests;

/// <summary>
/// The five tests ported from TDispatch's <c>ACHFileParsingService_ParseFrom</c>. The header and control
/// expectations (dates, counts, hashes, totals, modifier) are unchanged; names and IDs are the scrubbed
/// fictional values from the fixtures, and the extra assertions check the batches and entries too.
/// </summary>
public class NachaFile_Parse
{
    [Fact]
    public void PPDNoCreditsOrDebitsFile()
    {
        var content = TestFiles.Read(TestFiles.PpdNoCreditsOrDebits);

        var file = NachaFile.Parse(content);

        var header = file.Header;
        Assert.Equal(new DateTime(2012, 2, 17, 9, 10, 0), header.FileCreationDateTime);
        Assert.Equal("065503681", header.ImmediateOrigin);
        Assert.Equal("065503681", header.ImmediateDestination);
        Assert.Equal("MY COMPANY USA", header.ImmediateOriginName);
        Assert.Equal("HANCOCK BANK", header.ImmediateDestinationName);
        Assert.Equal('A', header.FileIdModifier);
        var control = file.Control;
        Assert.Equal(1, control.BatchCount);
        Assert.Equal(2, control.BlockCount);
        Assert.Equal(8, control.EntryAddendaCount);
        Assert.Equal(137163116, control.EntryHash);
        Assert.Equal(0, control.TotalCreditAmount);
        Assert.Equal(0, control.TotalDebitAmount);
        Assert.Equal(content.Split('\n')[0], header.RawLine);

        var batch = Assert.Single(file.Batches);
        Assert.Equal(file.Control.BatchCount, file.Batches.Count);
        Assert.Equal("PPD", batch.Header.StandardEntryClassCode);
        Assert.Equal("MY COMPANY USA", batch.Header.CompanyName);
        Assert.Equal(8, batch.Entries.Count);
        Assert.Equal("06550334", batch.Entries[0].Detail.ReceivingDfiIdentification);
        Assert.Equal(0m, batch.Entries[0].Detail.Amount);
        Assert.Equal("JOHN M SMITH", batch.Entries[0].Detail.ReceiverName);
        Assert.Equal(8, batch.Control.EntryAddendaCount);
        Assert.Equal(137163116L, batch.Control.EntryHash);
        Assert.Equal(0m, batch.Control.TotalCreditAmount);
        Assert.Equal(0m, batch.Control.TotalDebitAmount);
        Assert.Equal(8, file.FillerLineCount);
    }

    [Fact]
    public void PPDCreditsNoDebitsFile()
    {
        var file = NachaFile.Parse(TestFiles.Read(TestFiles.PpdCreditsNoDebits));

        var header = file.Header;
        Assert.Equal(new DateTime(2024, 5, 16, 17, 7, 0), header.FileCreationDateTime);
        Assert.Equal("3555123456", header.ImmediateOrigin);
        Assert.Equal("124001545", header.ImmediateDestination);
        Assert.Equal("EXAMPLE HR CO", header.ImmediateOriginName);
        Assert.Equal("JPMORGAN CHASE BANK, NA", header.ImmediateDestinationName);
        Assert.Equal('A', header.FileIdModifier);
        var control = file.Control;
        Assert.Equal(1, control.BatchCount);
        Assert.Equal(1, control.BlockCount);
        Assert.Equal(2, control.EntryAddendaCount);
        Assert.Equal(111111110, control.EntryHash);
        Assert.Equal(2.82m, control.TotalCreditAmount);
        Assert.Equal(0, control.TotalDebitAmount);

        var batch = Assert.Single(file.Batches);
        Assert.Equal("PPD", batch.Header.StandardEntryClassCode);
        Assert.Equal("EXAMPLE HR CO", batch.Header.CompanyName);
        Assert.Equal("PAYROLL", batch.Header.CompanyEntryDescription);
        Assert.Equal(2, batch.Entries.Count);
        Assert.Equal("12345678", batch.Entries[0].Detail.ReceivingDfiIdentification);
        Assert.Equal(1.35m, batch.Entries[0].Detail.Amount);
        Assert.Equal("JANE Q PUBLIC", batch.Entries[0].Detail.ReceiverName);
        Assert.Equal(1.47m, batch.Entries[1].Detail.Amount);
        Assert.Equal(2.82m, batch.Control.TotalCreditAmount);
        Assert.Equal(0m, batch.Control.TotalDebitAmount);
    }

    [Fact]
    public void CCDDebitsNoCreditsFile1()
    {
        var file = NachaFile.Parse(TestFiles.Read(TestFiles.CcdDebitsNoCredits1));

        var header = file.Header;
        Assert.Equal(new DateTime(2024, 4, 24, 18, 22, 0), header.FileCreationDateTime);
        Assert.Equal("3555123456", header.ImmediateOrigin);
        Assert.Equal("124001545", header.ImmediateDestination);
        Assert.Equal("EXAMPLE PAYROLL", header.ImmediateOriginName);
        Assert.Equal("JPMORGAN CHASE BANK, NA", header.ImmediateDestinationName);
        Assert.Equal('A', header.FileIdModifier);
        var control = file.Control;
        Assert.Equal(1, control.BatchCount);
        Assert.Equal(1, control.BlockCount);
        Assert.Equal(4, control.EntryAddendaCount);
        Assert.Equal(47660213, control.EntryHash);
        Assert.Equal(0, control.TotalCreditAmount);
        Assert.Equal(32143.92m, control.TotalDebitAmount);

        var batch = Assert.Single(file.Batches);
        Assert.Equal("CCD", batch.Header.StandardEntryClassCode);
        Assert.Equal("ACME SUPPLY CO", batch.Header.CompanyName);
        Assert.Equal(4, batch.Entries.Count);
        Assert.Equal("01140007", batch.Entries[0].Detail.ReceivingDfiIdentification);
        Assert.Equal(614.40m, batch.Entries[0].Detail.Amount);
        Assert.Equal("Acme Widgets LLC", batch.Entries[0].Detail.ReceiverName);
        Assert.Equal(32143.92m, batch.Control.TotalDebitAmount);
        Assert.Equal(0m, batch.Control.TotalCreditAmount);
    }

    [Fact]
    public void CCDDebitsNoCreditsFile2()
    {
        var file = NachaFile.Parse(TestFiles.Read(TestFiles.CcdDebitsNoCredits2));

        var header = file.Header;
        Assert.Equal(new DateTime(2024, 4, 5, 17, 22, 0), header.FileCreationDateTime);
        Assert.Equal("3555123456", header.ImmediateOrigin);
        Assert.Equal("124001545", header.ImmediateDestination);
        Assert.Equal("EXAMPLE PAYROLL", header.ImmediateOriginName);
        Assert.Equal("JPMORGAN CHASE BANK, NA", header.ImmediateDestinationName);
        Assert.Equal('A', header.FileIdModifier);
        var control = file.Control;
        Assert.Equal(1, control.BatchCount);
        Assert.Equal(1, control.BlockCount);
        Assert.Equal(3, control.EntryAddendaCount);
        Assert.Equal(36418578, control.EntryHash);
        Assert.Equal(0, control.TotalCreditAmount);
        Assert.Equal(108260.5m, control.TotalDebitAmount);

        var batch = Assert.Single(file.Batches);
        Assert.Equal("CCD", batch.Header.StandardEntryClassCode);
        Assert.Equal("ACME SUPPLY CO", batch.Header.CompanyName);
        Assert.Equal(3, batch.Entries.Count);
        Assert.Equal("12210002", batch.Entries[0].Detail.ReceivingDfiIdentification);
        Assert.Equal(72027.31m, batch.Entries[0].Detail.Amount);
        Assert.Equal("say cheese", batch.Entries[0].Detail.ReceiverName);
        Assert.Equal(108260.50m, batch.Control.TotalDebitAmount);
    }

    [Fact]
    public void InvalidFile()
    {
        var ex = Assert.Throws<NachaParseException>(() => NachaFile.Parse(TestFiles.Read(TestFiles.Truncated)));

        Assert.Equal(6, ex.LineNumber);
        Assert.Contains("Line 6", ex.Message);
        Assert.Contains("found 52", ex.Message);
    }

    [Fact]
    public void ParsesFromATextReader()
    {
        using var reader = new StringReader(TestFiles.Read(TestFiles.PpdCreditsNoDebits));

        var file = NachaFile.Parse(reader);

        Assert.Equal(111111110, file.Control.EntryHash);
    }

    [Fact]
    public void SetsTheSourceLineAndNumberOnEveryRecord()
    {
        var file = NachaFile.Parse(TestFiles.Read(TestFiles.CcdDebitsNoCredits1));
        var lines = TestFiles.RecordLines(TestFiles.CcdDebitsNoCredits1);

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
