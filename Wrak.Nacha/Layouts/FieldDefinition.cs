namespace Wrak.Nacha.Layouts;

/// <summary>One fixed-width field of a 94-character record. Positions are 1-based.</summary>
internal readonly struct FieldDefinition
{
    public FieldDefinition(string name, int start, int length, FieldFormat format)
    {
        Name = name;
        Start = start;
        Length = length;
        Format = format;
    }

    /// <summary>The field's name as used in the Nacha specification and in error messages.</summary>
    public string Name { get; }

    /// <summary>The 1-based position of the first character.</summary>
    public int Start { get; }

    /// <summary>The number of characters.</summary>
    public int Length { get; }

    /// <summary>How the text is interpreted.</summary>
    public FieldFormat Format { get; }

    /// <summary>The 1-based position of the last character.</summary>
    public int End => Start + Length - 1;
}
