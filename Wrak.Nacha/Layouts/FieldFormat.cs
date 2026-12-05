namespace Wrak.Nacha.Layouts;

/// <summary>How the text of a fixed-width field is interpreted (and, for a writer, padded).</summary>
internal enum FieldFormat
{
    /// <summary>Digits only; right-justified and zero-filled.</summary>
    Numeric,

    /// <summary>Free text; left-justified and space-filled.</summary>
    Alphanumeric,

    /// <summary>A YYMMDD date.</summary>
    Date,

    /// <summary>An HHMM time.</summary>
    Time,

    /// <summary>Digits holding cents with an implied decimal point.</summary>
    Amount,
}
