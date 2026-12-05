namespace Wrak.Nacha.Records;

/// <summary>The Batch Header record (type 5).</summary>
public sealed class BatchHeaderRecord : NachaRecord
{
    /// <summary>Initializes a new instance of the <see cref="BatchHeaderRecord"/> class.</summary>
    /// <param name="serviceClassCode">Service class code.</param>
    /// <param name="companyName">Originator's name.</param>
    /// <param name="companyDiscretionaryData">Originator-defined data.</param>
    /// <param name="companyIdentification">Originator's company ID.</param>
    /// <param name="standardEntryClassCode">Three-letter SEC code.</param>
    /// <param name="companyEntryDescription">Purpose of the entries (for example <c>PAYROLL</c>).</param>
    /// <param name="companyDescriptiveDate">Free-text date chosen by the originator.</param>
    /// <param name="effectiveEntryDate">Date the originator wants the entries to settle.</param>
    /// <param name="settlementDate">Julian settlement date; blank from an originator, filled in by an operator.</param>
    /// <param name="originatorStatusCode">Originator status code.</param>
    /// <param name="originatingDfiIdentification">First 8 digits of the ODFI's routing number.</param>
    /// <param name="batchNumber">Batch number.</param>
    /// <param name="rawLine">The source line, if parsed from text.</param>
    /// <param name="lineNumber">The source line number, if parsed from text.</param>
    public BatchHeaderRecord(
        ServiceClassCode serviceClassCode,
        string companyName,
        string companyDiscretionaryData,
        string companyIdentification,
        string standardEntryClassCode,
        string companyEntryDescription,
        string companyDescriptiveDate,
        DateTime effectiveEntryDate,
        string settlementDate,
        char originatorStatusCode,
        string originatingDfiIdentification,
        int batchNumber,
        string? rawLine = null,
        int? lineNumber = null)
        : base(rawLine, lineNumber)
    {
        ServiceClassCode = serviceClassCode;
        CompanyName = Required(companyName, nameof(companyName));
        CompanyDiscretionaryData = Required(companyDiscretionaryData, nameof(companyDiscretionaryData));
        CompanyIdentification = Required(companyIdentification, nameof(companyIdentification));
        StandardEntryClassCode = Required(standardEntryClassCode, nameof(standardEntryClassCode));
        CompanyEntryDescription = Required(companyEntryDescription, nameof(companyEntryDescription));
        CompanyDescriptiveDate = Required(companyDescriptiveDate, nameof(companyDescriptiveDate));
        EffectiveEntryDate = effectiveEntryDate;
        SettlementDate = Required(settlementDate, nameof(settlementDate));
        OriginatorStatusCode = originatorStatusCode;
        OriginatingDfiIdentification = Required(originatingDfiIdentification, nameof(originatingDfiIdentification));
        BatchNumber = batchNumber;
    }

    /// <inheritdoc />
    public override RecordType RecordType => RecordType.BatchHeader;

    /// <summary>Service class code (200 mixed, 220 credits only, 225 debits only, 280 ADV).</summary>
    public ServiceClassCode ServiceClassCode { get; }

    /// <summary>Originator's name.</summary>
    public string CompanyName { get; }

    /// <summary>Originator-defined data; empty when blank.</summary>
    public string CompanyDiscretionaryData { get; }

    /// <summary>Originator's company ID.</summary>
    public string CompanyIdentification { get; }

    /// <summary>Three-letter Standard Entry Class code.</summary>
    public string StandardEntryClassCode { get; }

    /// <summary>Purpose of the entries.</summary>
    public string CompanyEntryDescription { get; }

    /// <summary>Free-text descriptive date; empty when blank.</summary>
    public string CompanyDescriptiveDate { get; }

    /// <summary>The date the originator wants the entries to settle (year is 2000 + YY).</summary>
    public DateTime EffectiveEntryDate { get; }

    /// <summary>The Julian settlement date as written in the file; empty when blank.</summary>
    public string SettlementDate { get; }

    /// <summary>Originator status code.</summary>
    public char OriginatorStatusCode { get; }

    /// <summary>The 8-digit originating DFI identification (leading zeros kept).</summary>
    public string OriginatingDfiIdentification { get; }

    /// <summary>Batch number.</summary>
    public int BatchNumber { get; }
}
