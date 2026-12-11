using Wrak.Nacha.Building;
using Wrak.Nacha.Records;
using Wrak.Nacha.Validation;

namespace Wrak.Nacha.UnitTests.Building;

public class NachaFileBuilder_WithBatch
{
    private static readonly DateTime Now = new(2026, 12, 3, 14, 32, 0);
    private static readonly DateTime Effective = new(2026, 12, 4);

    private static NachaFileBuilder Builder() =>
        new NachaFileBuilder("322271627", "CASCADE TRUST CO", "061000052", "PINEWOOD DENTAL", Now)
            .WithOriginatingDfiIdentification("06100005");

    [Fact]
    public void ReturnsTheFileBuilderAndRunsConfigure()
    {
        var builder = Builder();
        var ran = false;

        var result = builder.WithBatch(StandardEntryClass.Ppd, "CO", "1", "PAYROLL", Effective, batch =>
        {
            ran = true;
            batch.WithEntry(TransactionCode.CheckingCredit, "322271627", "111", 1m, "ONE");
        });

        Assert.Same(builder, result);
        Assert.True(ran);
        Assert.Single(builder.Build().Batches[0].Entries);
    }

    [Fact]
    public void ThrowsOnNullConfigure()
    {
        var ex = Assert.Throws<ArgumentNullException>(() => Builder().WithBatch(StandardEntryClass.Ppd, "CO", "1", "PAYROLL", Effective, null!));

        Assert.Equal("configure", ex.ParamName);
    }

    [Fact]
    public void ThrowsOnNullArguments()
    {
        var builder = Builder();

        Assert.Throws<ArgumentNullException>(() => builder.WithBatch(null!, "N", "I", "D", Effective, _ => { }));
        Assert.Throws<ArgumentNullException>(() => builder.WithBatch("PPD", null!, "I", "D", Effective, _ => { }));
        Assert.Throws<ArgumentNullException>(() => builder.WithBatch("PPD", "N", null!, "D", Effective, _ => { }));
        Assert.Throws<ArgumentNullException>(() => builder.WithBatch("PPD", "N", "I", null!, Effective, _ => { }));
    }

    [Fact]
    public void LeavesNoBatchBehindWhenConfigureThrows()
    {
        var builder = Builder();

        Assert.Throws<InvalidOperationException>(() => builder.WithBatch(StandardEntryClass.Ppd, "CO", "1", "PAYROLL", Effective, _ => throw new InvalidOperationException()));

        Assert.Empty(builder.Build().Batches);
    }

    [Fact]
    public void BuildsTheReadmeSampleLikeTheStepByStepStyleAndValidatesClean()
    {
        var scoped = new NachaFileBuilder(
                immediateDestination: "322271627",
                immediateDestinationName: "CASCADE TRUST CO",
                immediateOrigin: "061000052",
                immediateOriginName: "PINEWOOD DENTAL",
                fileCreation: Now)
            .WithOriginatingDfiIdentification("06100005")
            .WithBatch(
                standardEntryClassCode: StandardEntryClass.Ppd,
                companyName: "PINEWOOD DENTAL",
                companyIdentification: "1840276395",
                companyEntryDescription: "PAYROLL",
                effectiveEntryDate: Effective,
                configure: batch => batch
                    .WithServiceClassCode(ServiceClassCode.CreditsOnly)
                    .WithEntry(
                        transactionCode: TransactionCode.CheckingCredit,
                        routingNumber: "322271627",
                        dfiAccountNumber: "3310045512",
                        amount: 1250.00m,
                        receiverName: "MARISOL T DUARTE",
                        identificationNumber: "STAFF-07")
                    .WithEntry(
                        transactionCode: TransactionCode.SavingsCredit,
                        routingNumber: "091000019",
                        dfiAccountNumber: "3310045598",
                        amount: 987.65m,
                        receiverName: "GRAHAM E OYELARAN",
                        identificationNumber: "STAFF-12",
                        configure: entry => entry.AddPaymentAddenda("BONUS")))
            .Build();

        var stepByStep = new NachaFileBuilder("322271627", "CASCADE TRUST CO", "061000052", "PINEWOOD DENTAL", Now);
        var oldBatch = stepByStep.AddBatch(ServiceClassCode.CreditsOnly, "PPD", "PINEWOOD DENTAL", "1840276395", "PAYROLL", Effective, "06100005");
        oldBatch.AddEntry(22, "322271627", "3310045512", 1250.00m, "MARISOL T DUARTE", "STAFF-07");
        oldBatch.AddEntry(32, "091000019", "3310045598", 987.65m, "GRAHAM E OYELARAN", "STAFF-12").AddPaymentAddenda("BONUS");

        Assert.Equal(stepByStep.Build().ToNachaString(), scoped.ToNachaString());
        Assert.Empty(new NachaFileValidator().Validate(scoped));
    }
}
