using System.Globalization;
using Wrak.Nacha.Records;

namespace Wrak.Nacha;

internal static class ControlCalculator
{
    private const long HashModulus = 10_000_000_000;
    private const int BlockSize = 10;

    public static BatchTotals ForBatch(Batch batch)
    {
        var recordCount = 0;
        long hash = 0;
        decimal debits = 0;
        decimal credits = 0;

        foreach (var entry in batch.Entries)
        {
            var detail = entry.Detail;
            recordCount += 1 + entry.Addenda.Count;

            if (long.TryParse(detail.ReceivingDfiIdentification, NumberStyles.None, CultureInfo.InvariantCulture, out var rdfi))
            {
                hash = (hash + rdfi) % HashModulus;
            }

            if (detail.IsDebit)
            {
                debits += detail.Amount;
            }
            else if (detail.IsCredit)
            {
                credits += detail.Amount;
            }
        }

        return new BatchTotals(recordCount, hash, debits, credits);
    }

    public static FileTotals ForFile(IReadOnlyList<BatchTotals> batches)
    {
        var entryAddendaCount = 0;
        long hash = 0;
        decimal debits = 0;
        decimal credits = 0;

        foreach (var totals in batches)
        {
            entryAddendaCount += totals.RecordCount;
            hash = (hash + totals.Hash) % HashModulus;
            debits += totals.Debits;
            credits += totals.Credits;
        }

        var recordCount = 2 + (2 * batches.Count) + entryAddendaCount;
        return new FileTotals(batches.Count, entryAddendaCount, hash, debits, credits, recordCount, (recordCount + BlockSize - 1) / BlockSize);
    }

    public static Batch WithComputedControl(Batch batch, out BatchTotals totals)
    {
        totals = ForBatch(batch);
        var header = batch.Header;
        var control = new BatchControlRecord(
            header.ServiceClassCode,
            totals.RecordCount,
            totals.Hash,
            totals.Debits,
            totals.Credits,
            header.CompanyIdentification,
            batch.Control.MessageAuthenticationCode,
            header.OriginatingDfiIdentification,
            header.BatchNumber);

        return new Batch(header, batch.Entries, control);
    }

    public static NachaFile WithComputedControls(NachaFile file)
    {
        var batches = new List<Batch>(file.Batches.Count);
        var totals = new List<BatchTotals>(file.Batches.Count);
        foreach (var batch in file.Batches)
        {
            batches.Add(WithComputedControl(batch, out var batchTotals));
            totals.Add(batchTotals);
        }

        var all = ForFile(totals);
        var control = new FileControlRecord(all.BatchCount, all.BlockCount, all.EntryAddendaCount, all.Hash, all.Debits, all.Credits);
        return new NachaFile(file.Header, batches, control);
    }

    internal readonly struct BatchTotals
    {
        public BatchTotals(int recordCount, long hash, decimal debits, decimal credits)
        {
            RecordCount = recordCount;
            Hash = hash;
            Debits = debits;
            Credits = credits;
        }

        public int RecordCount { get; }

        public long Hash { get; }

        public decimal Debits { get; }

        public decimal Credits { get; }
    }

    internal readonly struct FileTotals
    {
        public FileTotals(int batchCount, int entryAddendaCount, long hash, decimal debits, decimal credits, int recordCount, int blockCount)
        {
            BatchCount = batchCount;
            EntryAddendaCount = entryAddendaCount;
            Hash = hash;
            Debits = debits;
            Credits = credits;
            RecordCount = recordCount;
            BlockCount = blockCount;
        }

        public int BatchCount { get; }

        public int EntryAddendaCount { get; }

        public long Hash { get; }

        public decimal Debits { get; }

        public decimal Credits { get; }

        public int RecordCount { get; }

        public int BlockCount { get; }
    }
}
