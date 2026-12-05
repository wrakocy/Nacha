namespace Wrak.Nacha.Records;

/// <summary>A payment-related Addenda record (type 7, addenda type 05).</summary>
public sealed class PaymentAddendaRecord : AddendaRecord
{
    /// <summary>Initializes a new instance of the <see cref="PaymentAddendaRecord"/> class.</summary>
    /// <param name="paymentRelatedInformation">Up to 80 characters of payment information.</param>
    /// <param name="addendaSequenceNumber">Sequence of this addenda within its entry.</param>
    /// <param name="entryDetailSequenceNumber">Last 7 digits of the parent entry's trace number.</param>
    /// <param name="rawLine">The source line, if parsed from text.</param>
    /// <param name="lineNumber">The source line number, if parsed from text.</param>
    public PaymentAddendaRecord(
        string paymentRelatedInformation,
        int addendaSequenceNumber,
        int entryDetailSequenceNumber,
        string? rawLine = null,
        int? lineNumber = null)
        : base(PaymentTypeCode, rawLine, lineNumber)
    {
        PaymentRelatedInformation = Required(paymentRelatedInformation, nameof(paymentRelatedInformation));
        AddendaSequenceNumber = addendaSequenceNumber;
        EntryDetailSequenceNumber = entryDetailSequenceNumber;
    }

    /// <summary>The payment-related information, trimmed.</summary>
    public string PaymentRelatedInformation { get; }

    /// <summary>The position of this addenda within its entry.</summary>
    public int AddendaSequenceNumber { get; }

    /// <summary>The last 7 digits of the parent entry's trace number.</summary>
    public int EntryDetailSequenceNumber { get; }
}
