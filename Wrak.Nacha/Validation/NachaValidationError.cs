namespace Wrak.Nacha.Validation;

/// <summary>The business rule a <see cref="NachaValidationError"/> reports as broken.</summary>
public enum NachaValidationCode
{
    /// <summary>An entry's receiving DFI identification and check digit are not a valid routing number.</summary>
    InvalidRoutingNumber,

    /// <summary>A Batch Control's entry/addenda count differs from the batch.</summary>
    BatchEntryAddendaCountMismatch,

    /// <summary>A Batch Control's entry hash differs from the sum of the batch's receiving DFI identifications.</summary>
    BatchEntryHashMismatch,

    /// <summary>A Batch Control's total debit amount differs from the sum of the batch's debit entries.</summary>
    BatchTotalDebitMismatch,

    /// <summary>A Batch Control's total credit amount differs from the sum of the batch's credit entries.</summary>
    BatchTotalCreditMismatch,

    /// <summary>A Batch Control's service class code differs from its Batch Header.</summary>
    BatchServiceClassCodeMismatch,

    /// <summary>A Batch Control's company identification differs from its Batch Header.</summary>
    BatchCompanyIdentificationMismatch,

    /// <summary>A Batch Control's originating DFI identification differs from its Batch Header.</summary>
    BatchOriginatingDfiMismatch,

    /// <summary>A Batch Control's batch number differs from its Batch Header.</summary>
    BatchNumberMismatch,

    /// <summary>A batch number is not greater than the previous batch's.</summary>
    BatchNumberNotAscending,

    /// <summary>A trace number is not greater than the previous entry's in the same batch.</summary>
    TraceNumberNotAscending,

    /// <summary>A batch with service class code 220 (credits only) holds a debit.</summary>
    DebitInCreditsOnlyBatch,

    /// <summary>A batch with service class code 225 (debits only) holds a credit.</summary>
    CreditInDebitsOnlyBatch,

    /// <summary>An entry's addenda record indicator disagrees with whether addenda follow it.</summary>
    AddendaIndicatorMismatch,

    /// <summary>An addenda's sequence number or trace number does not tie it to its entry.</summary>
    AddendaEntrySequenceMismatch,

    /// <summary>An entry has more addenda records than its SEC code allows.</summary>
    TooManyAddenda,

    /// <summary>The File Control's batch count differs from the file.</summary>
    FileBatchCountMismatch,

    /// <summary>The File Control's entry/addenda count differs from the file.</summary>
    FileEntryAddendaCountMismatch,

    /// <summary>The File Control's entry hash differs from the file.</summary>
    FileEntryHashMismatch,

    /// <summary>The File Control's total debit amount differs from the file.</summary>
    FileTotalDebitMismatch,

    /// <summary>The File Control's total credit amount differs from the file.</summary>
    FileTotalCreditMismatch,

    /// <summary>The File Control's block count differs from the number of records divided by ten, rounded up.</summary>
    FileBlockCountMismatch,

    /// <summary>The records plus the filler lines in the source text are not a multiple of ten.</summary>
    FillerLineCountInvalid,

    /// <summary>A field holds a character outside ASCII 0x20-0x7E.</summary>
    InvalidCharacter,
}

/// <summary>One broken business rule found by <see cref="NachaFileValidator"/>.</summary>
public sealed class NachaValidationError
{
    /// <summary>Initializes a new instance of the <see cref="NachaValidationError"/> class.</summary>
    /// <param name="code">The rule that was broken.</param>
    /// <param name="message">A human-readable description.</param>
    /// <param name="lineNumber">The 1-based source line, or <see langword="null"/> when the model was built in code.</param>
    public NachaValidationError(NachaValidationCode code, string message, int? lineNumber = null)
    {
        Code = code;
        Message = message ?? throw new ArgumentNullException(nameof(message));
        LineNumber = lineNumber;
    }

    /// <summary>The rule that was broken.</summary>
    public NachaValidationCode Code { get; }

    /// <summary>A human-readable description.</summary>
    public string Message { get; }

    /// <summary>The 1-based source line, or <see langword="null"/> when the model was built in code.</summary>
    public int? LineNumber { get; }

    /// <inheritdoc />
    public override string ToString() =>
        LineNumber.HasValue ? $"Line {LineNumber.Value}: {Message} ({Code})" : $"{Message} ({Code})";
}
