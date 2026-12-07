using System.Globalization;
using Wrak.Nacha.Building;
using Wrak.Nacha.Records;

namespace Wrak.Nacha.Benchmarks;

internal static class FileGenerator
{
    private const int EntriesPerBatch = 1000;

    public static NachaFileBuilder CreateBuilder(int entryCount)
    {
        var created = new DateTime(2026, 1, 15, 9, 30, 0);
        var builder = new NachaFileBuilder("021000021", "FICTIONAL BANK", "1234567890", "ACME TEST CO", created);

        var remaining = entryCount;
        var number = 0;
        while (remaining > 0)
        {
            var batch = builder.AddBatch(ServiceClassCode.MixedDebitsAndCredits, StandardEntryClass.Ppd, "ACME TEST CO", "1234567890", "PAYROLL", created.Date.AddDays(1), "02100002");

            var count = Math.Min(EntriesPerBatch, remaining);
            for (var i = 0; i < count; i++)
            {
                number++;
                var amount = 1m + (number % 500) / 100m;
                batch.AddEntry(22, "021000021", number.ToString("0000000000", CultureInfo.InvariantCulture), amount, "RECEIVER " + number.ToString("000000", CultureInfo.InvariantCulture), "ID" + number.ToString("000000", CultureInfo.InvariantCulture));
            }

            remaining -= count;
        }

        return builder;
    }
}
