using Wrak.Nacha.Building;
using Wrak.Nacha.Records;

namespace Wrak.Nacha.UnitTests.Building;

internal static class BuilderTestSupport
{
    public static NachaFile Rebuild(NachaFile source)
    {
        var h = source.Header;
        var builder = new NachaFileBuilder(h.ImmediateDestination, h.ImmediateDestinationName, h.ImmediateOrigin, h.ImmediateOriginName, h.FileCreationDateTime)
            .WithFileIdModifier(h.FileIdModifier)
            .WithReferenceCode(h.ReferenceCode);

        foreach (var batch in source.Batches)
        {
            var b = batch.Header;
            var batchBuilder = builder.AddBatch(b.ServiceClassCode, b.StandardEntryClassCode, b.CompanyName, b.CompanyIdentification, b.CompanyEntryDescription, b.EffectiveEntryDate, b.OriginatingDfiIdentification)
                .WithCompanyDiscretionaryData(b.CompanyDiscretionaryData)
                .WithCompanyDescriptiveDate(b.CompanyDescriptiveDate)
                .WithOriginatorStatusCode(b.OriginatorStatusCode);

            foreach (var entry in batch.Entries)
            {
                var d = entry.Detail;
                var entryBuilder = batchBuilder.AddEntry(d.TransactionCode, d.RoutingNumber, d.DfiAccountNumber, d.Amount, d.ReceiverName, d.IdentificationNumber)
                    .WithDiscretionaryData(d.DiscretionaryData);

                foreach (var addenda in entry.Addenda)
                {
                    entryBuilder.AddPaymentAddenda(((PaymentAddendaRecord)addenda).PaymentRelatedInformation);
                }
            }
        }

        return builder.Build();
    }

    public static NachaFile RebuildScoped(NachaFile source)
    {
        var h = source.Header;
        var builder = new NachaFileBuilder(h.ImmediateDestination, h.ImmediateDestinationName, h.ImmediateOrigin, h.ImmediateOriginName, h.FileCreationDateTime)
            .WithFileIdModifier(h.FileIdModifier)
            .WithReferenceCode(h.ReferenceCode);

        foreach (var batch in source.Batches)
        {
            var b = batch.Header;
            builder.WithBatch(b.StandardEntryClassCode, b.CompanyName, b.CompanyIdentification, b.CompanyEntryDescription, b.EffectiveEntryDate, batchBuilder =>
            {
                batchBuilder
                    .WithServiceClassCode(b.ServiceClassCode)
                    .WithOriginatingDfiIdentification(b.OriginatingDfiIdentification)
                    .WithCompanyDiscretionaryData(b.CompanyDiscretionaryData)
                    .WithCompanyDescriptiveDate(b.CompanyDescriptiveDate)
                    .WithOriginatorStatusCode(b.OriginatorStatusCode);

                foreach (var entry in batch.Entries)
                {
                    var d = entry.Detail;
                    batchBuilder.WithEntry(d.TransactionCode, d.RoutingNumber, d.DfiAccountNumber, d.Amount, d.ReceiverName, d.IdentificationNumber, entryBuilder =>
                    {
                        entryBuilder.WithDiscretionaryData(d.DiscretionaryData);

                        foreach (var addenda in entry.Addenda)
                        {
                            entryBuilder.AddPaymentAddenda(((PaymentAddendaRecord)addenda).PaymentRelatedInformation);
                        }
                    });
                }
            });
        }

        return builder.Build();
    }
}
