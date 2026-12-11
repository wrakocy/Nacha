using Wrak.Nacha.Building;
using Wrak.Nacha.Records;

namespace Wrak.Nacha.UnitTests.Building;

public class BatchBuilder_WithOriginatingDfiIdentification
{
    private static readonly DateTime Now = new(2026, 12, 3);

    private static NachaFileBuilder Builder() => new("322271627", "BANK", "061000052", "CO", Now);

    [Fact]
    public void BeatsTheFileDefaultAndStartsTheTraceNumbers()
    {
        var builder = Builder().WithOriginatingDfiIdentification("99999999");
        builder.AddBatch(StandardEntryClass.Ppd, "CO", "1", "PAYROLL", Now)
            .WithOriginatingDfiIdentification("01100001")
            .WithEntry(22, "322271627", "111", 1m, "ONE");

        var batch = builder.Build().Batches[0];

        Assert.Equal("01100001", batch.Header.OriginatingDfiIdentification);
        Assert.Equal("01100001", batch.Control.OriginatingDfiIdentification);
        Assert.Equal("011000010000001", batch.Entries[0].Detail.TraceNumber);
    }

    [Fact]
    public void BeatsTheValuePassedToTheLongForm()
    {
        var builder = Builder();
        builder.AddBatch(ServiceClassCode.MixedDebitsAndCredits, StandardEntryClass.Ppd, "CO", "1", "PAYROLL", Now, "06100005")
            .WithOriginatingDfiIdentification("01100001");

        Assert.Equal("01100001", builder.Build().Batches[0].Header.OriginatingDfiIdentification);
    }

    [Fact]
    public void ThrowsOnNull()
    {
        var batch = Builder().AddBatch(StandardEntryClass.Ppd, "CO", "1", "PAYROLL", Now);

        Assert.Throws<ArgumentNullException>(() => batch.WithOriginatingDfiIdentification(null!));
    }
}
