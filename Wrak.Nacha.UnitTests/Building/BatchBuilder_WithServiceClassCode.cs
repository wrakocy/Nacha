using Wrak.Nacha.Building;
using Wrak.Nacha.Records;

namespace Wrak.Nacha.UnitTests.Building;

public class BatchBuilder_WithServiceClassCode
{
    private static readonly DateTime Now = new(2026, 12, 3);

    private static NachaFileBuilder Builder() =>
        new NachaFileBuilder("322271627", "BANK", "061000052", "CO", Now).WithOriginatingDfiIdentification("06100005");

    [Fact]
    public void BeatsTheDerivedValueInTheHeaderAndTheControl()
    {
        var builder = Builder();
        builder.AddBatch(StandardEntryClass.Ppd, "CO", "1", "PAYROLL", Now)
            .WithServiceClassCode(ServiceClassCode.CreditsOnly)
            .WithEntry(TransactionCode.CheckingDebit, "322271627", "111", 1m, "ONE");

        var batch = builder.Build().Batches[0];

        Assert.Equal(ServiceClassCode.CreditsOnly, batch.Header.ServiceClassCode);
        Assert.Equal(ServiceClassCode.CreditsOnly, batch.Control.ServiceClassCode);
    }

    [Fact]
    public void BeatsTheValuePassedToTheLongForm()
    {
        var builder = Builder();
        builder.AddBatch(ServiceClassCode.MixedDebitsAndCredits, StandardEntryClass.Ppd, "CO", "1", "PAYROLL", Now, "06100005")
            .WithServiceClassCode(ServiceClassCode.DebitsOnly);

        Assert.Equal(ServiceClassCode.DebitsOnly, builder.Build().Batches[0].Header.ServiceClassCode);
    }

    [Fact]
    public void ReturnsTheBatchBuilder()
    {
        var batch = Builder().AddBatch(StandardEntryClass.Ppd, "CO", "1", "PAYROLL", Now);

        Assert.Same(batch, batch.WithServiceClassCode(ServiceClassCode.CreditsOnly));
    }
}
