using System.Text;

namespace Wrak.Nacha;

internal static class LocationMessage
{
    internal static string Build(string detail, int? lineNumber, char? recordType, string? fieldName, int? position)
    {
        var location = new StringBuilder();
        if (lineNumber.HasValue)
        {
            location.Append("Line ").Append(lineNumber.Value);
        }

        if (recordType.HasValue)
        {
            AppendSeparator(location);
            location.Append("record type ").Append(CharText.DescribeRecordType(recordType.Value));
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

    private static void AppendSeparator(StringBuilder builder)
    {
        if (builder.Length > 0)
        {
            builder.Append(", ");
        }
    }
}
