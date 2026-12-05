namespace Wrak.Nacha.Layouts;

/// <summary>Field positions of the Batch Header record (type 5).</summary>
internal static class BatchHeaderLayout
{
    public static readonly FieldDefinition RecordType = Layouts.RecordLayout.RecordType;
    public static readonly FieldDefinition ServiceClassCode = new("Service Class Code", 2, 3, FieldFormat.Numeric);
    public static readonly FieldDefinition CompanyName = new("Company Name", 5, 16, FieldFormat.Alphanumeric);
    public static readonly FieldDefinition CompanyDiscretionaryData = new("Company Discretionary Data", 21, 20, FieldFormat.Alphanumeric);
    public static readonly FieldDefinition CompanyIdentification = new("Company Identification", 41, 10, FieldFormat.Alphanumeric);
    public static readonly FieldDefinition StandardEntryClassCode = new("Standard Entry Class Code", 51, 3, FieldFormat.Alphanumeric);
    public static readonly FieldDefinition CompanyEntryDescription = new("Company Entry Description", 54, 10, FieldFormat.Alphanumeric);
    public static readonly FieldDefinition CompanyDescriptiveDate = new("Company Descriptive Date", 64, 6, FieldFormat.Alphanumeric);
    public static readonly FieldDefinition EffectiveEntryDate = new("Effective Entry Date", 70, 6, FieldFormat.Date);
    public static readonly FieldDefinition SettlementDate = new("Settlement Date", 76, 3, FieldFormat.Alphanumeric);
    public static readonly FieldDefinition OriginatorStatusCode = new("Originator Status Code", 79, 1, FieldFormat.Numeric);
    public static readonly FieldDefinition OriginatingDfiIdentification = new("Originating DFI Identification", 80, 8, FieldFormat.Numeric);
    public static readonly FieldDefinition BatchNumber = new("Batch Number", 88, 7, FieldFormat.Numeric);

    /// <summary>Every field, in position order.</summary>
    public static IReadOnlyList<FieldDefinition> All { get; } = new[]
    {
        RecordType, ServiceClassCode, CompanyName, CompanyDiscretionaryData, CompanyIdentification,
        StandardEntryClassCode, CompanyEntryDescription, CompanyDescriptiveDate, EffectiveEntryDate,
        SettlementDate, OriginatorStatusCode, OriginatingDfiIdentification, BatchNumber,
    };
}
