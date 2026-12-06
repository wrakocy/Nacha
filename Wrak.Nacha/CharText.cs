using System.Globalization;

namespace Wrak.Nacha;

internal static class CharText
{
    internal static string CodePoint(char c) => "U+" + ((int)c).ToString("X4", CultureInfo.InvariantCulture);

    internal static string DescribeRecordType(char c) =>
        c > ' ' && c < '\u007f' ? "'" + c + "'" : CodePoint(c);
}
