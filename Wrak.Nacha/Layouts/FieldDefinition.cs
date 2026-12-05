namespace Wrak.Nacha.Layouts;

internal readonly struct FieldDefinition
{
    public FieldDefinition(string name, int start, int length, FieldFormat format)
    {
        Name = name;
        Start = start;
        Length = length;
        Format = format;
    }

    public string Name { get; }

    public int Start { get; }

    public int Length { get; }

    public FieldFormat Format { get; }

    public int End => Start + Length - 1;
}
