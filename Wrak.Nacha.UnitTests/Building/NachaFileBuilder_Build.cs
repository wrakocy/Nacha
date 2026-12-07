using Wrak.Nacha.Building;
using Wrak.Nacha.Records;
using Wrak.Nacha.Validation;
using Wrak.Nacha.Writing;
using static Wrak.Nacha.UnitTests.Building.BuilderTestSupport;

namespace Wrak.Nacha.UnitTests.Building;

public class NachaFileBuilder_Build
{
    private static readonly NachaWriterOptions Lf = new() { LineEnding = NachaLineEnding.Lf };

    public static IEnumerable<object[]> Rebuildable() => new[]
    {
        TestFiles.PpdPrenotes, TestFiles.PpdCredits, TestFiles.MultiBatch, TestFiles.CtxThreeAddenda,
        TestFiles.PpdPayrollMixed, TestFiles.PpdLedgerLoanCodes, TestFiles.PpdCreditsNoFiller,
    }.Select(name => new object[] { name });

    private static NachaFileBuilder Builder() =>
        new("322271627", "CASCADE TRUST CO", "061000052", "PINEWOOD DENTAL", new DateTime(2026, 12, 3, 14, 32, 45));

    private static BatchBuilder Batch(NachaFileBuilder builder, string sec = "PPD", string odfi = "06100005") =>
        builder.AddBatch(ServiceClassCode.MixedDebitsAndCredits, sec, "PINEWOOD DENTAL", "1840276395", "PAYROLL", new DateTime(2026, 12, 4), odfi);

    [Theory]
    [MemberData(nameof(Rebuildable))]
    public void RebuildsTheFixtureByteForByte(string fixture)
    {
        var text = TestFiles.Read(fixture);

        var rebuilt = Rebuild(NachaFile.Parse(text));

        Assert.Equal(text, rebuilt.ToNachaString(Lf));
    }

    [Theory]
    [MemberData(nameof(Rebuildable))]
    public void BuildsFilesThatValidateLikeTheFixture(string fixture)
    {
        var rebuilt = Rebuild(NachaFile.Parse(TestFiles.Read(fixture)));

        Assert.Empty(new NachaFileValidator().Validate(rebuilt));
    }

    [Fact]
    public void BuildsTheBadRoutingFixtureWithTheSameRoutingError()
    {
        var rebuilt = Rebuild(NachaFile.Parse(TestFiles.Read(TestFiles.PpdCreditsBadRouting)));

        var errors = new NachaFileValidator().Validate(rebuilt);

        Assert.Equal(TestFiles.Read(TestFiles.PpdCreditsBadRouting), rebuilt.ToNachaString(Lf));
        Assert.All(errors, e => Assert.Equal(NachaValidationCode.InvalidRoutingNumber, e.Code));
        Assert.NotEmpty(errors);
    }

    [Fact]
    public void SetsTheHeaderConstantsAndDefaults()
    {
        var header = Builder().Build().Header;

        Assert.Equal(1, header.PriorityCode);
        Assert.Equal(94, header.RecordSize);
        Assert.Equal(10, header.BlockingFactor);
        Assert.Equal('1', header.FormatCode);
        Assert.Equal('A', header.FileIdModifier);
        Assert.Equal(string.Empty, header.ReferenceCode);
        Assert.Equal("322271627", header.ImmediateDestination);
        Assert.Equal("CASCADE TRUST CO", header.ImmediateDestinationName);
        Assert.Equal("061000052", header.ImmediateOrigin);
        Assert.Equal("PINEWOOD DENTAL", header.ImmediateOriginName);
    }

    [Fact]
    public void TakesTheDateAndTheTimeToTheMinuteFromTheCreationValue()
    {
        var header = Builder().Build().Header;

        Assert.Equal(new DateTime(2026, 12, 3), header.FileCreationDate);
        Assert.Equal(new TimeSpan(14, 32, 0), header.FileCreationTime);
    }

    [Fact]
    public void UsesTheModifierAndReferenceCodeWhenGiven()
    {
        var header = Builder().WithFileIdModifier('B').WithReferenceCode("REF1").Build().Header;

        Assert.Equal('B', header.FileIdModifier);
        Assert.Equal("REF1", header.ReferenceCode);
    }

    [Fact]
    public void NumbersBatchesFromOne()
    {
        var builder = Builder();
        Batch(builder);
        Batch(builder);
        Batch(builder);

        var file = builder.Build();

        Assert.Equal(new[] { 1, 2, 3 }, file.Batches.Select(b => b.Header.BatchNumber));
        Assert.Equal(new[] { 1, 2, 3 }, file.Batches.Select(b => b.Control.BatchNumber));
    }

    [Fact]
    public void RunsTheTraceSequenceThroughTheWholeFile()
    {
        var builder = Builder();
        var first = Batch(builder, odfi: "06100005");
        first.AddEntry(22, "322271627", "111", 1m, "ONE");
        first.AddEntry(22, "322271627", "222", 2m, "TWO");
        var second = Batch(builder, odfi: "01100001");
        second.AddEntry(22, "322271627", "333", 3m, "THREE");

        var traces = builder.Build().Batches.SelectMany(b => b.Entries).Select(e => e.Detail.TraceNumber);

        Assert.Equal(new[] { "061000050000001", "061000050000002", "011000010000003" }, traces);
    }

    [Fact]
    public void SetsAddendaIndicatorsAndSequenceNumbers()
    {
        var builder = Builder();
        var batch = Batch(builder);
        batch.AddEntry(22, "322271627", "111", 1m, "ONE");
        batch.AddEntry(22, "322271627", "222", 2m, "TWO").AddPaymentAddenda("FIRST").AddPaymentAddenda("SECOND");

        var entries = builder.Build().Batches[0].Entries;

        Assert.False(entries[0].Detail.AddendaRecordIndicator);
        Assert.Empty(entries[0].Addenda);
        Assert.True(entries[1].Detail.AddendaRecordIndicator);

        var addenda = entries[1].Addenda.Cast<PaymentAddendaRecord>().ToList();
        Assert.Equal(new[] { 1, 2 }, addenda.Select(a => a.AddendaSequenceNumber));
        Assert.All(addenda, a => Assert.Equal(2, a.EntryDetailSequenceNumber));
        Assert.Equal(new[] { "FIRST", "SECOND" }, addenda.Select(a => a.PaymentRelatedInformation));
    }

    [Fact]
    public void SetsTheNumberOfAddendaRecordsOnlyForCtx()
    {
        var builder = Builder();
        Batch(builder, "CTX").AddEntry(22, "322271627", "111", 1m, "ONE").AddPaymentAddenda("A").AddPaymentAddenda("B");
        Batch(builder, "PPD").AddEntry(22, "322271627", "222", 2m, "TWO").AddPaymentAddenda("A");

        var batches = builder.Build().Batches;

        Assert.Equal(2, batches[0].Entries[0].Detail.NumberOfAddendaRecords);
        Assert.Null(batches[1].Entries[0].Detail.NumberOfAddendaRecords);
    }

    [Fact]
    public void ComputesEveryControlRecord()
    {
        var builder = Builder();
        var batch = Batch(builder);
        batch.AddEntry(22, "322271627", "111", 10.25m, "ONE");
        batch.AddEntry(27, "021000021", "222", 4.75m, "TWO");

        var file = builder.Build();

        Assert.Equal(2, file.Batches[0].Control.EntryAddendaCount);
        Assert.Equal(10.25m, file.Batches[0].Control.TotalCreditAmount);
        Assert.Equal(4.75m, file.Batches[0].Control.TotalDebitAmount);
        Assert.Equal(1, file.Control.BatchCount);
        Assert.Equal(1, file.Control.BlockCount);
        Assert.Null(file.FillerLineCount);
    }

    [Fact]
    public void BuildsAnEmptyFile()
    {
        var file = Builder().Build();

        Assert.Empty(file.Batches);
        Assert.Equal(0, file.Control.BatchCount);
    }

    [Fact]
    public void KeepsTheBatchHeaderOptions()
    {
        var builder = Builder();
        Batch(builder).WithCompanyDiscretionaryData("DATA").WithCompanyDescriptiveDate("DEC 4").WithOriginatorStatusCode('2');

        var header = builder.Build().Batches[0].Header;

        Assert.Equal("DATA", header.CompanyDiscretionaryData);
        Assert.Equal("DEC 4", header.CompanyDescriptiveDate);
        Assert.Equal('2', header.OriginatorStatusCode);
        Assert.Equal(string.Empty, header.SettlementDate);
    }

    [Fact]
    public void DoesNotRecomputeTheCheckDigit()
    {
        var builder = Builder();
        Batch(builder).AddEntry(22, "322271620", "111", 1m, "ONE");

        var detail = builder.Build().Batches[0].Entries[0].Detail;

        Assert.Equal("32227162", detail.ReceivingDfiIdentification);
        Assert.Equal('0', detail.CheckDigit);
    }

    [Fact]
    public void CanBeBuiltAgainAndIsNotChangedByBuilding()
    {
        var builder = Builder();
        Batch(builder).AddEntry(22, "322271627", "111", 1m, "ONE");

        var first = builder.Build().ToNachaString();
        var second = builder.Build().ToNachaString();

        Assert.Equal(first, second);
        Assert.Equal("061000050000001", builder.Build().Batches[0].Entries[0].Detail.TraceNumber);
    }

    [Fact]
    public void PicksUpEntriesAddedAfterABuild()
    {
        var builder = Builder();
        var batch = Batch(builder);
        batch.AddEntry(22, "322271627", "111", 1m, "ONE");
        builder.Build();

        batch.AddEntry(22, "322271627", "222", 2m, "TWO");

        Assert.Equal(2, builder.Build().Batches[0].Entries.Count);
    }

    [Fact]
    public void WritesWhatItBuildsWithoutFormatChecks()
    {
        var builder = Builder();
        Batch(builder).AddEntry(22, "322271627", "AB\nCD", 1m, "ONE");

        var file = builder.Build();

        Assert.Throws<NachaWriteException>(() => file.ToNachaString());
    }
}
