namespace Wrak.Nacha.Layouts;

/// <summary>Field positions of the File Header record (type 1).</summary>
internal static class FileHeaderLayout
{
    public static readonly FieldDefinition RecordType = Layouts.RecordLayout.RecordType;
    public static readonly FieldDefinition PriorityCode = new("Priority Code", 2, 2, FieldFormat.Numeric);
    public static readonly FieldDefinition ImmediateDestination = new("Immediate Destination", 4, 10, FieldFormat.Alphanumeric);
    public static readonly FieldDefinition ImmediateOrigin = new("Immediate Origin", 14, 10, FieldFormat.Alphanumeric);
    public static readonly FieldDefinition FileCreationDate = new("File Creation Date", 24, 6, FieldFormat.Date);
    public static readonly FieldDefinition FileCreationTime = new("File Creation Time", 30, 4, FieldFormat.Time);
    public static readonly FieldDefinition FileIdModifier = new("File ID Modifier", 34, 1, FieldFormat.Alphanumeric);
    public static readonly FieldDefinition RecordSize = new("Record Size", 35, 3, FieldFormat.Numeric);
    public static readonly FieldDefinition BlockingFactor = new("Blocking Factor", 38, 2, FieldFormat.Numeric);
    public static readonly FieldDefinition FormatCode = new("Format Code", 40, 1, FieldFormat.Numeric);
    public static readonly FieldDefinition ImmediateDestinationName = new("Immediate Destination Name", 41, 23, FieldFormat.Alphanumeric);
    public static readonly FieldDefinition ImmediateOriginName = new("Immediate Origin Name", 64, 23, FieldFormat.Alphanumeric);
    public static readonly FieldDefinition ReferenceCode = new("Reference Code", 87, 8, FieldFormat.Alphanumeric);

    /// <summary>Every field, in position order.</summary>
    public static IReadOnlyList<FieldDefinition> All { get; } = new[]
    {
        RecordType, PriorityCode, ImmediateDestination, ImmediateOrigin, FileCreationDate, FileCreationTime,
        FileIdModifier, RecordSize, BlockingFactor, FormatCode, ImmediateDestinationName, ImmediateOriginName,
        ReferenceCode,
    };
}
