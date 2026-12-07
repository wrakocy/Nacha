using Wrak.Nacha.Building;
using Wrak.Nacha.Records;

namespace Wrak.Nacha.UnitTests.Building;

public class BatchBuilder_Build
{
    private static BatchBuilder TwoEntryBatch()
    {
        var batch = new NachaFileBuilder("322271627", "BANK", "061000052", "CO", new DateTime(2026, 12, 3))
            .AddBatch(ServiceClassCode.MixedDebitsAndCredits, "PPD", "CO", "1840276395", "PAYROLL", new DateTime(2026, 12, 4), "06100005");
        batch.AddEntry(22, "322271627", "111", 1m, "ONE");
        batch.AddEntry(22, "322271627", "222", 2m, "TWO");

        return batch;
    }

    [Fact]
    public void NumbersTheLastAllowedEntry()
    {
        var sequence = 9_999_997;

        var built = TwoEntryBatch().Build(1, ref sequence);

        Assert.Equal(9_999_999, sequence);
        Assert.Equal("061000059999999", built.Entries[1].Detail.TraceNumber);
    }

    [Fact]
    public void ThrowsWhenTheTraceSequenceWouldPassTheLimit()
    {
        var sequence = 9_999_998;

        var ex = Assert.Throws<ArgumentException>(() => TwoEntryBatch().Build(1, ref sequence));

        Assert.Contains("7-digit", ex.Message);
    }

    [Fact]
    public void ThrowsOnTheFirstEntryWhenTheSequenceIsAlreadyAtTheLimit()
    {
        var sequence = 9_999_999;

        Assert.Throws<ArgumentException>(() => TwoEntryBatch().Build(2, ref sequence));
    }
}
