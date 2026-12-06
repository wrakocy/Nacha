using System.Collections.Concurrent;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Reflection;
using Wrak.Nacha.Records;

namespace Wrak.Nacha.Validation;

/// <summary>
/// Checks a <see cref="NachaFile"/> against Nacha business rules: routing-number check digits, control-record
/// counts, hashes and totals, batch and trace numbering, addenda rules, service class code rules and the
/// allowed character set. It works on the model alone, so it also validates a file built in code. It reports every
/// problem it finds and never throws for a broken rule.
/// </summary>
public sealed class NachaFileValidator
{
    private const long HashModulus = 10_000_000_000;
    private const int MaxCtxAddenda = 9999;

    private static readonly ConcurrentDictionary<Type, PropertyInfo[]> TextProperties = new();

    /// <summary>Validates a file.</summary>
    /// <param name="file">The file to check.</param>
    /// <returns>Every broken rule found; empty when the file is valid.</returns>
    public IReadOnlyList<NachaValidationError> Validate(NachaFile file)
    {
        if (file == null)
        {
            throw new ArgumentNullException(nameof(file));
        }

        var errors = new List<NachaValidationError>();
        CheckCharacters(file.Header, errors);

        var recordCount = 2;
        var entryAddendaCount = 0;
        long hash = 0;
        decimal debits = 0;
        decimal credits = 0;
        BatchHeaderRecord? previousHeader = null;

        foreach (var batch in file.Batches)
        {
            if (previousHeader != null && batch.Header.BatchNumber <= previousHeader.BatchNumber)
            {
                errors.Add(Error(
                    NachaValidationCode.BatchNumberNotAscending,
                    $"Batch number {batch.Header.BatchNumber} does not follow batch number {previousHeader.BatchNumber}.",
                    batch.Header));
            }

            previousHeader = batch.Header;

            var totals = ValidateBatch(batch, errors);
            recordCount += 2 + totals.RecordCount;
            entryAddendaCount += totals.RecordCount;
            hash = (hash + totals.Hash) % HashModulus;
            debits += totals.Debits;
            credits += totals.Credits;
        }

        CheckCharacters(file.Control, errors);

        var control = file.Control;

        if (control.BatchCount != file.Batches.Count)
        {
            errors.Add(Mismatch(NachaValidationCode.FileBatchCountMismatch, "File batch count", control.BatchCount, file.Batches.Count, control));
        }

        if (control.EntryAddendaCount != entryAddendaCount)
        {
            errors.Add(Mismatch(NachaValidationCode.FileEntryAddendaCountMismatch, "File entry/addenda count", control.EntryAddendaCount, entryAddendaCount, control));
        }

        if (control.EntryHash != hash)
        {
            errors.Add(Mismatch(NachaValidationCode.FileEntryHashMismatch, "File entry hash", control.EntryHash, hash, control));
        }

        if (control.TotalDebitAmount != debits)
        {
            errors.Add(Mismatch(NachaValidationCode.FileTotalDebitMismatch, "File total debit amount", control.TotalDebitAmount, debits, control));
        }

        if (control.TotalCreditAmount != credits)
        {
            errors.Add(Mismatch(NachaValidationCode.FileTotalCreditMismatch, "File total credit amount", control.TotalCreditAmount, credits, control));
        }

        var blocks = (recordCount + 9) / 10;
        if (control.BlockCount != blocks)
        {
            errors.Add(Mismatch(NachaValidationCode.FileBlockCountMismatch, "File block count", control.BlockCount, blocks, control));
        }

        if (file.FillerLineCount.HasValue && (recordCount + file.FillerLineCount.Value) % 10 != 0)
        {
            errors.Add(new NachaValidationError(
                NachaValidationCode.FillerLineCountInvalid,
                $"{recordCount} records and {file.FillerLineCount.Value} filler lines is not a multiple of 10 lines.",
                control.LineNumber));
        }

        return new ReadOnlyCollection<NachaValidationError>(errors);
    }

    private static BatchTotals ValidateBatch(Batch batch, List<NachaValidationError> errors)
    {
        var header = batch.Header;
        var control = batch.Control;
        CheckCharacters(header, errors);

        var recordCount = 0;
        long hash = 0;
        decimal debits = 0;
        decimal credits = 0;
        long previousTrace = -1;

        foreach (var entry in batch.Entries)
        {
            var detail = entry.Detail;
            CheckCharacters(detail, errors);
            recordCount += 1 + entry.Addenda.Count;

            if (!HasValidCheckDigit(detail))
            {
                errors.Add(Error(
                    NachaValidationCode.InvalidRoutingNumber,
                    $"Routing number {detail.RoutingNumber} has an invalid check digit.",
                    detail));
            }

            if (long.TryParse(detail.ReceivingDfiIdentification, NumberStyles.None, CultureInfo.InvariantCulture, out var rdfi))
            {
                hash = (hash + rdfi) % HashModulus;
            }

            if (detail.IsDebit)
            {
                debits += detail.Amount;
            }
            else if (detail.IsCredit)
            {
                credits += detail.Amount;
            }

            if (header.ServiceClassCode == ServiceClassCode.CreditsOnly && detail.IsDebit)
            {
                errors.Add(Error(
                    NachaValidationCode.DebitInCreditsOnlyBatch,
                    $"Entry {detail.TraceNumber} is a debit (transaction code {detail.TransactionCode}) in a credits-only batch (service class 220).",
                    detail));
            }

            if (header.ServiceClassCode == ServiceClassCode.DebitsOnly && detail.IsCredit)
            {
                errors.Add(Error(
                    NachaValidationCode.CreditInDebitsOnlyBatch,
                    $"Entry {detail.TraceNumber} is a credit (transaction code {detail.TransactionCode}) in a debits-only batch (service class 225).",
                    detail));
            }

            if (long.TryParse(detail.TraceNumber, NumberStyles.None, CultureInfo.InvariantCulture, out var trace))
            {
                if (trace <= previousTrace)
                {
                    errors.Add(Error(
                        NachaValidationCode.TraceNumberNotAscending,
                        $"Trace number {detail.TraceNumber} does not ascend within batch {header.BatchNumber}.",
                        detail));
                }

                previousTrace = trace;
            }

            ValidateAddenda(header, entry, errors);
        }

        CheckCharacters(control, errors);

        if (control.ServiceClassCode != header.ServiceClassCode)
        {
            errors.Add(Mismatch(NachaValidationCode.BatchServiceClassCodeMismatch, "Batch control service class code", (int)control.ServiceClassCode, (int)header.ServiceClassCode, control));
        }

        if (control.CompanyIdentification != header.CompanyIdentification)
        {
            // No values in the message: the company identification is often a tax ID.
            errors.Add(Error(
                NachaValidationCode.BatchCompanyIdentificationMismatch,
                $"Batch control company identification does not match the header of batch {header.BatchNumber}.",
                control));
        }

        if (control.OriginatingDfiIdentification != header.OriginatingDfiIdentification)
        {
            errors.Add(Mismatch(NachaValidationCode.BatchOriginatingDfiMismatch, "Batch control originating DFI identification", control.OriginatingDfiIdentification, header.OriginatingDfiIdentification, control));
        }

        if (control.BatchNumber != header.BatchNumber)
        {
            errors.Add(Mismatch(NachaValidationCode.BatchNumberMismatch, "Batch control batch number", control.BatchNumber, header.BatchNumber, control));
        }

        if (control.EntryAddendaCount != recordCount)
        {
            errors.Add(Mismatch(NachaValidationCode.BatchEntryAddendaCountMismatch, "Batch entry/addenda count", control.EntryAddendaCount, recordCount, control));
        }

        if (control.EntryHash != hash)
        {
            errors.Add(Mismatch(NachaValidationCode.BatchEntryHashMismatch, "Batch entry hash", control.EntryHash, hash, control));
        }

        if (control.TotalDebitAmount != debits)
        {
            errors.Add(Mismatch(NachaValidationCode.BatchTotalDebitMismatch, "Batch total debit amount", control.TotalDebitAmount, debits, control));
        }

        if (control.TotalCreditAmount != credits)
        {
            errors.Add(Mismatch(NachaValidationCode.BatchTotalCreditMismatch, "Batch total credit amount", control.TotalCreditAmount, credits, control));
        }

        return new BatchTotals(recordCount, hash, debits, credits);
    }

    private static void ValidateAddenda(BatchHeaderRecord header, Entry entry, List<NachaValidationError> errors)
    {
        var detail = entry.Detail;
        if (detail.AddendaRecordIndicator != (entry.Addenda.Count > 0))
        {
            errors.Add(Error(
                NachaValidationCode.AddendaIndicatorMismatch,
                detail.AddendaRecordIndicator
                    ? $"Entry {detail.TraceNumber} says addenda follow but there are none."
                    : $"Entry {detail.TraceNumber} says no addenda follow but there are {entry.Addenda.Count}.",
                detail));
        }

        var limit = AddendaLimit(header.StandardEntryClassCode, detail);
        if (limit.HasValue && entry.Addenda.Count > limit.Value)
        {
            errors.Add(Error(
                NachaValidationCode.TooManyAddenda,
                $"Entry {detail.TraceNumber} has {entry.Addenda.Count} addenda but {header.StandardEntryClassCode} allows {limit.Value}.",
                detail));
        }

        foreach (var addenda in entry.Addenda)
        {
            CheckCharacters(addenda, errors);
            if (!AddendaTiesToEntry(addenda, detail))
            {
                errors.Add(Error(
                    NachaValidationCode.AddendaEntrySequenceMismatch,
                    $"Addenda type {addenda.AddendaTypeCode:00} does not match the trace number {detail.TraceNumber} of its entry.",
                    addenda));
            }
        }
    }

    private static int? AddendaLimit(string sec, EntryDetailRecord detail)
    {
        switch (sec)
        {
            case StandardEntryClass.Ppd:
            case StandardEntryClass.Ccd:
            case StandardEntryClass.Web:
                return 1;
            case StandardEntryClass.Tel:
                return 0;
            case StandardEntryClass.Ctx:
                return Math.Min(detail.NumberOfAddendaRecords ?? MaxCtxAddenda, MaxCtxAddenda);
            default:
                return null;
        }
    }

    private static bool AddendaTiesToEntry(AddendaRecord addenda, EntryDetailRecord detail)
    {
        switch (addenda)
        {
            case PaymentAddendaRecord payment:
                var trace = detail.TraceNumber;
                return trace.Length >= 7
                    && int.TryParse(trace.Substring(trace.Length - 7), NumberStyles.None, CultureInfo.InvariantCulture, out var sequence)
                    && sequence == payment.EntryDetailSequenceNumber;
            case NotificationOfChangeAddendaRecord noc:
                return noc.TraceNumber == detail.TraceNumber;
            case ReturnAddendaRecord returned:
                return returned.TraceNumber == detail.TraceNumber;
            default:
                return true;
        }
    }

    private static bool HasValidCheckDigit(EntryDetailRecord detail) =>
        RoutingNumber.TryComputeCheckDigit(detail.ReceivingDfiIdentification, out var expected)
        && detail.CheckDigit == (char)('0' + expected);

    private static void CheckCharacters(NachaRecord record, List<NachaValidationError> errors)
    {
        var properties = TextProperties.GetOrAdd(record.GetType(), FindTextProperties);
        foreach (var property in properties)
        {
            var value = property.GetValue(record);
            var text = value is char c ? c.ToString() : (string)value!;
            foreach (var ch in text)
            {
                if (ch < ' ' || ch > '~')
                {
                    errors.Add(Error(
                        NachaValidationCode.InvalidCharacter,
                        $"{property.Name} contains {CharText.CodePoint(ch)}, which is outside the allowed ASCII range 0x20-0x7E.",
                        record));
                    break;
                }
            }
        }
    }

    private static PropertyInfo[] FindTextProperties(Type type)
    {
        var result = new List<PropertyInfo>();
        foreach (var property in type.GetProperties(BindingFlags.Public | BindingFlags.Instance))
        {
            if (property.GetIndexParameters().Length == 0
                && (property.PropertyType == typeof(string) || property.PropertyType == typeof(char))
                && property.Name != nameof(NachaRecord.RawLine))
            {
                result.Add(property);
            }
        }

        return result.ToArray();
    }

    private static NachaValidationError Error(NachaValidationCode code, string message, NachaRecord record) =>
        new(code, message, record.LineNumber);

    private static NachaValidationError Mismatch<T>(NachaValidationCode code, string what, T declared, T actual, NachaRecord record) =>
        new(code, $"{what} is {declared} but the records give {actual}.", record.LineNumber);

    private readonly struct BatchTotals
    {
        public BatchTotals(int recordCount, long hash, decimal debits, decimal credits)
        {
            RecordCount = recordCount;
            Hash = hash;
            Debits = debits;
            Credits = credits;
        }

        public int RecordCount { get; }

        public long Hash { get; }

        public decimal Debits { get; }

        public decimal Credits { get; }
    }
}
