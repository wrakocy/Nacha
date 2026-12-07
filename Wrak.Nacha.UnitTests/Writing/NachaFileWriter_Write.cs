using Wrak.Nacha.Records;
using Wrak.Nacha.Writing;
using static Wrak.Nacha.UnitTests.Writing.FormatterTestSupport;

namespace Wrak.Nacha.UnitTests.Writing;

public class NachaFileWriter_Write
{
    private static readonly string Filler = new('9', 94);

    private static NachaFile WithBadAccountNumber()
    {
        var good = PpdCredits();
        var batch = good.Batches[0];
        var first = batch.Entries[0].Detail;
        var bad = new EntryDetailRecord(first.TransactionCode, first.ReceivingDfiIdentification, first.CheckDigit, "AB\nCD", first.Amount, first.IdentificationNumber, first.ReceiverName, first.DiscretionaryData, first.AddendaRecordIndicator, first.TraceNumber);
        var entries = new[] { new Entry(bad) }.Concat(batch.Entries.Skip(1));

        return new NachaFile(good.Header, new[] { new Batch(batch.Header, entries, batch.Control) }, good.Control);
    }

    [Fact]
    public void UsesCrLfAndPadsToABlockByDefault()
    {
        var text = new NachaFileWriter().Write(PpdCredits());

        var lines = text.Split(new[] { "\r\n" }, StringSplitOptions.None);

        Assert.Equal(11, lines.Length);
        Assert.Equal(string.Empty, lines[10]);
        Assert.All(lines.Take(10), l => Assert.Equal(94, l.Length));
        Assert.Equal(new[] { Filler, Filler, Filler }, lines.Skip(7).Take(3));
        Assert.DoesNotContain('\n', text.Replace("\r\n", string.Empty));
    }

    [Fact]
    public void UsesLfWhenAsked()
    {
        var text = new NachaFileWriter(new NachaWriterOptions { LineEnding = NachaLineEnding.Lf }).Write(PpdCredits());

        Assert.Equal(TestFiles.Read(TestFiles.PpdCredits), text);
        Assert.DoesNotContain('\r', text);
    }

    [Fact]
    public void RunsTheRecordsTogetherWhenThereIsNoLineEnding()
    {
        var text = new NachaFileWriter(new NachaWriterOptions { LineEnding = NachaLineEnding.None }).Write(PpdCredits());

        Assert.Equal(940, text.Length);
        Assert.Equal(TestFiles.Read(TestFiles.PpdCredits).Replace("\n", string.Empty), text);
    }

    [Fact]
    public void SkipsTheFillerWhenPaddingIsOff()
    {
        var text = new NachaFileWriter(new NachaWriterOptions { LineEnding = NachaLineEnding.Lf, PadToBlock = false }).Write(PpdCredits());

        Assert.Equal(7, text.Split('\n').Length - 1);
        Assert.DoesNotContain(Filler, text);
    }

    [Fact]
    public void AddsNoFillerWhenTheRecordsAlreadyFillABlock()
    {
        var file = Parse(TestFiles.PpdCreditsNoFiller);

        var text = new NachaFileWriter(new NachaWriterOptions { LineEnding = NachaLineEnding.Lf }).Write(file);

        Assert.Equal(10, text.Split('\n').Length - 1);
        Assert.DoesNotContain(Filler, text);
    }

    [Fact]
    public void IgnoresTheSourceFillerLineCount()
    {
        var parsed = Parse(TestFiles.PpdCredits);
        var file = new NachaFile(parsed.Header, parsed.Batches, parsed.Control, 40);

        var text = new NachaFileWriter(new NachaWriterOptions { LineEnding = NachaLineEnding.Lf }).Write(file);

        Assert.Equal(TestFiles.Read(TestFiles.PpdCredits), text);
    }

    [Fact]
    public void WritesToATextWriter()
    {
        var writer = new StringWriter();

        new NachaFileWriter().Write(PpdCredits(), writer);

        Assert.Equal(new NachaFileWriter().Write(PpdCredits()), writer.ToString());
    }

    [Fact]
    public void WritesAsciiWithNoByteOrderMarkAndLeavesTheStreamOpen()
    {
        var stream = new MemoryStream();

        new NachaFileWriter().Write(PpdCredits(), stream);

        Assert.True(stream.CanWrite);
        Assert.Equal((byte)'1', stream.ToArray()[0]);
        Assert.Equal(new NachaFileWriter().Write(PpdCredits()), System.Text.Encoding.ASCII.GetString(stream.ToArray()));
    }

    [Fact]
    public void WritesNothingToATextWriterWhenARecordIsBad()
    {
        var writer = new StringWriter();

        Assert.Throws<NachaWriteException>(() => new NachaFileWriter().Write(WithBadAccountNumber(), writer));

        Assert.Equal(string.Empty, writer.ToString());
    }

    [Fact]
    public void WritesNothingToAStreamWhenARecordIsBad()
    {
        var stream = new MemoryStream();

        Assert.Throws<NachaWriteException>(() => new NachaFileWriter().Write(WithBadAccountNumber(), stream));

        Assert.Equal(0, stream.Length);
    }

    [Fact]
    public void ReportsTheOutputLineOfTheBadRecord()
    {
        var ex = Assert.Throws<NachaWriteException>(() => new NachaFileWriter().Write(WithBadAccountNumber()));

        Assert.Equal(3, ex.LineNumber);
        Assert.Equal('6', ex.RecordType);
        Assert.Equal("DFI Account Number", ex.FieldName);
        Assert.DoesNotContain("AB", ex.Message);
    }

    [Fact]
    public void CopiesTheOptionsWhenItIsCreated()
    {
        var options = new NachaWriterOptions { LineEnding = NachaLineEnding.Lf };
        var writer = new NachaFileWriter(options);

        options.LineEnding = NachaLineEnding.CrLf;

        Assert.DoesNotContain('\r', writer.Write(PpdCredits()));
    }

    [Fact]
    public void ThrowsForAnUndefinedLineEnding()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new NachaFileWriter(new NachaWriterOptions { LineEnding = (NachaLineEnding)7 }));
    }

    [Fact]
    public void ThrowsOnNullArguments()
    {
        var writer = new NachaFileWriter();

        Assert.Throws<ArgumentNullException>(() => writer.Write(null!));
        Assert.Throws<ArgumentNullException>(() => writer.Write(null!, new StringWriter()));
        Assert.Throws<ArgumentNullException>(() => writer.Write(PpdCredits(), (TextWriter)null!));
        Assert.Throws<ArgumentNullException>(() => writer.Write(PpdCredits(), (Stream)null!));
    }
}
