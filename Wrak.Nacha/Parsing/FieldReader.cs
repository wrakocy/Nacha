using System.Globalization;
using Wrak.Nacha.Layouts;

namespace Wrak.Nacha.Parsing;

internal sealed class FieldReader
{
    private readonly string _line;

    public FieldReader(string line, int lineNumber)
    {
        _line = line ?? throw new ArgumentNullException(nameof(line));
        LineNumber = lineNumber;
        if (line.Length != RecordLayout.RecordLength)
        {
            throw new NachaParseException(
                $"Expected {RecordLayout.RecordLength} characters but found {line.Length}.",
                lineNumber);
        }
    }

    public int LineNumber { get; }

    public char RecordTypeChar => _line[RecordLayout.RecordType.Start - 1];

    public void ExpectRecordType(char expected)
    {
        if (RecordTypeChar != expected)
        {
            throw Fail(RecordLayout.RecordType, $"expected record type '{expected}' but found '{RecordTypeChar}'");
        }
    }

    public string Raw(FieldDefinition field) => _line.Substring(field.Start - 1, field.Length);

    public string Alpha(FieldDefinition field) => Raw(field).Trim();

    public string Digits(FieldDefinition field)
    {
        var text = Raw(field);
        if (!AllDigits(text))
        {
            throw Fail(field, $"expected {field.Length} digit(s) but found '{text}'");
        }

        return text;
    }

    public long Numeric(FieldDefinition field) =>
        long.Parse(Digits(field), NumberStyles.None, CultureInfo.InvariantCulture);

    public int Integer(FieldDefinition field) => checked((int)Numeric(field));

    public decimal Amount(FieldDefinition field) => Numeric(field) / 100m;

    public char Char(FieldDefinition field) => Raw(field)[0];

    public bool Flag(FieldDefinition field)
    {
        var text = Raw(field);
        switch (text)
        {
            case "0":
                return false;
            case "1":
                return true;
            default:
                throw Fail(field, $"expected '0' or '1' but found '{text}'");
        }
    }

    public DateTime Date(FieldDefinition field)
    {
        var text = Digits(field);
        return ToDate(field, text);
    }

    public DateTime? OptionalDate(FieldDefinition field)
    {
        var text = Raw(field);
        return IsBlank(text) ? (DateTime?)null : Date(field);
    }

    public TimeSpan? OptionalTime(FieldDefinition field)
    {
        var text = Raw(field);
        if (IsBlank(text))
        {
            return null;
        }

        text = Digits(field);

        var hours = int.Parse(text.Substring(0, 2), CultureInfo.InvariantCulture);
        var minutes = int.Parse(text.Substring(2, 2), CultureInfo.InvariantCulture);
        if (hours > 23 || minutes > 59)
        {
            throw Fail(field, $"'{text}' is not a valid HHMM time");
        }

        return new TimeSpan(hours, minutes, 0);
    }

    private DateTime ToDate(FieldDefinition field, string digits)
    {
        var year = 2000 + int.Parse(digits.Substring(0, 2), CultureInfo.InvariantCulture);
        var month = int.Parse(digits.Substring(2, 2), CultureInfo.InvariantCulture);
        var day = int.Parse(digits.Substring(4, 2), CultureInfo.InvariantCulture);
        if (month < 1 || month > 12 || day < 1 || day > DateTime.DaysInMonth(year, month))
        {
            throw Fail(field, $"'{digits}' is not a valid YYMMDD date");
        }

        return new DateTime(year, month, day);
    }

    private NachaParseException Fail(FieldDefinition field, string detail) =>
        new(detail, LineNumber, RecordTypeChar, field.Name, field.Start);

    private static bool AllDigits(string text)
    {
        foreach (var c in text)
        {
            if (c < '0' || c > '9')
            {
                return false;
            }
        }

        return text.Length > 0;
    }

    private static bool IsBlank(string text)
    {
        foreach (var c in text)
        {
            if (c != ' ')
            {
                return false;
            }
        }

        return true;
    }
}
