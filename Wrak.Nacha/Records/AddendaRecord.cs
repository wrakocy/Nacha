namespace Wrak.Nacha.Records;

/// <summary>Base class of the Addenda record (type 7) variants.</summary>
public abstract class AddendaRecord : NachaRecord
{
    /// <summary>The Addenda Type Code of a payment-related addenda (<c>05</c>).</summary>
    public const int PaymentTypeCode = 5;

    /// <summary>The Addenda Type Code of a Notification of Change addenda (<c>98</c>).</summary>
    public const int NotificationOfChangeTypeCode = 98;

    /// <summary>The Addenda Type Code of a return addenda (<c>99</c>).</summary>
    public const int ReturnTypeCode = 99;

    /// <summary>Initializes a new instance of the <see cref="AddendaRecord"/> class.</summary>
    /// <param name="addendaTypeCode">The addenda type code.</param>
    /// <param name="rawLine">The source line, if parsed from text.</param>
    /// <param name="lineNumber">The source line number, if parsed from text.</param>
    protected AddendaRecord(int addendaTypeCode, string? rawLine, int? lineNumber)
        : base(rawLine, lineNumber)
    {
        AddendaTypeCode = addendaTypeCode;
    }

    /// <inheritdoc />
    public sealed override RecordType RecordType => RecordType.Addenda;

    /// <summary>The addenda type code (5, 98 or 99).</summary>
    public int AddendaTypeCode { get; }
}
