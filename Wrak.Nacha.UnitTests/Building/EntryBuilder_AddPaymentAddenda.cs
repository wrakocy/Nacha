using Wrak.Nacha.Building;
using Wrak.Nacha.Records;

namespace Wrak.Nacha.UnitTests.Building;

public class EntryBuilder_AddPaymentAddenda
{
    private static EntryBuilder Entry(NachaFileBuilder file) =>
        file.AddBatch(ServiceClassCode.MixedDebitsAndCredits, "PPD", "CO", "1840276395", "PAYROLL", new DateTime(2026, 12, 4), "06100005")
            .AddEntry(22, "322271627", "3310045512", 1m, "NAME");

    private static NachaFileBuilder File() => new("322271627", "BANK", "061000052", "CO", new DateTime(2026, 12, 3));

    [Fact]
    public void AddsAddendaInOrder()
    {
        var file = File();
        Entry(file).AddPaymentAddenda("ONE").AddPaymentAddenda("TWO");

        var addenda = file.Build().Batches[0].Entries[0].Addenda;

        Assert.Equal(new[] { "ONE", "TWO" }, addenda.Cast<PaymentAddendaRecord>().Select(a => a.PaymentRelatedInformation));
    }

    [Fact]
    public void LeavesTheIndicatorOffWithoutAddenda()
    {
        var file = File();
        Entry(file);

        Assert.False(file.Build().Batches[0].Entries[0].Detail.AddendaRecordIndicator);
    }

    [Fact]
    public void KeepsTheDiscretionaryData()
    {
        var file = File();
        Entry(file).WithDiscretionaryData("S");

        Assert.Equal("S", file.Build().Batches[0].Entries[0].Detail.DiscretionaryData);
    }

    [Fact]
    public void ThrowsOnNull()
    {
        var entry = Entry(File());

        Assert.Throws<ArgumentNullException>(() => entry.AddPaymentAddenda(null!));
        Assert.Throws<ArgumentNullException>(() => entry.WithDiscretionaryData(null!));
    }
}
