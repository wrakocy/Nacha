using Wrak.Nacha.Building;
using Wrak.Nacha.Records;

namespace Wrak.Nacha.UnitTests.Building;

public class NachaFileBuilder_WithOriginatingDfiIdentification
{
    private static readonly DateTime Now = new(2026, 12, 3);

    private static NachaFileBuilder Builder() => new("322271627", "BANK", "061000052", "CO", Now);

    [Fact]
    public void IsUsedByEveryBatch()
    {
        var builder = Builder().WithOriginatingDfiIdentification("06100005");
        builder.AddBatch(StandardEntryClass.Ppd, "CO", "1", "PAYROLL", Now).AddEntry(22, "322271627", "111", 1m, "ONE");
        builder.AddBatch(StandardEntryClass.Ppd, "CO", "1", "PAYROLL", Now).AddEntry(22, "322271627", "222", 1m, "TWO");

        var batches = builder.Build().Batches;

        Assert.All(batches, b => Assert.Equal("06100005", b.Header.OriginatingDfiIdentification));
        Assert.Equal(new[] { "061000050000001", "061000050000002" }, batches.SelectMany(b => b.Entries).Select(e => e.Detail.TraceNumber));
    }

    [Fact]
    public void IsBeatenByABatchOverride()
    {
        var builder = Builder().WithOriginatingDfiIdentification("06100005");
        builder.AddBatch(StandardEntryClass.Ppd, "CO", "1", "PAYROLL", Now).AddEntry(22, "322271627", "111", 1m, "ONE");
        builder.AddBatch(StandardEntryClass.Ppd, "CO", "1", "PAYROLL", Now)
            .WithOriginatingDfiIdentification("01100001")
            .AddEntry(22, "322271627", "222", 1m, "TWO");

        var batches = builder.Build().Batches;

        Assert.Equal("06100005", batches[0].Header.OriginatingDfiIdentification);
        Assert.Equal("01100001", batches[1].Header.OriginatingDfiIdentification);
        Assert.Equal("01100001", batches[1].Control.OriginatingDfiIdentification);
        Assert.Equal("011000010000002", batches[1].Entries[0].Detail.TraceNumber);
    }

    [Fact]
    public void ReturnsTheBuilder()
    {
        var builder = Builder();

        Assert.Same(builder, builder.WithOriginatingDfiIdentification("06100005"));
    }

    [Fact]
    public void ThrowsOnNull()
    {
        Assert.Throws<ArgumentNullException>(() => Builder().WithOriginatingDfiIdentification(null!));
    }
}
