using Wrak.Nacha.Building;
using Wrak.Nacha.Records;

namespace Wrak.Nacha.UnitTests.Building;

public class BatchBuilder_AddEntry
{
    private static BatchBuilder Batch() =>
        new NachaFileBuilder("322271627", "BANK", "061000052", "CO", new DateTime(2026, 12, 3))
            .AddBatch(ServiceClassCode.MixedDebitsAndCredits, "PPD", "CO", "1840276395", "PAYROLL", new DateTime(2026, 12, 4), "06100005");

    [Fact]
    public void SplitsTheRoutingNumberIntoTheDfiAndTheCheckDigit()
    {
        var file = new NachaFileBuilder("322271627", "BANK", "061000052", "CO", new DateTime(2026, 12, 3));
        file.AddBatch(ServiceClassCode.MixedDebitsAndCredits, "PPD", "CO", "1840276395", "PAYROLL", new DateTime(2026, 12, 4), "06100005")
            .AddEntry(22, "322271627", "3310045512", 1250m, "MARISOL T DUARTE", "STAFF-07");

        var detail = file.Build().Batches[0].Entries[0].Detail;

        Assert.Equal("32227162", detail.ReceivingDfiIdentification);
        Assert.Equal('7', detail.CheckDigit);
        Assert.Equal("322271627", detail.RoutingNumber);
        Assert.Equal(22, detail.TransactionCode);
        Assert.Equal("3310045512", detail.DfiAccountNumber);
        Assert.Equal(1250m, detail.Amount);
        Assert.Equal("MARISOL T DUARTE", detail.ReceiverName);
        Assert.Equal("STAFF-07", detail.IdentificationNumber);
        Assert.Equal(string.Empty, detail.DiscretionaryData);
    }

    [Fact]
    public void DefaultsTheIdentificationNumberToBlank()
    {
        var file = new NachaFileBuilder("322271627", "BANK", "061000052", "CO", new DateTime(2026, 12, 3));
        file.AddBatch(ServiceClassCode.MixedDebitsAndCredits, "PPD", "CO", "1840276395", "PAYROLL", new DateTime(2026, 12, 4), "06100005")
            .AddEntry(22, "322271627", "3310045512", 1m, "NAME");

        Assert.Equal(string.Empty, file.Build().Batches[0].Entries[0].Detail.IdentificationNumber);
    }

    [Theory]
    [InlineData("")]
    [InlineData("12345678")]
    [InlineData("1234567890")]
    public void ThrowsWhenTheRoutingNumberIsNotNineCharacters(string routing)
    {
        var ex = Assert.Throws<ArgumentException>(() => Batch().AddEntry(22, routing, "1", 1m, "NAME"));

        Assert.Equal("routingNumber", ex.ParamName);
        Assert.DoesNotContain("12345678", ex.Message);
    }

    [Fact]
    public void ThrowsOnNullArguments()
    {
        var batch = Batch();

        Assert.Throws<ArgumentNullException>(() => batch.AddEntry(22, null!, "1", 1m, "NAME"));
        Assert.Throws<ArgumentNullException>(() => batch.AddEntry(22, "322271627", null!, 1m, "NAME"));
        Assert.Throws<ArgumentNullException>(() => batch.AddEntry(22, "322271627", "1", 1m, null!));
        Assert.Throws<ArgumentNullException>(() => batch.AddEntry(22, "322271627", "1", 1m, "NAME", null!));
    }

    [Fact]
    public void ThrowsOnNullOptions()
    {
        var batch = Batch();

        Assert.Throws<ArgumentNullException>(() => batch.WithCompanyDiscretionaryData(null!));
        Assert.Throws<ArgumentNullException>(() => batch.WithCompanyDescriptiveDate(null!));
    }
}
