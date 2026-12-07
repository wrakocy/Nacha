using Wrak.Nacha.Parsing;
using Wrak.Nacha.Records;
using Wrak.Nacha.Writing;

namespace Wrak.Nacha.UnitTests;

public class NachaFile_ToNachaString
{
    private static readonly NachaWriterOptions Lf = new() { LineEnding = NachaLineEnding.Lf };

    public static IEnumerable<object[]> ParseableFixtures() =>
        TestFiles.ParseableFixtures.Select(name => new object[] { name });

    [Theory]
    [MemberData(nameof(ParseableFixtures))]
    public void ReproducesEveryFixtureByteForByte(string fixture)
    {
        var text = TestFiles.Read(fixture);

        Assert.Equal(text, NachaFile.Parse(text).ToNachaString(Lf));
    }

    [Fact]
    public void WritesCrLfByDefault()
    {
        var text = NachaFile.Parse(TestFiles.Read(TestFiles.PpdCredits)).ToNachaString();

        Assert.Equal(TestFiles.Read(TestFiles.PpdCredits).Replace("\n", "\r\n"), text);
    }

    [Fact]
    public void NormalizesCrLfInput()
    {
        var canonical = TestFiles.Read(TestFiles.CcdDebits);

        Assert.Equal(canonical, NachaFile.Parse(canonical.Replace("\n", "\r\n")).ToNachaString(Lf));
    }

    [Fact]
    public void NormalizesMissingTrailingNewline()
    {
        var canonical = TestFiles.Read(TestFiles.CcdDebits);

        Assert.Equal(canonical, NachaFile.Parse(canonical.TrimEnd('\n')).ToNachaString(Lf));
    }

    [Fact]
    public void NormalizesMissingFiller()
    {
        var canonical = TestFiles.Read(TestFiles.PpdCredits);
        var withoutFiller = TestFiles.Join(TestFiles.RecordLines(TestFiles.PpdCredits));

        Assert.Equal(canonical, NachaFile.Parse(withoutFiller).ToNachaString(Lf));
    }

    [Fact]
    public void NormalizesExtraFiller()
    {
        var canonical = TestFiles.Read(TestFiles.PpdCredits);
        var extra = TestFiles.Join(TestFiles.Lines(TestFiles.PpdCredits).Concat(Enumerable.Repeat(new string('9', 94), 10)));

        Assert.Equal(canonical, NachaFile.Parse(extra).ToNachaString(Lf));
    }

    [Fact]
    public void NormalizesShortRecords()
    {
        var canonical = TestFiles.Read(TestFiles.PpdCredits);
        var trimmed = TestFiles.Join(TestFiles.Lines(TestFiles.PpdCredits).Select(l => l.TrimEnd()));

        var file = NachaFile.Parse(trimmed, new NachaReaderOptions { AllowShortRecords = true });

        Assert.Equal(canonical, file.ToNachaString(Lf));
    }

    [Fact]
    public void NormalizesTextWithNoLineBreaks()
    {
        var canonical = TestFiles.Read(TestFiles.PpdCredits);

        Assert.Equal(canonical, NachaFile.Parse(canonical.Replace("\n", string.Empty)).ToNachaString(Lf));
    }

    [Fact]
    public void NormalizesALeftJustifiedImmediateDestination()
    {
        var canonical = TestFiles.Read(TestFiles.PpdCredits);
        var lines = TestFiles.Lines(TestFiles.PpdCredits);
        lines[0] = TestFiles.Put(lines[0], 4, "322271627 ");

        Assert.Equal(canonical, NachaFile.Parse(TestFiles.Join(lines)).ToNachaString(Lf));
    }

    [Fact]
    public void WritesAFileBuiltFromConstructorsLikeTheFixture()
    {
        var header = new FileHeaderRecord(1, "322271627", "061000052", new DateTime(2023, 11, 8), new TimeSpan(14, 32, 0), 'A', 94, 10, '1', "CASCADE TRUST CO", "PINEWOOD DENTAL", string.Empty);
        var batchHeader = new BatchHeaderRecord(ServiceClassCode.CreditsOnly, "PINEWOOD DENTAL", string.Empty, "1840276395", "PPD", "PAYROLL", string.Empty, new DateTime(2023, 11, 10), string.Empty, '1', "06100005", 1);
        var entries = new[]
        {
            new Entry(new EntryDetailRecord(22, "32227162", '7', "3310045512", 1250.00m, "STAFF-07", "MARISOL T DUARTE", string.Empty, false, "061000050000001")),
            new Entry(new EntryDetailRecord(32, "09100001", '9', "3310045598", 987.65m, "STAFF-12", "GRAHAM E OYELARAN", string.Empty, false, "061000050000002")),
            new Entry(new EntryDetailRecord(22, "02100008", '9', "3310046001", 400.12m, "STAFF-19", "PRIYA V NAIRBAUM", string.Empty, false, "061000050000003")),
        };
        var batch = new Batch(batchHeader, entries, new BatchControlRecord(ServiceClassCode.CreditsOnly, 0, 0, 0m, 0m, "1840276395", string.Empty, "06100005", 1));
        var file = new NachaFile(header, new[] { batch }, new FileControlRecord(0, 0, 0, 0, 0m, 0m)).WithComputedControls();

        Assert.Equal(TestFiles.Read(TestFiles.PpdCredits), file.ToNachaString(Lf));
    }

    [Fact]
    public void ThrowsWhenARecordCannotBeWritten()
    {
        var parsed = NachaFile.Parse(TestFiles.Read(TestFiles.PpdCredits));
        var header = parsed.Header;
        var bad = new FileHeaderRecord(header.PriorityCode, header.ImmediateDestination, header.ImmediateOrigin, header.FileCreationDate, header.FileCreationTime, header.FileIdModifier, header.RecordSize, header.BlockingFactor, header.FormatCode, "BAD\tNAME", header.ImmediateOriginName, header.ReferenceCode);
        var file = new NachaFile(bad, parsed.Batches, parsed.Control);

        var ex = Assert.Throws<NachaWriteException>(() => file.ToNachaString());

        Assert.Equal(1, ex.LineNumber);
        Assert.DoesNotContain("BAD", ex.Message);
    }
}
