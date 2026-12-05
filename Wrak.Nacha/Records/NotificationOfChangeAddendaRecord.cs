namespace Wrak.Nacha.Records;

/// <summary>A Notification of Change Addenda record (type 7, addenda type 98).</summary>
public sealed class NotificationOfChangeAddendaRecord : AddendaRecord
{
    /// <summary>Initializes a new instance of the <see cref="NotificationOfChangeAddendaRecord"/> class.</summary>
    /// <param name="changeCode">The change code (C01-C14, C61-C69).</param>
    /// <param name="originalEntryTraceNumber">Trace number of the entry being corrected.</param>
    /// <param name="originalReceivingDfiIdentification">Receiving DFI of the original entry.</param>
    /// <param name="correctedData">The corrected data.</param>
    /// <param name="traceNumber">Trace number of this entry.</param>
    /// <param name="rawLine">The source line, if parsed from text.</param>
    /// <param name="lineNumber">The source line number, if parsed from text.</param>
    public NotificationOfChangeAddendaRecord(
        string changeCode,
        string originalEntryTraceNumber,
        string originalReceivingDfiIdentification,
        string correctedData,
        string traceNumber,
        string? rawLine = null,
        int? lineNumber = null)
        : base(NotificationOfChangeTypeCode, rawLine, lineNumber)
    {
        ChangeCode = Required(changeCode, nameof(changeCode));
        OriginalEntryTraceNumber = Required(originalEntryTraceNumber, nameof(originalEntryTraceNumber));
        OriginalReceivingDfiIdentification = Required(originalReceivingDfiIdentification, nameof(originalReceivingDfiIdentification));
        CorrectedData = Required(correctedData, nameof(correctedData));
        TraceNumber = Required(traceNumber, nameof(traceNumber));
    }

    /// <summary>The change code, for example <c>C01</c>.</summary>
    public string ChangeCode { get; }

    /// <summary>Trace number of the entry being corrected.</summary>
    public string OriginalEntryTraceNumber { get; }

    /// <summary>The 8-digit receiving DFI identification of the original entry.</summary>
    public string OriginalReceivingDfiIdentification { get; }

    /// <summary>The corrected data, trimmed.</summary>
    public string CorrectedData { get; }

    /// <summary>The trace number of this entry (positions 80-94).</summary>
    public string TraceNumber { get; }
}
