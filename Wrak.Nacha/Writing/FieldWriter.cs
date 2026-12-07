using System.Globalization;
using Wrak.Nacha.Layouts;

namespace Wrak.Nacha.Writing;

internal sealed class FieldWriter
{
    private readonly char[] _buffer = new string(' ', RecordLayout.RecordLength).ToCharArray();
    private readonly List<FieldDefinition> _written = new();
    private readonly char _recordType;
    private readonly int _lineNumber;

    public FieldWriter(char recordType, int lineNumber)
    {
        _recordType = recordType;
        _lineNumber = lineNumber;
        Char(RecordLayout.RecordType, recordType);
    }

    public IReadOnlyList<FieldDefinition> WrittenFields => _written;

    public string Line => new(_buffer);

    public void Alpha(FieldDefinition field, string value)
    {
        if (value == null)
        {
            throw new ArgumentNullException(nameof(value));
        }

        if (value.Length > field.Length)
        {
            throw Fail(field, $"the value is {value.Length} characters but the field holds {field.Length}");
        }

        for (var i = 0; i < value.Length; i++)
        {
            if (!IsPrintable(value[i]))
            {
                throw Fail(field, $"the value contains {CharText.CodePoint(value[i])}, which is outside the printable ASCII range 0x20-0x7E");
            }
        }

        var offset = field.Justification == FieldJustification.Right ? field.Length - value.Length : 0;
        Place(field, value, offset);
    }

    public void Digits(FieldDefinition field, string value)
    {
        if (value == null)
        {
            throw new ArgumentNullException(nameof(value));
        }

        if (value.Length != field.Length)
        {
            throw Fail(field, $"the value is {value.Length} characters but the field needs exactly {field.Length} digits");
        }

        for (var i = 0; i < value.Length; i++)
        {
            if (value[i] < '0' || value[i] > '9')
            {
                throw Fail(field, $"the value contains {CharText.CodePoint(value[i])}, but only the digits 0-9 are allowed");
            }
        }

        Place(field, value, 0);
    }

    public void Numeric(FieldDefinition field, long value)
    {
        if (value < 0 || value > MaxValue(field))
        {
            throw Fail(field, $"the number must be between 0 and the largest value that fits in {field.Length} digit(s)");
        }

        Place(field, value.ToString(CultureInfo.InvariantCulture).PadLeft(field.Length, '0'), 0);
    }

    public void Amount(FieldDefinition field, decimal value)
    {
        if (value < 0 || value > MaxValue(field) / 100m)
        {
            throw Fail(field, $"the amount must not be negative and must fit in {field.Length} digit(s) of cents");
        }

        var cents = value * 100m;
        if (cents != decimal.Truncate(cents))
        {
            throw Fail(field, "the amount has a fraction of a cent");
        }

        Place(field, ((long)cents).ToString(CultureInfo.InvariantCulture).PadLeft(field.Length, '0'), 0);
    }

    public void Date(FieldDefinition field, DateTime value)
    {
        if (value.TimeOfDay != TimeSpan.Zero)
        {
            throw Fail(field, "the date has a time of day");
        }

        if (value.Year < 2000 || value.Year > 2099)
        {
            throw Fail(field, "the year must be between 2000 and 2099");
        }

        Place(field, value.ToString("yyMMdd", CultureInfo.InvariantCulture), 0);
    }

    public void OptionalDate(FieldDefinition field, DateTime? value)
    {
        if (value.HasValue)
        {
            Date(field, value.Value);
        }
        else
        {
            Blank(field);
        }
    }

    public void OptionalTime(FieldDefinition field, TimeSpan? value)
    {
        if (!value.HasValue)
        {
            Blank(field);
            return;
        }

        var time = value.Value;
        if (time < TimeSpan.Zero || time >= TimeSpan.FromHours(24))
        {
            throw Fail(field, "the time must be at least 00:00 and under 24:00");
        }

        if (time.Ticks % TimeSpan.TicksPerMinute != 0)
        {
            throw Fail(field, "the time has seconds or a fraction of a second");
        }

        Place(field, time.Hours.ToString("00", CultureInfo.InvariantCulture) + time.Minutes.ToString("00", CultureInfo.InvariantCulture), 0);
    }

    public void Char(FieldDefinition field, char value)
    {
        if (!IsPrintable(value))
        {
            throw Fail(field, $"the character {CharText.CodePoint(value)} is outside the printable ASCII range 0x20-0x7E");
        }

        if (field.Format == FieldFormat.Numeric && (value < '0' || value > '9'))
        {
            throw Fail(field, $"the character {CharText.CodePoint(value)} is not a digit");
        }

        Place(field, value.ToString(), 0);
    }

    public void Flag(FieldDefinition field, bool value) => Place(field, value ? "1" : "0", 0);

    public void Blank(FieldDefinition field) => Place(field, string.Empty, 0);

    public NachaWriteException Reject(FieldDefinition field, string detail) => Fail(field, detail);

    private static bool IsPrintable(char c) => c >= ' ' && c <= '~';

    private static long MaxValue(FieldDefinition field)
    {
        if (field.Length > 18)
        {
            throw new InvalidOperationException("The numeric field is too wide for a 64-bit value.");
        }

        long max = 1;
        for (var i = 0; i < field.Length; i++)
        {
            max *= 10;
        }

        return max - 1;
    }

    private void Place(FieldDefinition field, string text, int offset)
    {
        if (offset < 0 || offset + text.Length > field.Length)
        {
            throw new InvalidOperationException("The formatted text does not fit its field.");
        }

        for (var i = 0; i < field.Length; i++)
        {
            _buffer[field.Start - 1 + i] = ' ';
        }

        text.CopyTo(0, _buffer, field.Start - 1 + offset, text.Length);
        _written.Add(field);
    }

    private NachaWriteException Fail(FieldDefinition field, string detail) =>
        new(detail, _lineNumber, _recordType, field.Name, field.Start);
}
