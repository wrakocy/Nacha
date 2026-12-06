using System.Globalization;
using System.Text;

namespace Wrak.Nacha.Parsing;

/// <summary>
/// Thrown when NACHA text is structurally invalid: a wrong record length, a malformed field,
/// an unexpected record order, or an unsupported record (such as IAT). It never reports a business-rule failure;
/// use <see cref="Validation.NachaFileValidator"/> for those.
/// </summary>
public class NachaParseException : NachaException
{
    /// <summary>Initializes a new instance of the <see cref="NachaParseException"/> class.</summary>
    /// <param name="detail">What is wrong, without the location; the location is prefixed to <see cref="Exception.Message"/>.</param>
    /// <param name="lineNumber">The 1-based line the problem was found on, if known.</param>
    /// <param name="recordType">The record type character of that line, if known.</param>
    /// <param name="fieldName">The name of the offending field, if any.</param>
    /// <param name="position">The 1-based position of the offending field's first character, if any.</param>
    public NachaParseException(string detail, int? lineNumber = null, char? recordType = null, string? fieldName = null, int? position = null)
        : base(BuildMessage(detail, lineNumber, recordType, fieldName, position))
    {
        LineNumber = lineNumber;
        RecordType = recordType;
        FieldName = fieldName;
        Position = position;
    }

    /// <summary>The 1-based line the problem was found on, or <see langword="null"/> if it is not tied to a line.</summary>
    public int? LineNumber { get; }

    /// <summary>The record type character (<c>'1'</c>, <c>'5'</c>, ...) of the offending line, if known.</summary>
    public char? RecordType { get; }

    /// <summary>The name of the offending field, if the problem is in a single field.</summary>
    public string? FieldName { get; }

    /// <summary>The 1-based position of the offending field's first character, if the problem is in a single field.</summary>
    public int? Position { get; }

    private static string BuildMessage(string detail, int? lineNumber, char? recordType, string? fieldName, int? position)
    {
        var location = new StringBuilder();
        if (lineNumber.HasValue)
        {
            location.Append("Line ").Append(lineNumber.Value);
        }

        if (recordType.HasValue)
        {
            AppendSeparator(location);
            location.Append("record type ").Append(DescribeRecordType(recordType.Value));
        }

        if (fieldName != null)
        {
            AppendSeparator(location);
            location.Append("field '").Append(fieldName).Append('\'');
            if (position.HasValue)
            {
                location.Append(" (position ").Append(position.Value).Append(')');
            }
        }

        return location.Length == 0 ? detail : location + ": " + detail;
    }

    internal static string DescribeRecordType(char c) =>
        c > ' ' && c < '\u007f' ? "'" + c + "'" : "U+" + ((int)c).ToString("X4", CultureInfo.InvariantCulture);

    private static void AppendSeparator(StringBuilder builder)
    {
        if (builder.Length > 0)
        {
            builder.Append(", ");
        }
    }
}
