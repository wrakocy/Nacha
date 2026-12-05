namespace Wrak.Nacha.Records;

/// <summary>A Return Addenda record (type 7, addenda type 99).</summary>
public sealed class ReturnAddendaRecord : AddendaRecord
{
    /// <summary>Initializes a new instance of the <see cref="ReturnAddendaRecord"/> class.</summary>
    /// <param name="returnReasonCode">The return reason code (R01...).</param>
    /// <param name="originalEntryTraceNumber">Trace number of the returned entry.</param>
    /// <param name="dateOfDeath">Date of death, if given.</param>
    /// <param name="originalReceivingDfiIdentification">Receiving DFI of the original entry.</param>
    /// <param name="addendaInformation">Free-text information.</param>
    /// <param name="traceNumber">Trace number of this entry.</param>
    /// <param name="rawLine">The source line, if parsed from text.</param>
    /// <param name="lineNumber">The source line number, if parsed from text.</param>
    public ReturnAddendaRecord(
        string returnReasonCode,
        string originalEntryTraceNumber,
        DateTime? dateOfDeath,
        string originalReceivingDfiIdentification,
        string addendaInformation,
        string traceNumber,
        string? rawLine = null,
        int? lineNumber = null)
        : base(ReturnTypeCode, rawLine, lineNumber)
    {
        ReturnReasonCode = Required(returnReasonCode, nameof(returnReasonCode));
        OriginalEntryTraceNumber = Required(originalEntryTraceNumber, nameof(originalEntryTraceNumber));
        DateOfDeath = dateOfDeath;
        OriginalReceivingDfiIdentification = Required(originalReceivingDfiIdentification, nameof(originalReceivingDfiIdentification));
        AddendaInformation = Required(addendaInformation, nameof(addendaInformation));
        TraceNumber = Required(traceNumber, nameof(traceNumber));
    }

    /// <summary>The return reason code, for example <c>R01</c>.</summary>
    public string ReturnReasonCode { get; }

    /// <summary>Trace number of the returned entry.</summary>
    public string OriginalEntryTraceNumber { get; }

    /// <summary>Date of death (R14/R15), or <see langword="null"/> when blank.</summary>
    public DateTime? DateOfDeath { get; }

    /// <summary>The 8-digit receiving DFI identification of the original entry.</summary>
    public string OriginalReceivingDfiIdentification { get; }

    /// <summary>Free-text information, trimmed.</summary>
    public string AddendaInformation { get; }

    /// <summary>The trace number of this entry (positions 80-94).</summary>
    public string TraceNumber { get; }
}
