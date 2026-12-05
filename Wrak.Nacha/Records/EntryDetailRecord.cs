using TransactionCodes = Wrak.Nacha.Records.TransactionCode;

namespace Wrak.Nacha.Records;

/// <summary>The Entry Detail record (type 6).</summary>
public sealed class EntryDetailRecord : NachaRecord
{
    /// <summary>Initializes a new instance of the <see cref="EntryDetailRecord"/> class.</summary>
    /// <param name="transactionCode">Two-digit transaction code.</param>
    /// <param name="receivingDfiIdentification">First 8 digits of the receiver's routing number.</param>
    /// <param name="checkDigit">The routing number's check digit.</param>
    /// <param name="dfiAccountNumber">Receiver's account number, trimmed.</param>
    /// <param name="amount">The amount in dollars.</param>
    /// <param name="identificationNumber">Individual or company identification number.</param>
    /// <param name="receiverName">Individual or receiving company name.</param>
    /// <param name="discretionaryData">Two-character discretionary data (the payment type code for WEB/TEL).</param>
    /// <param name="addendaRecordIndicator">Whether addenda records follow.</param>
    /// <param name="traceNumber">15-digit trace number.</param>
    /// <param name="numberOfAddendaRecords">CTX only: the declared number of addenda records.</param>
    /// <param name="rawLine">The source line, if parsed from text.</param>
    /// <param name="lineNumber">The source line number, if parsed from text.</param>
    public EntryDetailRecord(
        int transactionCode,
        string receivingDfiIdentification,
        char checkDigit,
        string dfiAccountNumber,
        decimal amount,
        string identificationNumber,
        string receiverName,
        string discretionaryData,
        bool addendaRecordIndicator,
        string traceNumber,
        int? numberOfAddendaRecords = null,
        string? rawLine = null,
        int? lineNumber = null)
        : base(rawLine, lineNumber)
    {
        TransactionCode = transactionCode;
        ReceivingDfiIdentification = Required(receivingDfiIdentification, nameof(receivingDfiIdentification));
        CheckDigit = checkDigit;
        DfiAccountNumber = Required(dfiAccountNumber, nameof(dfiAccountNumber));
        Amount = amount;
        IdentificationNumber = Required(identificationNumber, nameof(identificationNumber));
        ReceiverName = Required(receiverName, nameof(receiverName));
        DiscretionaryData = Required(discretionaryData, nameof(discretionaryData));
        AddendaRecordIndicator = addendaRecordIndicator;
        TraceNumber = Required(traceNumber, nameof(traceNumber));
        NumberOfAddendaRecords = numberOfAddendaRecords;
    }

    /// <inheritdoc />
    public override RecordType RecordType => RecordType.EntryDetail;

    /// <summary>Two-digit transaction code (22 checking credit, 27 checking debit, ...).</summary>
    public int TransactionCode { get; }

    /// <summary>The 8-digit receiving DFI identification (leading zeros kept).</summary>
    public string ReceivingDfiIdentification { get; }

    /// <summary>The routing number's check digit.</summary>
    public char CheckDigit { get; }

    /// <summary>The 9-digit routing number: <see cref="ReceivingDfiIdentification"/> followed by <see cref="CheckDigit"/>.</summary>
    public string RoutingNumber => ReceivingDfiIdentification + CheckDigit;

    /// <summary>The receiver's account number, trimmed.</summary>
    public string DfiAccountNumber { get; }

    /// <summary>The amount in dollars (the file holds cents).</summary>
    public decimal Amount { get; }

    /// <summary>Individual ID number or company identification number (positions 40-54); empty when blank.</summary>
    public string IdentificationNumber { get; }

    /// <summary>Individual or receiving company name; empty when blank. For CTX this is positions 59-74.</summary>
    public string ReceiverName { get; }

    /// <summary>Two-character discretionary data, or the payment type code for WEB and TEL; empty when blank.</summary>
    public string DiscretionaryData { get; }

    /// <summary><see langword="true"/> when addenda records follow this entry.</summary>
    public bool AddendaRecordIndicator { get; }

    /// <summary>The 15-digit trace number (8-digit ODFI + 7-digit sequence).</summary>
    public string TraceNumber { get; }

    /// <summary>CTX only: the declared number of addenda records (positions 55-58). <see langword="null"/> for every other SEC code.</summary>
    public int? NumberOfAddendaRecords { get; }

    /// <summary>Whether <see cref="TransactionCode"/> is a credit.</summary>
    public bool IsCredit => TransactionCodes.IsCredit(TransactionCode);

    /// <summary>Whether <see cref="TransactionCode"/> is a debit.</summary>
    public bool IsDebit => TransactionCodes.IsDebit(TransactionCode);
}
