namespace Wrak.Nacha.Layouts;

/// <summary>Field positions of the Batch Control record (type 8).</summary>
internal static class BatchControlLayout
{
    public static readonly FieldDefinition RecordType = Layouts.RecordLayout.RecordType;
    public static readonly FieldDefinition ServiceClassCode = new("Service Class Code", 2, 3, FieldFormat.Numeric);
    public static readonly FieldDefinition EntryAddendaCount = new("Entry/Addenda Count", 5, 6, FieldFormat.Numeric);
    public static readonly FieldDefinition EntryHash = new("Entry Hash", 11, 10, FieldFormat.Numeric);
    public static readonly FieldDefinition TotalDebitAmount = new("Total Debit Entry Dollar Amount", 21, 12, FieldFormat.Amount);
    public static readonly FieldDefinition TotalCreditAmount = new("Total Credit Entry Dollar Amount", 33, 12, FieldFormat.Amount);
    public static readonly FieldDefinition CompanyIdentification = new("Company Identification", 45, 10, FieldFormat.Alphanumeric);
    public static readonly FieldDefinition MessageAuthenticationCode = new("Message Authentication Code", 55, 19, FieldFormat.Alphanumeric);
    public static readonly FieldDefinition Reserved = new("Reserved", 74, 6, FieldFormat.Alphanumeric);
    public static readonly FieldDefinition OriginatingDfiIdentification = new("Originating DFI Identification", 80, 8, FieldFormat.Numeric);
    public static readonly FieldDefinition BatchNumber = new("Batch Number", 88, 7, FieldFormat.Numeric);

    /// <summary>Every field, in position order.</summary>
    public static IReadOnlyList<FieldDefinition> All { get; } = new[]
    {
        RecordType, ServiceClassCode, EntryAddendaCount, EntryHash, TotalDebitAmount, TotalCreditAmount,
        CompanyIdentification, MessageAuthenticationCode, Reserved, OriginatingDfiIdentification, BatchNumber,
    };
}
