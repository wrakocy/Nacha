using System.Reflection;

namespace Wrak.Nacha.UnitTests;

internal static class TestFiles
{
    public const string PpdPrenotes = "ppd-prenotes.ach";
    public const string PpdCredits = "ppd-credits.ach";
    public const string PpdCreditsBadRouting = "ppd-credits-bad-routing.ach";
    public const string CcdDebitsLegacyHeader = "ccd-debits-legacy-header.ach";
    public const string CcdDebits = "ccd-debits.ach";
    public const string Truncated = "truncated.ach";
    public const string MultiBatch = "multi-batch.ach";
    public const string CtxThreeAddenda = "ctx-three-addenda.ach";
    public const string Return = "return.ach";
    public const string Noc = "noc.ach";
    public const string WebDebits = "web-debits.ach";
    public const string TelDebits = "tel-debits.ach";
    public const string PpdPayrollMixed = "ppd-payroll-mixed.ach";
    public const string PpdLedgerLoanCodes = "ppd-ledger-loan-codes.ach";
    public const string CcdZeroDollarRemittance = "ccd-zero-dollar-remittance.ach";
    public const string PpdCreditsNoFiller = "ppd-credits-no-filler.ach";
    public const string SameDayAch = "same-day-ach.ach";
    public const string ReturnDatesOfDeath = "return-dates-of-death.ach";
    public const string NocChangeCodes = "noc-change-codes.ach";
    public const string LargeFile = "large-file.ach";

    public static readonly string[] BalancedFixtures =
    {
        PpdPrenotes, PpdCredits, CcdDebitsLegacyHeader, CcdDebits, WebDebits, TelDebits, PpdPayrollMixed, PpdLedgerLoanCodes,
        CcdZeroDollarRemittance, PpdCreditsNoFiller, SameDayAch, ReturnDatesOfDeath, NocChangeCodes, LargeFile,
    };

    public static readonly string[] ParseableFixtures =
    {
        PpdPrenotes, PpdCredits, PpdCreditsBadRouting, CcdDebitsLegacyHeader, CcdDebits, MultiBatch, CtxThreeAddenda,
        Return, Noc, WebDebits, TelDebits, PpdPayrollMixed, PpdLedgerLoanCodes, CcdZeroDollarRemittance,
        PpdCreditsNoFiller, SameDayAch, ReturnDatesOfDeath, NocChangeCodes, LargeFile,
    };

    public static string Read(string name)
    {
        var assembly = typeof(TestFiles).Assembly;
        var resource = $"Wrak.Nacha.UnitTests.TestData.{name}";
        using var stream = assembly.GetManifestResourceStream(resource)
            ?? throw new InvalidOperationException($"Embedded resource '{resource}' not found.");
        using var reader = new StreamReader(stream);
        return reader.ReadToEnd();
    }

    public static string[] Lines(string name) =>
        Read(name).Split(new[] { '\n' }, StringSplitOptions.RemoveEmptyEntries);

    public static string[] RecordLines(string name) =>
        Lines(name).Where(l => l != new string('9', 94)).ToArray();

    public static string Line(string name, int index) => Lines(name)[index];

    public static string Put(string line, int position, string text) =>
        line.Substring(0, position - 1) + text + line.Substring(position - 1 + text.Length);

    public static string At(int position, string text) => Put(new string(' ', 94), position, text);

    public static string Join(IEnumerable<string> lines, string lineBreak = "\n", bool trailingBreak = true) =>
        string.Join(lineBreak, lines) + (trailingBreak ? lineBreak : string.Empty);

    public static List<string?> RawLines(NachaFile file)
    {
        var result = new List<string?> { file.Header.RawLine };
        foreach (var batch in file.Batches)
        {
            result.Add(batch.Header.RawLine);
            foreach (var entry in batch.Entries)
            {
                result.Add(entry.Detail.RawLine);
                result.AddRange(entry.Addenda.Select(a => a.RawLine));
            }

            result.Add(batch.Control.RawLine);
        }

        result.Add(file.Control.RawLine);
        return result;
    }
}
