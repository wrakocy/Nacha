using System.Reflection;

namespace Wrak.Nacha.Tests;

/// <summary>Loads the embedded <c>TestData/*.ach</c> fixtures and edits fixed-width lines.</summary>
internal static class TestFiles
{
    public const string PpdNoCreditsOrDebits = "ppd-no-credits-or-debits.ach";
    public const string PpdCreditsNoDebits = "ppd-credits-no-debits.ach";
    public const string CcdDebitsNoCredits1 = "ccd-debits-no-credits-1.ach";
    public const string CcdDebitsNoCredits2 = "ccd-debits-no-credits-2.ach";
    public const string Truncated = "truncated-file.ach";
    public const string MultiBatch = "multi-batch.ach";
    public const string CtxThreeAddenda = "ctx-three-addenda.ach";
    public const string Return = "return.ach";
    public const string Noc = "noc.ach";

    public static readonly string[] BalancedFixtures =
    {
        PpdNoCreditsOrDebits, PpdCreditsNoDebits, CcdDebitsNoCredits1, CcdDebitsNoCredits2,
    };

    /// <summary>The whole fixture, with the LF line endings it is stored with.</summary>
    public static string Read(string name)
    {
        var assembly = typeof(TestFiles).Assembly;
        var resource = $"Wrak.Nacha.Tests.TestData.{name}";
        using var stream = assembly.GetManifestResourceStream(resource)
            ?? throw new InvalidOperationException($"Embedded resource '{resource}' not found.");
        using var reader = new StreamReader(stream);
        return reader.ReadToEnd();
    }

    /// <summary>Every line of the fixture, filler included.</summary>
    public static string[] Lines(string name) =>
        Read(name).Split(new[] { '\n' }, StringSplitOptions.RemoveEmptyEntries);

    /// <summary>The fixture's lines without the trailing filler lines.</summary>
    public static string[] RecordLines(string name) =>
        Lines(name).Where(l => l != new string('9', 94)).ToArray();

    public static string Line(string name, int index) => Lines(name)[index];

    /// <summary>Replaces the characters at a 1-based position, keeping the line length.</summary>
    public static string Put(string line, int position, string text) =>
        line.Substring(0, position - 1) + text + line.Substring(position - 1 + text.Length);

    /// <summary>A 94-character line with <paramref name="text"/> at a 1-based position and spaces elsewhere.</summary>
    public static string At(int position, string text) => Put(new string(' ', 94), position, text);

    /// <summary>Joins lines with the given line break, adding one at the end when asked.</summary>
    public static string Join(IEnumerable<string> lines, string lineBreak = "\n", bool trailingBreak = true) =>
        string.Join(lineBreak, lines) + (trailingBreak ? lineBreak : string.Empty);

    /// <summary>The raw source line of every record in file order.</summary>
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
