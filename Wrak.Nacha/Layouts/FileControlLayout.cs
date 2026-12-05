namespace Wrak.Nacha.Layouts;

/// <summary>Field positions of the File Control record (type 9).</summary>
internal static class FileControlLayout
{
    public static readonly FieldDefinition RecordType = Layouts.RecordLayout.RecordType;
    public static readonly FieldDefinition BatchCount = new("Batch Count", 2, 6, FieldFormat.Numeric);
    public static readonly FieldDefinition BlockCount = new("Block Count", 8, 6, FieldFormat.Numeric);
    public static readonly FieldDefinition EntryAddendaCount = new("Entry/Addenda Count", 14, 8, FieldFormat.Numeric);
    public static readonly FieldDefinition EntryHash = new("Entry Hash", 22, 10, FieldFormat.Numeric);
    public static readonly FieldDefinition TotalDebitAmount = new("Total Debit Entry Dollar Amount in File", 32, 12, FieldFormat.Amount);
    public static readonly FieldDefinition TotalCreditAmount = new("Total Credit Entry Dollar Amount in File", 44, 12, FieldFormat.Amount);
    public static readonly FieldDefinition Reserved = new("Reserved", 56, 39, FieldFormat.Alphanumeric);

    /// <summary>Every field, in position order.</summary>
    public static IReadOnlyList<FieldDefinition> All { get; } = new[]
    {
        RecordType, BatchCount, BlockCount, EntryAddendaCount, EntryHash, TotalDebitAmount, TotalCreditAmount,
        Reserved,
    };
}
