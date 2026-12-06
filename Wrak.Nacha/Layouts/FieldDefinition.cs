namespace Wrak.Nacha.Layouts;

internal readonly struct FieldDefinition
{
    public FieldDefinition(string name, int start, int length, FieldFormat format, FieldJustification justification = FieldJustification.Left)
    {
        Name = name;
        Start = start;
        Length = length;
        Format = format;
        Justification = justification;
    }

    public string Name { get; }

    public int Start { get; }

    public int Length { get; }

    public FieldFormat Format { get; }

    public FieldJustification Justification { get; }

    public int End => Start + Length - 1;
}
