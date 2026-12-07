using Wrak.Nacha.Records;
using Wrak.Nacha.Validation;

namespace Wrak.Nacha.UnitTests;

public class NachaFile_WithComputedControls
{
    public static IEnumerable<object[]> BalancedFixtures() =>
        TestFiles.BalancedFixtures.Select(name => new object[] { name });

    private static NachaFile Parse(string name) => NachaFile.Parse(TestFiles.Read(name));

    private static NachaFile Zeroed(NachaFile file)
    {
        var batches = file.Batches.Select(b => new Batch(
            b.Header,
            b.Entries,
            new BatchControlRecord(ServiceClassCode.MixedDebitsAndCredits, 0, 0, 0m, 0m, "X", b.Control.MessageAuthenticationCode, "00000000", 0)));

        return new NachaFile(file.Header, batches, new FileControlRecord(0, 0, 0, 0, 0m, 0m), 7);
    }

    [Theory]
    [MemberData(nameof(BalancedFixtures))]
    public void RecomputesZeroedControlsToTheFixtureControls(string fixture)
    {
        var original = Parse(fixture);

        var computed = Zeroed(original).WithComputedControls();

        Assert.Equal(original.Batches.Count, computed.Batches.Count);
        for (var i = 0; i < original.Batches.Count; i++)
        {
            var expected = original.Batches[i].Control;
            var actual = computed.Batches[i].Control;

            Assert.Equal(expected.ServiceClassCode, actual.ServiceClassCode);
            Assert.Equal(expected.EntryAddendaCount, actual.EntryAddendaCount);
            Assert.Equal(expected.EntryHash, actual.EntryHash);
            Assert.Equal(expected.TotalDebitAmount, actual.TotalDebitAmount);
            Assert.Equal(expected.TotalCreditAmount, actual.TotalCreditAmount);
            Assert.Equal(expected.CompanyIdentification, actual.CompanyIdentification);
            Assert.Equal(expected.MessageAuthenticationCode, actual.MessageAuthenticationCode);
            Assert.Equal(expected.OriginatingDfiIdentification, actual.OriginatingDfiIdentification);
            Assert.Equal(expected.BatchNumber, actual.BatchNumber);
        }

        var control = computed.Control;
        Assert.Equal(original.Control.BatchCount, control.BatchCount);
        Assert.Equal(original.Control.BlockCount, control.BlockCount);
        Assert.Equal(original.Control.EntryAddendaCount, control.EntryAddendaCount);
        Assert.Equal(original.Control.EntryHash, control.EntryHash);
        Assert.Equal(original.Control.TotalDebitAmount, control.TotalDebitAmount);
        Assert.Equal(original.Control.TotalCreditAmount, control.TotalCreditAmount);
    }

    [Theory]
    [MemberData(nameof(BalancedFixtures))]
    public void LeavesTheValidatorNothingToSayAboutControls(string fixture)
    {
        var errors = new NachaFileValidator().Validate(Zeroed(Parse(fixture)).WithComputedControls());

        Assert.DoesNotContain(errors, e => e.Code.ToString().StartsWith("Batch", StringComparison.Ordinal) && e.Code.ToString().EndsWith("Mismatch", StringComparison.Ordinal));
        Assert.DoesNotContain(errors, e => e.Code.ToString().StartsWith("File", StringComparison.Ordinal));
    }

    [Fact]
    public void ComputesEveryBatchOfAMultiBatchFile()
    {
        var original = Parse(TestFiles.MultiBatch);

        var computed = Zeroed(original).WithComputedControls();

        Assert.True(computed.Batches.Count > 1);
        Assert.Equal(original.Control.EntryHash, computed.Control.EntryHash);
        Assert.Equal(original.Control.BlockCount, computed.Control.BlockCount);
    }

    [Fact]
    public void LeavesHeadersEntriesAndNumbersAlone()
    {
        var original = Parse(TestFiles.PpdCredits);

        var computed = Zeroed(original).WithComputedControls();

        Assert.Same(original.Header, computed.Header);
        Assert.Same(original.Batches[0].Header, computed.Batches[0].Header);
        Assert.Equal(original.Batches[0].Entries.Select(e => e.Detail.TraceNumber), computed.Batches[0].Entries.Select(e => e.Detail.TraceNumber));
        Assert.Equal(original.Batches[0].Header.BatchNumber, computed.Batches[0].Control.BatchNumber);
    }

    [Fact]
    public void DropsTheSourceTextArtifacts()
    {
        var computed = Parse(TestFiles.PpdCredits).WithComputedControls();

        Assert.Null(computed.FillerLineCount);
        Assert.Null(computed.Control.RawLine);
        Assert.Null(computed.Control.LineNumber);
        Assert.Null(computed.Batches[0].Control.RawLine);
        Assert.Null(computed.Batches[0].Control.LineNumber);
    }

    [Fact]
    public void KeepsTheMessageAuthenticationCode()
    {
        var original = Parse(TestFiles.PpdCredits);
        var batch = original.Batches[0];
        var withMac = new Batch(batch.Header, batch.Entries, new BatchControlRecord(batch.Control.ServiceClassCode, 0, 0, 0m, 0m, batch.Control.CompanyIdentification, "MAC12345", batch.Control.OriginatingDfiIdentification, batch.Control.BatchNumber));
        var file = new NachaFile(original.Header, new[] { withMac }, original.Control);

        var computed = file.WithComputedControls();

        Assert.Equal("MAC12345", computed.Batches[0].Control.MessageAuthenticationCode);
    }

    [Fact]
    public void ComputesAnEmptyFile()
    {
        var original = Parse(TestFiles.PpdCredits);
        var file = new NachaFile(original.Header, null, new FileControlRecord(9, 9, 9, 9, 9m, 9m));

        var control = file.WithComputedControls().Control;

        Assert.Equal(0, control.BatchCount);
        Assert.Equal(1, control.BlockCount);
        Assert.Equal(0, control.EntryAddendaCount);
        Assert.Equal(0, control.EntryHash);
        Assert.Equal(0m, control.TotalDebitAmount);
        Assert.Equal(0m, control.TotalCreditAmount);
    }

    [Fact]
    public void DoesNotChangeTheOriginal()
    {
        var original = Parse(TestFiles.PpdCredits);

        var computed = original.WithComputedControls();

        Assert.NotSame(original, computed);
        Assert.NotNull(original.Control.RawLine);
        Assert.NotNull(original.FillerLineCount);
    }
}
