namespace Wrak.Nacha.Writing;

/// <summary>
/// Thrown when a model cannot be written as NACHA text: a value that does not fit its field, a character outside
/// printable ASCII, or an unsupported record. It never reports a business-rule failure and never includes the offending
/// value in its message; use <see cref="Validation.NachaFileValidator"/> for business rules.
/// </summary>
public class NachaWriteException : NachaException
{
    /// <summary>Initializes a new instance of the <see cref="NachaWriteException"/> class.</summary>
    /// <param name="detail">What is wrong, without the location; the location is prefixed to <see cref="Exception.Message"/>.</param>
    /// <param name="lineNumber">The 1-based output line the record would occupy, if known.</param>
    /// <param name="recordType">The record type character of that record, if known.</param>
    /// <param name="fieldName">The name of the offending field, if any.</param>
    /// <param name="position">The 1-based position of the offending field's first character, if any.</param>
    public NachaWriteException(string detail, int? lineNumber = null, char? recordType = null, string? fieldName = null, int? position = null)
        : base(LocationMessage.Build(detail, lineNumber, recordType, fieldName, position))
    {
        LineNumber = lineNumber;
        RecordType = recordType;
        FieldName = fieldName;
        Position = position;
    }

    /// <summary>The 1-based output line the record would occupy, or <see langword="null"/> if it is not tied to a line.</summary>
    public int? LineNumber { get; }

    /// <summary>The record type character (<c>'1'</c>, <c>'5'</c>, ...) of the offending record, if known.</summary>
    public char? RecordType { get; }

    /// <summary>The name of the offending field, if the problem is in a single field.</summary>
    public string? FieldName { get; }

    /// <summary>The 1-based position of the offending field's first character, if the problem is in a single field.</summary>
    public int? Position { get; }
}
