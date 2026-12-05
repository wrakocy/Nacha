namespace Wrak.Nacha.Layouts;

/// <summary>
/// Field positions of the Entry Detail record (type 6). Positions 1-39 and 79-94 are common to every SEC code;
/// positions 40-78 are generic except for CTX.
/// </summary>
internal static class EntryDetailLayout
{
    public static readonly FieldDefinition RecordType = Layouts.RecordLayout.RecordType;
    public static readonly FieldDefinition TransactionCode = new("Transaction Code", 2, 2, FieldFormat.Numeric);
    public static readonly FieldDefinition ReceivingDfiIdentification = new("Receiving DFI Identification", 4, 8, FieldFormat.Numeric);
    public static readonly FieldDefinition CheckDigit = new("Check Digit", 12, 1, FieldFormat.Numeric);
    public static readonly FieldDefinition DfiAccountNumber = new("DFI Account Number", 13, 17, FieldFormat.Alphanumeric);
    public static readonly FieldDefinition Amount = new("Amount", 30, 10, FieldFormat.Amount);

    // Positions 40-78, generic (PPD, CCD, WEB, TEL and the rest).
    public static readonly FieldDefinition IdentificationNumber = new("Identification Number", 40, 15, FieldFormat.Alphanumeric);
    public static readonly FieldDefinition ReceiverName = new("Receiver Name", 55, 22, FieldFormat.Alphanumeric);
    public static readonly FieldDefinition DiscretionaryData = new("Discretionary Data", 77, 2, FieldFormat.Alphanumeric);

    // Positions 40-78, CTX variant.
    public static readonly FieldDefinition CtxIdentificationNumber = new("Identification Number", 40, 15, FieldFormat.Alphanumeric);
    public static readonly FieldDefinition CtxNumberOfAddendaRecords = new("Number of Addenda Records", 55, 4, FieldFormat.Numeric);
    public static readonly FieldDefinition CtxReceiverName = new("Receiving Company Name", 59, 16, FieldFormat.Alphanumeric);
    public static readonly FieldDefinition CtxReserved = new("Reserved", 75, 2, FieldFormat.Alphanumeric);
    public static readonly FieldDefinition CtxDiscretionaryData = new("Discretionary Data", 77, 2, FieldFormat.Alphanumeric);

    public static readonly FieldDefinition AddendaRecordIndicator = new("Addenda Record Indicator", 79, 1, FieldFormat.Numeric);
    public static readonly FieldDefinition TraceNumber = new("Trace Number", 80, 15, FieldFormat.Numeric);

    /// <summary>Every field of the generic variant, in position order.</summary>
    public static IReadOnlyList<FieldDefinition> Generic { get; } = new[]
    {
        RecordType, TransactionCode, ReceivingDfiIdentification, CheckDigit, DfiAccountNumber, Amount,
        IdentificationNumber, ReceiverName, DiscretionaryData, AddendaRecordIndicator, TraceNumber,
    };

    /// <summary>Every field of the CTX variant, in position order.</summary>
    public static IReadOnlyList<FieldDefinition> Ctx { get; } = new[]
    {
        RecordType, TransactionCode, ReceivingDfiIdentification, CheckDigit, DfiAccountNumber, Amount,
        CtxIdentificationNumber, CtxNumberOfAddendaRecords, CtxReceiverName, CtxReserved, CtxDiscretionaryData,
        AddendaRecordIndicator, TraceNumber,
    };
}
