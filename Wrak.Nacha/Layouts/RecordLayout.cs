namespace Wrak.Nacha.Layouts;

/// <summary>Facts common to every record type.</summary>
internal static class RecordLayout
{
    /// <summary>Every record is exactly this many characters.</summary>
    public const int RecordLength = 94;

    /// <summary>Records per block (the blocking factor).</summary>
    public const int BlockingFactor = 10;

    /// <summary>The Record Type Code, position 1 of every record.</summary>
    public static readonly FieldDefinition RecordType = new("Record Type Code", 1, 1, FieldFormat.Numeric);

    /// <summary>A filler line used to pad the file to a multiple of the blocking factor.</summary>
    public static readonly string FillerLine = new('9', RecordLength);
}
