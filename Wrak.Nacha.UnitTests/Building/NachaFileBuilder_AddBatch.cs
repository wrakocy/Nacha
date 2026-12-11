using Wrak.Nacha.Building;
using Wrak.Nacha.Records;

namespace Wrak.Nacha.UnitTests.Building;

public class NachaFileBuilder_AddBatch
{
    private static readonly DateTime Now = new(2026, 12, 3);

    private static NachaFileBuilder Builder() => new("322271627", "BANK", "061000052", "CO", Now);

    [Fact]
    public void LongFormThrowsOnNullArguments()
    {
        var builder = new NachaFileBuilder("A", "B", "C", "D", Now);
        var code = ServiceClassCode.MixedDebitsAndCredits;

        Assert.Throws<ArgumentNullException>(() => builder.AddBatch(code, null!, "N", "I", "D", Now, "O"));
        Assert.Throws<ArgumentNullException>(() => builder.AddBatch(code, "PPD", null!, "I", "D", Now, "O"));
        Assert.Throws<ArgumentNullException>(() => builder.AddBatch(code, "PPD", "N", null!, "D", Now, "O"));
        Assert.Throws<ArgumentNullException>(() => builder.AddBatch(code, "PPD", "N", "I", null!, Now, "O"));
        Assert.Throws<ArgumentNullException>(() => builder.AddBatch(code, "PPD", "N", "I", "D", Now, null!));
    }

    [Fact]
    public void ShortFormThrowsOnNullArguments()
    {
        var builder = new NachaFileBuilder("A", "B", "C", "D", Now);

        Assert.Throws<ArgumentNullException>(() => builder.AddBatch(null!, "N", "I", "D", Now));
        Assert.Throws<ArgumentNullException>(() => builder.AddBatch("PPD", null!, "I", "D", Now));
        Assert.Throws<ArgumentNullException>(() => builder.AddBatch("PPD", "N", null!, "D", Now));
        Assert.Throws<ArgumentNullException>(() => builder.AddBatch("PPD", "N", "I", null!, Now));
    }

    [Fact]
    public void ShortFormUsesTheFileOdfiAndDerivesTheServiceClass()
    {
        var builder = Builder().WithOriginatingDfiIdentification("06100005");
        builder.AddBatch(StandardEntryClass.Ppd, "CO", "1840276395", "PAYROLL", new DateTime(2026, 12, 4))
            .AddEntry(TransactionCode.CheckingCredit, "322271627", "111", 1m, "ONE");

        var batch = builder.Build().Batches[0];

        Assert.Equal("06100005", batch.Header.OriginatingDfiIdentification);
        Assert.Equal("06100005", batch.Control.OriginatingDfiIdentification);
        Assert.Equal("061000050000001", batch.Entries[0].Detail.TraceNumber);
        Assert.Equal(ServiceClassCode.CreditsOnly, batch.Header.ServiceClassCode);
        Assert.Equal(ServiceClassCode.CreditsOnly, batch.Control.ServiceClassCode);
    }

    [Fact]
    public void NamedArgumentsOfTheLongFormStillBindToTheLongOverload()
    {
        var builder = Builder().WithOriginatingDfiIdentification("99999999");

        builder.AddBatch(
            serviceClassCode: ServiceClassCode.CreditsOnly,
            standardEntryClassCode: "PPD",
            companyName: "CO",
            companyIdentification: "1840276395",
            companyEntryDescription: "PAYROLL",
            effectiveEntryDate: new DateTime(2026, 12, 4),
            originatingDfiIdentification: "06100005")
            .AddEntry(TransactionCode.CheckingDebit, "322271627", "111", 1m, "ONE");

        var batch = builder.Build().Batches[0];

        Assert.Equal(ServiceClassCode.CreditsOnly, batch.Header.ServiceClassCode);
        Assert.Equal("06100005", batch.Header.OriginatingDfiIdentification);
    }

    [Fact]
    public void ShortFormWritesTheSameBytesAsTheLongForm()
    {
        var shortForm = Builder().WithOriginatingDfiIdentification("06100005");
        shortForm.AddBatch(StandardEntryClass.Ppd, "CO", "1840276395", "PAYROLL", new DateTime(2026, 12, 4))
            .AddEntry(TransactionCode.CheckingCredit, "322271627", "111", 1m, "ONE");

        var longForm = Builder();
        longForm.AddBatch(ServiceClassCode.CreditsOnly, StandardEntryClass.Ppd, "CO", "1840276395", "PAYROLL", new DateTime(2026, 12, 4), "06100005")
            .AddEntry(TransactionCode.CheckingCredit, "322271627", "111", 1m, "ONE");

        Assert.Equal(longForm.Build().ToNachaString(), shortForm.Build().ToNachaString());
    }

    [Fact]
    public void TruncatesTheEffectiveEntryDateOnBothForms()
    {
        var builder = Builder().WithOriginatingDfiIdentification("06100005");
        var effective = new DateTime(2026, 12, 4, 15, 45, 10);
        builder.AddBatch(StandardEntryClass.Ppd, "CO", "1", "PAYROLL", effective);
        builder.AddBatch(ServiceClassCode.MixedDebitsAndCredits, StandardEntryClass.Ppd, "CO", "1", "PAYROLL", effective, "06100005");

        var batches = builder.Build().Batches;

        Assert.Equal(new DateTime(2026, 12, 4), batches[0].Header.EffectiveEntryDate);
        Assert.Equal(new DateTime(2026, 12, 4), batches[1].Header.EffectiveEntryDate);
        Assert.NotEmpty(builder.Build().ToNachaString());
    }
}
