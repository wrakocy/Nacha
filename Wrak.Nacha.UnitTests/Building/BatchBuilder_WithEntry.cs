using Wrak.Nacha.Building;
using Wrak.Nacha.Records;

namespace Wrak.Nacha.UnitTests.Building;

public class BatchBuilder_WithEntry
{
    private static readonly DateTime Now = new(2026, 12, 3);

    private static BatchBuilder Batch() =>
        new NachaFileBuilder("322271627", "BANK", "061000052", "CO", Now)
            .AddBatch(ServiceClassCode.MixedDebitsAndCredits, "PPD", "CO", "1840276395", "PAYROLL", Now, "06100005");

    private static Batch BuiltBatch(BatchBuilder batch)
    {
        var sequence = 0;

        return batch.Build(1, ref sequence, "06100005");
    }

    [Fact]
    public void ChainsAndReturnsTheBatchBuilder()
    {
        var batch = Batch();

        var result = batch
            .WithEntry(TransactionCode.CheckingCredit, "322271627", "111", 1m, "ONE")
            .WithEntry(TransactionCode.CheckingCredit, "322271627", "222", 2m, "TWO");

        Assert.Same(batch, result);
        Assert.Equal(2, BuiltBatch(batch).Entries.Count);
    }

    [Fact]
    public void ConfigureAddsAddendaWithTheRightIndicatorAndSequence()
    {
        var batch = Batch()
            .WithEntry(22, "322271627", "111", 1m, "ONE")
            .WithEntry(22, "322271627", "222", 2m, "TWO", "ID-2", entry => entry.AddPaymentAddenda("A").AddPaymentAddenda("B"));

        var entries = BuiltBatch(batch).Entries;

        Assert.False(entries[0].Detail.AddendaRecordIndicator);
        Assert.True(entries[1].Detail.AddendaRecordIndicator);
        Assert.Equal("ID-2", entries[1].Detail.IdentificationNumber);
        Assert.Equal(new[] { 1, 2 }, entries[1].Addenda.Cast<PaymentAddendaRecord>().Select(a => a.AddendaSequenceNumber));
        Assert.All(entries[1].Addenda.Cast<PaymentAddendaRecord>(), a => Assert.Equal(2, a.EntryDetailSequenceNumber));
    }

    [Fact]
    public void DefaultsTheIdentificationNumberToBlank()
    {
        var detail = BuiltBatch(Batch().WithEntry(22, "322271627", "111", 1m, "ONE")).Entries[0].Detail;

        Assert.Equal(string.Empty, detail.IdentificationNumber);
    }

    [Fact]
    public void ConfigureCanBePassedByNameWithoutAnIdentificationNumber()
    {
        var batch = Batch().WithEntry(22, "322271627", "111", 1m, "ONE", configure: e => e.AddPaymentAddenda("A"));

        var entry = BuiltBatch(batch).Entries[0];

        Assert.Equal(string.Empty, entry.Detail.IdentificationNumber);
        Assert.Single(entry.Addenda);
    }

    [Fact]
    public void AllowsALoopInsideTheScope()
    {
        var builder = new NachaFileBuilder("322271627", "BANK", "061000052", "CO", Now).WithOriginatingDfiIdentification("06100005");
        var amounts = new[] { 1m, 2m, 3m };

        builder.WithBatch(StandardEntryClass.Ppd, "CO", "1", "PAYROLL", Now, batch =>
        {
            foreach (var amount in amounts)
            {
                batch.WithEntry(TransactionCode.CheckingCredit, "322271627", "111", amount, "NAME");
            }
        });

        Assert.Equal(amounts, builder.Build().Batches[0].Entries.Select(e => e.Detail.Amount));
    }

    [Fact]
    public void LeavesNoEntryBehindWhenConfigureThrows()
    {
        var batch = Batch();

        Assert.Throws<InvalidOperationException>(() => batch.WithEntry(22, "322271627", "111", 1m, "ONE", configure: _ => throw new InvalidOperationException()));

        Assert.Empty(BuiltBatch(batch).Entries);
    }

    [Fact]
    public void ThrowsOnNullArguments()
    {
        var batch = Batch();

        Assert.Throws<ArgumentNullException>(() => batch.WithEntry(22, null!, "1", 1m, "NAME"));
        Assert.Throws<ArgumentNullException>(() => batch.WithEntry(22, "322271627", null!, 1m, "NAME"));
        Assert.Throws<ArgumentNullException>(() => batch.WithEntry(22, "322271627", "1", 1m, null!));
        Assert.Throws<ArgumentNullException>(() => batch.WithEntry(22, "322271627", "1", 1m, "NAME", null!));
    }

    [Theory]
    [InlineData("")]
    [InlineData("12345678")]
    [InlineData("1234567890")]
    public void ThrowsWhenTheRoutingNumberIsNotNineCharacters(string routing)
    {
        var ex = Assert.Throws<ArgumentException>(() => Batch().WithEntry(22, routing, "1", 1m, "NAME"));

        Assert.Equal("routingNumber", ex.ParamName);
    }
}
