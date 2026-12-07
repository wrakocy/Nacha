using Wrak.Nacha.Parsing;
using Wrak.Nacha.Records;

namespace Wrak.Nacha.UnitTests.Parsing;

public class NachaFileReader_Read
{
    private static NachaFile Read(string content, NachaReaderOptions? options = null) =>
        new NachaFileReader(options).Read(content);

    private static string Filler => new('9', 94);

    private static NachaParseException Fails(string content, NachaReaderOptions? options = null) =>
        Assert.Throws<NachaParseException>(() => Read(content, options));

    // --- the same file in different encodings

    public static IEnumerable<object[]> BalancedFixtures() =>
        TestFiles.BalancedFixtures.Select(name => new object[] { name });

    [Theory]
    [MemberData(nameof(BalancedFixtures))]
    public void ParsesTheSameFileWithCrLf(string fixture)
    {
        var expected = TestFiles.RecordLines(fixture);
        var content = TestFiles.Join(TestFiles.Lines(fixture), "\r\n");

        Assert.Equal(expected, TestFiles.RawLines(Read(content)));
    }

    [Theory]
    [MemberData(nameof(BalancedFixtures))]
    public void ParsesTheSameFileWithCr(string fixture)
    {
        var content = TestFiles.Join(TestFiles.Lines(fixture), "\r");

        Assert.Equal(TestFiles.RecordLines(fixture), TestFiles.RawLines(Read(content)));
    }

    [Theory]
    [MemberData(nameof(BalancedFixtures))]
    public void ParsesTheSameFileWithoutATrailingNewline(string fixture)
    {
        var content = TestFiles.Join(TestFiles.Lines(fixture), "\n", trailingBreak: false);

        Assert.Equal(TestFiles.RecordLines(fixture), TestFiles.RawLines(Read(content)));
    }

    [Theory]
    [MemberData(nameof(BalancedFixtures))]
    public void ParsesTheSameFileWithoutFillerLines(string fixture)
    {
        var content = TestFiles.Join(TestFiles.RecordLines(fixture));

        var file = Read(content);

        Assert.Equal(TestFiles.RecordLines(fixture), TestFiles.RawLines(file));
        Assert.Equal(0, file.FillerLineCount);
    }

    [Theory]
    [MemberData(nameof(BalancedFixtures))]
    public void ParsesTheSameFileAsAFixedWidthStream(string fixture)
    {
        var content = string.Concat(TestFiles.Lines(fixture));

        var file = Read(content);

        Assert.Equal(TestFiles.RecordLines(fixture), TestFiles.RawLines(file));
        Assert.Equal(TestFiles.Lines(fixture).Length - TestFiles.RecordLines(fixture).Length, file.FillerLineCount);
        Assert.Equal(file.Control.LineNumber, TestFiles.RecordLines(fixture).Length);
    }

    [Fact]
    public void ParsesAMixOfLineEndings()
    {
        var lines = TestFiles.RecordLines(TestFiles.CcdDebits);
        var breaks = new[] { "\r\n", "\n", "\r", "\n", "\r\n", "\r" };
        var content = string.Concat(lines.Take(6).Select((line, i) => line + breaks[i])) + lines[6];

        Assert.Equal(lines, TestFiles.RawLines(Read(content)));
    }

    [Fact]
    public void IgnoresASingleTrailingEmptyLine()
    {
        var content = TestFiles.Read(TestFiles.CcdDebits);
        Assert.EndsWith("\n", content);
        Assert.Equal(3, Read(content).Batches[0].Entries.Count);
    }

    // --- strict on structure

    [Fact]
    public void ThrowsOnABlankLineInTheMiddle()
    {
        var lines = TestFiles.Lines(TestFiles.CcdDebits).ToList();
        lines.Insert(3, string.Empty);

        var ex = Fails(TestFiles.Join(lines));

        Assert.Equal(4, ex.LineNumber);
        Assert.Contains("blank", ex.Message);
    }

    [Fact]
    public void ThrowsOnTwoTrailingBlankLines()
    {
        var ex = Fails(TestFiles.Read(TestFiles.CcdDebits) + "\n");
        Assert.Contains("blank", ex.Message);
    }

    [Fact]
    public void ThrowsOnAnAddendaBeforeAnyEntry()
    {
        var lines = TestFiles.Lines(TestFiles.MultiBatch).ToList();
        var addenda = lines[7];
        lines.RemoveAt(7);
        lines.Insert(2, addenda); // right after the first batch header

        var ex = Fails(TestFiles.Join(lines));

        Assert.Equal(3, ex.LineNumber);
        Assert.Equal('7', ex.RecordType);
        Assert.Contains("without a preceding Entry Detail", ex.Message);
    }

    [Fact]
    public void ThrowsOnAnAddendaBeforeTheFirstBatch()
    {
        var lines = TestFiles.Lines(TestFiles.MultiBatch).ToList();
        lines.Insert(1, lines[7]);

        var ex = Fails(TestFiles.Join(lines));

        Assert.Equal(2, ex.LineNumber);
    }

    [Fact]
    public void ThrowsOnAnEntryBeforeTheBatchHeader()
    {
        var lines = TestFiles.Lines(TestFiles.CcdDebits).ToList();
        (lines[1], lines[2]) = (lines[2], lines[1]); // the entry now comes before its batch header

        var ex = Fails(TestFiles.Join(lines));

        Assert.Equal(2, ex.LineNumber);
        Assert.Equal('6', ex.RecordType);
        Assert.Contains("outside a batch", ex.Message);
    }

    [Fact]
    public void ThrowsOnANonFillerLineAfterTheFileControl()
    {
        var lines = TestFiles.Lines(TestFiles.CcdDebits).ToList();
        lines[8] = lines[2]; // an entry where a filler line should be

        var ex = Fails(TestFiles.Join(lines));

        Assert.Equal(9, ex.LineNumber);
        Assert.Contains("filler", ex.Message);
    }

    [Fact]
    public void ThrowsOnAnotherFileControlAfterTheFileControl()
    {
        var lines = TestFiles.Lines(TestFiles.CcdDebits).ToList();
        lines[8] = lines[6];

        Assert.Equal(9, Fails(TestFiles.Join(lines)).LineNumber);
    }

    [Fact]
    public void ThrowsWhenTheFileControlIsMissing()
    {
        var lines = TestFiles.RecordLines(TestFiles.CcdDebits).Take(5).ToList();

        var ex = Fails(TestFiles.Join(lines));

        Assert.Contains("End of file", ex.Message, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("File Control", ex.Message);
        Assert.Equal(5, ex.LineNumber);
    }

    [Fact]
    public void ThrowsWhenTheBatchControlIsMissing()
    {
        var lines = TestFiles.RecordLines(TestFiles.CcdDebits).ToList();
        lines.RemoveAt(5); // the batch control

        var ex = Fails(TestFiles.Join(lines));

        Assert.Equal(6, ex.LineNumber);
        Assert.Contains("File Control", ex.Message);
    }

    [Fact]
    public void ThrowsWhenThereIsNoBatch()
    {
        var lines = new[] { TestFiles.Line(TestFiles.CcdDebits, 0), TestFiles.Line(TestFiles.CcdDebits, 6) };

        var ex = Fails(TestFiles.Join(lines));

        Assert.Equal(2, ex.LineNumber);
        Assert.Contains("before any batch", ex.Message);
    }

    [Fact]
    public void ThrowsOnASecondFileHeader()
    {
        var lines = TestFiles.Lines(TestFiles.CcdDebits).ToList();
        lines.Insert(1, lines[0]);

        var ex = Fails(TestFiles.Join(lines));

        Assert.Equal(2, ex.LineNumber);
        Assert.Equal('1', ex.RecordType);
    }

    [Fact]
    public void ThrowsWhenTheFileDoesNotStartWithAFileHeader()
    {
        var lines = TestFiles.Lines(TestFiles.CcdDebits).Skip(1);

        var ex = Fails(TestFiles.Join(lines));

        Assert.Equal(1, ex.LineNumber);
        Assert.Equal('5', ex.RecordType);
    }

    [Fact]
    public void ThrowsOnABatchHeaderInsideABatch()
    {
        var lines = TestFiles.Lines(TestFiles.CcdDebits).ToList();
        lines.Insert(3, lines[1]);

        var ex = Fails(TestFiles.Join(lines));

        Assert.Equal(4, ex.LineNumber);
        Assert.Equal('5', ex.RecordType);
    }

    [Fact]
    public void ThrowsOnAFileControlInsideABatch()
    {
        var lines = TestFiles.Lines(TestFiles.CcdDebits).ToList();
        lines.Insert(3, lines[6]);

        var ex = Fails(TestFiles.Join(lines));

        Assert.Equal(4, ex.LineNumber);
        Assert.Equal('9', ex.RecordType);
    }

    [Fact]
    public void ThrowsOnAFillerLineBeforeTheFileControl()
    {
        var lines = TestFiles.Lines(TestFiles.CcdDebits).ToList();
        lines.Insert(6, Filler);

        var ex = Fails(TestFiles.Join(lines));

        Assert.Equal(7, ex.LineNumber);
        Assert.Contains("filler", ex.Message);
    }

    [Fact]
    public void ThrowsOnAnUnrecognizedRecordType()
    {
        var lines = TestFiles.Lines(TestFiles.CcdDebits).ToList();
        lines[2] = TestFiles.Put(lines[2], 1, "3");

        var ex = Fails(TestFiles.Join(lines));

        Assert.Equal(3, ex.LineNumber);
        Assert.Contains("unrecognized record type", ex.Message);
    }

    [Fact]
    public void ThrowsOnIatBatches()
    {
        var lines = TestFiles.Lines(TestFiles.CcdDebits).ToList();
        lines[1] = TestFiles.Put(lines[1], 51, "IAT");

        var ex = Fails(TestFiles.Join(lines));

        Assert.Equal(2, ex.LineNumber);
        Assert.Contains("IAT batches are not supported", ex.Message);
    }

    [Fact]
    public void ThrowsOnAdvBatches()
    {
        var lines = TestFiles.Lines(TestFiles.CcdDebits).ToList();
        lines[1] = TestFiles.Put(lines[1], 2, "280");

        var ex = Fails(TestFiles.Join(lines));

        Assert.Equal(2, ex.LineNumber);
        Assert.Contains("ADV", ex.Message);
    }

    [Fact]
    public void ThrowsOnEmptyContent()
    {
        var ex = Fails(string.Empty);
        Assert.Contains("empty", ex.Message);
        Assert.Null(ex.LineNumber);
    }

    [Fact]
    public void ThrowsOnAContentOfOnlyABlankLine()
    {
        Assert.Equal(1, Fails("\n\n").LineNumber);
    }

    // --- line length

    [Fact]
    public void ThrowsOnA95CharacterLine()
    {
        var lines = TestFiles.Lines(TestFiles.CcdDebits).ToList();
        lines[2] += " ";

        var ex = Fails(TestFiles.Join(lines));

        Assert.Equal(3, ex.LineNumber);
        Assert.Contains("found 95", ex.Message);
    }

    [Fact]
    public void ThrowsOnAShortLineByDefault()
    {
        var lines = TestFiles.Lines(TestFiles.CcdDebits).ToList();
        lines[0] = lines[0].TrimEnd();

        var ex = Fails(TestFiles.Join(lines));

        Assert.Equal(1, ex.LineNumber);
        Assert.Contains("Expected 94 characters", ex.Message);
    }

    [Fact]
    public void AllowShortRecordsPadsAShortLine()
    {
        var lines = TestFiles.Lines(TestFiles.PpdCredits).ToList();
        lines[0] = lines[0].TrimEnd();
        lines[6] = lines[6].TrimEnd();
        Assert.True(lines[0].Length < 94);

        var file = Read(TestFiles.Join(lines), new NachaReaderOptions { AllowShortRecords = true });

        Assert.Equal(94, file.Header.RawLine!.Length);
        Assert.Equal("PINEWOOD DENTAL", file.Header.ImmediateOriginName);
        Assert.Equal(94, file.Control.RawLine!.Length);
        Assert.Equal(43427171, file.Control.EntryHash);
    }

    [Fact]
    public void AllowShortRecordsDoesNotAllowALongLine()
    {
        var lines = TestFiles.Lines(TestFiles.CcdDebits).ToList();
        lines[2] += " ";

        var ex = Fails(TestFiles.Join(lines), new NachaReaderOptions { AllowShortRecords = true });

        Assert.Equal(3, ex.LineNumber);
    }

    [Fact]
    public void AllowShortRecordsStillRejectsABlankLine()
    {
        var lines = TestFiles.Lines(TestFiles.CcdDebits).ToList();
        lines.Insert(3, string.Empty);

        Assert.Contains("blank", Fails(TestFiles.Join(lines), new NachaReaderOptions { AllowShortRecords = true }).Message);
    }

    [Fact]
    public void ThrowsOnAFixedWidthStreamThatIsNotAMultipleOf94()
    {
        var content = string.Concat(TestFiles.Lines(TestFiles.PpdCredits)) + "9";

        var ex = Fails(content);

        Assert.Equal(1, ex.LineNumber);
    }

    // --- richer files

    [Fact]
    public void ParsesAMultiBatchFile()
    {
        var file = Read(TestFiles.Read(TestFiles.MultiBatch));

        Assert.Equal(2, file.Batches.Count);

        var first = file.Batches[0];
        Assert.Equal("PPD", first.Header.StandardEntryClassCode);
        Assert.Equal(ServiceClassCode.CreditsOnly, first.Header.ServiceClassCode);
        Assert.Equal(1, first.Header.BatchNumber);
        Assert.Equal(2, first.Entries.Count);
        Assert.All(first.Entries, e => Assert.Empty(e.Addenda));

        var second = file.Batches[1];
        Assert.Equal("CCD", second.Header.StandardEntryClassCode);
        Assert.Equal(ServiceClassCode.DebitsOnly, second.Header.ServiceClassCode);
        Assert.Equal(2, second.Header.BatchNumber);
        Assert.Equal(2, second.Entries.Count);

        var addenda = Assert.Single(second.Entries[0].Addenda);
        var payment = Assert.IsType<PaymentAddendaRecord>(addenda);
        Assert.Equal("RQ-3301 SETTLED IN FULL", payment.PaymentRelatedInformation);
        Assert.Empty(second.Entries[1].Addenda);
        Assert.True(second.Entries[0].Detail.AddendaRecordIndicator);

        Assert.Equal(2, file.Control.BatchCount);
        Assert.Equal(5, file.Control.EntryAddendaCount);
        Assert.Equal(2, file.Control.BlockCount);
        Assert.Equal(9, file.FillerLineCount);
    }

    [Fact]
    public void ParsesACtxEntryWithThreeAddenda()
    {
        var file = Read(TestFiles.Read(TestFiles.CtxThreeAddenda));

        var batch = Assert.Single(file.Batches);
        Assert.Equal("CTX", batch.Header.StandardEntryClassCode);

        var entry = Assert.Single(batch.Entries);
        Assert.Equal(3, entry.Detail.NumberOfAddendaRecords);
        Assert.Equal("COASTAL MARINE", entry.Detail.ReceiverName);
        Assert.Equal(3, entry.Addenda.Count);
        Assert.All(entry.Addenda, a => Assert.IsType<PaymentAddendaRecord>(a));
        Assert.Equal(new[] { 1, 2, 3 }, entry.Addenda.Cast<PaymentAddendaRecord>().Select(a => a.AddendaSequenceNumber));
        Assert.Equal(4, batch.Control.EntryAddendaCount);
        Assert.Equal(4, file.Control.EntryAddendaCount);
    }

    [Fact]
    public void ParsesAReturnFile()
    {
        var file = Read(TestFiles.Read(TestFiles.Return));

        var entry = Assert.Single(Assert.Single(file.Batches).Entries);
        Assert.Equal(21, entry.Detail.TransactionCode);
        Assert.True(entry.Detail.IsCredit);
        Assert.Equal(315.75m, entry.Detail.Amount);

        var returned = Assert.IsType<ReturnAddendaRecord>(Assert.Single(entry.Addenda));
        Assert.Equal("R03", returned.ReturnReasonCode);
        Assert.Equal("071000010000204", returned.OriginalEntryTraceNumber);
        Assert.Equal(entry.Detail.TraceNumber, returned.TraceNumber);
    }

    [Fact]
    public void ParsesANotificationOfChangeFile()
    {
        var file = Read(TestFiles.Read(TestFiles.Noc));

        var batch = Assert.Single(file.Batches);
        Assert.Equal("COR", batch.Header.StandardEntryClassCode);

        var entry = Assert.Single(batch.Entries);
        var noc = Assert.IsType<NotificationOfChangeAddendaRecord>(Assert.Single(entry.Addenda));
        Assert.Equal("C01", noc.ChangeCode);
        Assert.Equal("8400000099", noc.CorrectedData);
        Assert.Equal(0m, entry.Detail.Amount);
    }

    [Fact]
    public void SnapshotsTheOptionsWhenTheReaderIsCreated()
    {
        var options = new NachaReaderOptions { AllowShortRecords = true };
        var reader = new NachaFileReader(options);
        options.AllowShortRecords = false;

        var lines = TestFiles.Lines(TestFiles.PpdCredits).ToList();
        lines[0] = lines[0].TrimEnd();

        Assert.Equal(43427171, reader.Read(TestFiles.Join(lines)).Control.EntryHash);
    }

    // --- through a TextReader

    private static NachaFile ReadChunked(string content, int chunkSize, NachaReaderOptions? options = null)
    {
        using var reader = new ChunkedTextReader(content, chunkSize);
        return new NachaFileReader(options).Read(reader);
    }

    public static IEnumerable<object[]> ChunkSizesAndEndings()
    {
        foreach (var chunkSize in new[] { 1, 2, 3, 93, 94, 95, 96, 4096, 100_000 })
        {
            foreach (var ending in new[] { "\r\n", "\n", "\r" })
            {
                yield return new object[] { chunkSize, ending };
            }
        }
    }

    [Theory]
    [MemberData(nameof(ChunkSizesAndEndings))]
    public void ParsesTheSameFileInAnyChunkSize(int chunkSize, string ending)
    {
        var content = TestFiles.Join(TestFiles.Lines(TestFiles.MultiBatch), ending);

        var file = ReadChunked(content, chunkSize);

        Assert.Equal(TestFiles.RecordLines(TestFiles.MultiBatch), TestFiles.RawLines(file));
        Assert.Equal(new NachaFileReader().Read(content).FillerLineCount, file.FillerLineCount);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(94)]
    [InlineData(100_000)]
    public void ParsesAMixOfLineEndingsFromATextReader(int chunkSize)
    {
        var lines = TestFiles.RecordLines(TestFiles.CcdDebits);
        var breaks = new[] { "\r\n", "\n", "\r", "\n", "\r\n", "\r" };
        var content = string.Concat(lines.Take(6).Select((line, i) => line + breaks[i])) + lines[6];

        Assert.Equal(lines, TestFiles.RawLines(ReadChunked(content, chunkSize)));
    }

    [Theory]
    [InlineData(1)]
    [InlineData(94)]
    [InlineData(100_000)]
    public void ParsesTheSameFileWithoutATrailingNewlineFromATextReader(int chunkSize)
    {
        var content = string.Join("\n", TestFiles.Lines(TestFiles.PpdCredits));

        Assert.Equal(TestFiles.RecordLines(TestFiles.PpdCredits), TestFiles.RawLines(ReadChunked(content, chunkSize)));
    }

    [Theory]
    [InlineData(1)]
    [InlineData(94)]
    [InlineData(95)]
    [InlineData(100_000)]
    public void ParsesTheSameFileAsAFixedWidthStreamFromATextReader(int chunkSize)
    {
        var content = string.Concat(TestFiles.Lines(TestFiles.PpdCredits));

        var file = ReadChunked(content, chunkSize);

        Assert.Equal(TestFiles.RecordLines(TestFiles.PpdCredits), TestFiles.RawLines(file));
        Assert.Equal(new NachaFileReader().Read(content).FillerLineCount, file.FillerLineCount);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(94)]
    public void ThrowsOnAFixedWidthStreamThatIsNotAMultipleOf94FromATextReader(int chunkSize)
    {
        var content = string.Concat(TestFiles.Lines(TestFiles.PpdCredits)) + "9";

        var fromString = Assert.Throws<NachaParseException>(() => new NachaFileReader().Read(content));
        var fromReader = Assert.Throws<NachaParseException>(() => ReadChunked(content, chunkSize));

        Assert.Equal(fromString.Message, fromReader.Message);
        Assert.Equal(fromString.LineNumber, fromReader.LineNumber);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(94)]
    public void ThrowsOnABlankLineInTheMiddleFromATextReader(int chunkSize)
    {
        var lines = TestFiles.RecordLines(TestFiles.PpdCredits).ToList();
        lines.Insert(2, string.Empty);
        var content = string.Join("\r\n", lines);

        var fromString = Assert.Throws<NachaParseException>(() => new NachaFileReader().Read(content));
        var fromReader = Assert.Throws<NachaParseException>(() => ReadChunked(content, chunkSize));

        Assert.Equal(fromString.Message, fromReader.Message);
        Assert.Equal(fromString.LineNumber, fromReader.LineNumber);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(94)]
    public void AllowShortRecordsPadsAShortLineFromATextReader(int chunkSize)
    {
        var lines = TestFiles.Lines(TestFiles.PpdCredits).ToList();
        lines[0] = lines[0].TrimEnd();
        var content = TestFiles.Join(lines);

        var file = ReadChunked(content, chunkSize, new NachaReaderOptions { AllowShortRecords = true });

        Assert.Equal(43427171, file.Control.EntryHash);
    }

    [Fact]
    public void ThrowsOnEmptyContentFromATextReader()
    {
        var fromString = Fails(string.Empty);
        var fromReader = Assert.Throws<NachaParseException>(() => ReadChunked(string.Empty, 4096));

        Assert.Equal(fromString.Message, fromReader.Message);
    }

    [Fact]
    public void ReadsFromATextReader()
    {
        using var reader = new StringReader(TestFiles.Read(TestFiles.PpdCredits));
        Assert.Equal(1, new NachaFileReader().Read(reader).Control.BatchCount);
    }

    [Fact]
    public void ThrowsOnNullArguments()
    {
        var reader = new NachaFileReader();
        Assert.Throws<ArgumentNullException>(() => reader.Read((string)null!));
        Assert.Throws<ArgumentNullException>(() => reader.Read((TextReader)null!));
    }
}
