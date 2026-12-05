namespace Wrak.Nacha.Layouts;

internal static class RecordLayout
{
    public const int RecordLength = 94;

    public const int BlockingFactor = 10;

    public static readonly FieldDefinition RecordType = new("Record Type Code", 1, 1, FieldFormat.Numeric);

    public static readonly string FillerLine = new('9', RecordLength);
}
