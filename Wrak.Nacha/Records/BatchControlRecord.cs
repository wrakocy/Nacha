namespace Wrak.Nacha.Records;

/// <summary>The Batch Control record (type 8).</summary>
public sealed class BatchControlRecord : NachaRecord
{
    /// <summary>Initializes a new instance of the <see cref="BatchControlRecord"/> class.</summary>
    /// <param name="serviceClassCode">Service class code.</param>
    /// <param name="entryAddendaCount">Number of entry detail and addenda records in the batch.</param>
    /// <param name="entryHash">Sum of the receiving DFI identifications, low 10 digits.</param>
    /// <param name="totalDebitAmount">Total debits in dollars.</param>
    /// <param name="totalCreditAmount">Total credits in dollars.</param>
    /// <param name="companyIdentification">Originator's company ID.</param>
    /// <param name="messageAuthenticationCode">Optional message authentication code.</param>
    /// <param name="originatingDfiIdentification">First 8 digits of the ODFI's routing number.</param>
    /// <param name="batchNumber">Batch number.</param>
    /// <param name="rawLine">The source line, if parsed from text.</param>
    /// <param name="lineNumber">The source line number, if parsed from text.</param>
    public BatchControlRecord(
        ServiceClassCode serviceClassCode,
        int entryAddendaCount,
        long entryHash,
        decimal totalDebitAmount,
        decimal totalCreditAmount,
        string companyIdentification,
        string messageAuthenticationCode,
        string originatingDfiIdentification,
        int batchNumber,
        string? rawLine = null,
        int? lineNumber = null)
        : base(rawLine, lineNumber)
    {
        ServiceClassCode = serviceClassCode;
        EntryAddendaCount = entryAddendaCount;
        EntryHash = entryHash;
        TotalDebitAmount = totalDebitAmount;
        TotalCreditAmount = totalCreditAmount;
        CompanyIdentification = Required(companyIdentification, nameof(companyIdentification));
        MessageAuthenticationCode = Required(messageAuthenticationCode, nameof(messageAuthenticationCode));
        OriginatingDfiIdentification = Required(originatingDfiIdentification, nameof(originatingDfiIdentification));
        BatchNumber = batchNumber;
    }

    /// <inheritdoc />
    public override RecordType RecordType => RecordType.BatchControl;

    /// <summary>Service class code.</summary>
    public ServiceClassCode ServiceClassCode { get; }

    /// <summary>Declared number of entry detail and addenda records in the batch.</summary>
    public int EntryAddendaCount { get; }

    /// <summary>Declared entry hash.</summary>
    public long EntryHash { get; }

    /// <summary>Declared total debits in dollars.</summary>
    public decimal TotalDebitAmount { get; }

    /// <summary>Declared total credits in dollars.</summary>
    public decimal TotalCreditAmount { get; }

    /// <summary>Originator's company ID.</summary>
    public string CompanyIdentification { get; }

    /// <summary>Message authentication code; empty when blank.</summary>
    public string MessageAuthenticationCode { get; }

    /// <summary>The 8-digit originating DFI identification (leading zeros kept).</summary>
    public string OriginatingDfiIdentification { get; }

    /// <summary>Batch number.</summary>
    public int BatchNumber { get; }
}
