namespace Wrak.Nacha.Records;

/// <summary>Base class of every record. Carries the optional source text and location.</summary>
public abstract class NachaRecord
{
    /// <summary>Initializes a new instance of the <see cref="NachaRecord"/> class.</summary>
    /// <param name="rawLine">The 94-character source line, or <see langword="null"/> for a record built in code.</param>
    /// <param name="lineNumber">The 1-based source line number, or <see langword="null"/> for a record built in code.</param>
    protected NachaRecord(string? rawLine, int? lineNumber)
    {
        RawLine = rawLine;
        LineNumber = lineNumber;
    }

    /// <summary>The record's type.</summary>
    public abstract RecordType RecordType { get; }

    /// <summary>The 94-character source line. <see langword="null"/> when the record was built in code.</summary>
    public string? RawLine { get; }

    /// <summary>The 1-based source line number. <see langword="null"/> when the record was built in code.</summary>
    public int? LineNumber { get; }

    internal static string Required(string? value, string name) =>
        value ?? throw new ArgumentNullException(name);
}
