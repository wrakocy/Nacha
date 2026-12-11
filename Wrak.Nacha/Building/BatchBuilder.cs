using System.Globalization;
using Wrak.Nacha.Records;

namespace Wrak.Nacha.Building;

/// <summary>
/// Collects the values of one batch for <see cref="NachaFileBuilder"/>. Get one from
/// <see cref="NachaFileBuilder.AddBatch(ServiceClassCode, string, string, string, string, DateTime, string)"/>,
/// <see cref="NachaFileBuilder.AddBatch(string, string, string, string, DateTime)"/> or <see cref="NachaFileBuilder.WithBatch"/>.
/// </summary>
public sealed class BatchBuilder
{
    private const int MaxTraceSequence = 9_999_999;

    private readonly string _standardEntryClassCode;
    private readonly string _companyName;
    private readonly string _companyIdentification;
    private readonly string _companyEntryDescription;
    private readonly DateTime _effectiveEntryDate;
    private readonly List<EntryBuilder> _entries = new();
    private ServiceClassCode? _serviceClassCode;
    private string? _originatingDfiIdentification;
    private string _companyDiscretionaryData = string.Empty;
    private string _companyDescriptiveDate = string.Empty;
    private char _originatorStatusCode = '1';

    internal BatchBuilder(
        ServiceClassCode? serviceClassCode,
        string standardEntryClassCode,
        string companyName,
        string companyIdentification,
        string companyEntryDescription,
        DateTime effectiveEntryDate,
        string? originatingDfiIdentification)
    {
        _serviceClassCode = serviceClassCode;
        _standardEntryClassCode = standardEntryClassCode ?? throw new ArgumentNullException(nameof(standardEntryClassCode));
        _companyName = companyName ?? throw new ArgumentNullException(nameof(companyName));
        _companyIdentification = companyIdentification ?? throw new ArgumentNullException(nameof(companyIdentification));
        _companyEntryDescription = companyEntryDescription ?? throw new ArgumentNullException(nameof(companyEntryDescription));
        _effectiveEntryDate = effectiveEntryDate.Date;
        _originatingDfiIdentification = originatingDfiIdentification;
    }

    /// <summary>
    /// Sets the service class code, which overrides the value otherwise worked out from the entries. State it when the
    /// direction matters: a derived value always agrees with the entries, so only a stated one lets the validator flag a
    /// debit in a credits-only batch.
    /// </summary>
    /// <param name="serviceClassCode">The service class code.</param>
    /// <returns>This builder.</returns>
    public BatchBuilder WithServiceClassCode(ServiceClassCode serviceClassCode)
    {
        _serviceClassCode = serviceClassCode;
        return this;
    }

    /// <summary>
    /// Sets the originating DFI identification of this batch, which overrides the one given to
    /// <see cref="NachaFileBuilder.WithOriginatingDfiIdentification"/> and the one given to the long form of
    /// <see cref="NachaFileBuilder.AddBatch(ServiceClassCode, string, string, string, string, DateTime, string)"/>. It starts every trace number in the batch.
    /// </summary>
    /// <param name="originatingDfiIdentification">The first 8 digits of the ODFI's routing number.</param>
    /// <returns>This builder.</returns>
    public BatchBuilder WithOriginatingDfiIdentification(string originatingDfiIdentification)
    {
        _originatingDfiIdentification = originatingDfiIdentification ?? throw new ArgumentNullException(nameof(originatingDfiIdentification));
        return this;
    }

    /// <summary>Sets the company discretionary data of the batch header. The default is blank.</summary>
    /// <param name="data">The originator-defined data.</param>
    /// <returns>This builder.</returns>
    public BatchBuilder WithCompanyDiscretionaryData(string data)
    {
        _companyDiscretionaryData = data ?? throw new ArgumentNullException(nameof(data));
        return this;
    }

    /// <summary>Sets the company descriptive date of the batch header. The default is blank.</summary>
    /// <param name="date">The free-text date.</param>
    /// <returns>This builder.</returns>
    public BatchBuilder WithCompanyDescriptiveDate(string date)
    {
        _companyDescriptiveDate = date ?? throw new ArgumentNullException(nameof(date));
        return this;
    }

    /// <summary>Sets the originator status code. The default is <c>'1'</c>.</summary>
    /// <param name="code">The status code.</param>
    /// <returns>This builder.</returns>
    public BatchBuilder WithOriginatorStatusCode(char code)
    {
        _originatorStatusCode = code;
        return this;
    }

    /// <summary>
    /// Adds an entry. The routing number is split into the 8-digit DFI identification and the check digit exactly as
    /// given; the check digit is not recomputed, so a mistyped number is left for the validator to catch.
    /// </summary>
    /// <param name="transactionCode">The two-digit transaction code, such as 22 for a checking credit.</param>
    /// <param name="routingNumber">The receiver's 9-character routing number.</param>
    /// <param name="dfiAccountNumber">The receiver's account number.</param>
    /// <param name="amount">The amount in dollars.</param>
    /// <param name="receiverName">The receiver's name.</param>
    /// <param name="identificationNumber">The individual or company identification number.</param>
    /// <returns>The builder for the new entry.</returns>
    /// <exception cref="ArgumentException"><paramref name="routingNumber"/> is not 9 characters long.</exception>
    public EntryBuilder AddEntry(int transactionCode, string routingNumber, string dfiAccountNumber, decimal amount, string receiverName, string identificationNumber = "")
    {
        var entry = new EntryBuilder(transactionCode, routingNumber, dfiAccountNumber, amount, receiverName, identificationNumber);
        _entries.Add(entry);
        return entry;
    }

    /// <summary>
    /// Adds an entry and returns this builder, so entries chain. The routing number is split as in
    /// <see cref="AddEntry"/>. The optional <paramref name="configure"/> runs before the entry is added, so an exception
    /// in it leaves this batch unchanged. To give an entry addenda but no identification number, pass it by name
    /// (<c>configure: e =&gt; ...</c>), because the sixth positional parameter is the identification number.
    /// </summary>
    /// <param name="transactionCode">The two-digit transaction code, such as <see cref="TransactionCode.CheckingCredit"/>.</param>
    /// <param name="routingNumber">The receiver's 9-character routing number.</param>
    /// <param name="dfiAccountNumber">The receiver's account number.</param>
    /// <param name="amount">The amount in dollars.</param>
    /// <param name="receiverName">The receiver's name.</param>
    /// <param name="identificationNumber">The individual or company identification number.</param>
    /// <param name="configure">Sets the entry's options, such as addenda. It may be <see langword="null"/>.</param>
    /// <returns>This builder.</returns>
    /// <exception cref="ArgumentException"><paramref name="routingNumber"/> is not 9 characters long.</exception>
    public BatchBuilder WithEntry(int transactionCode, string routingNumber, string dfiAccountNumber, decimal amount, string receiverName, string identificationNumber = "", Action<EntryBuilder>? configure = null)
    {
        var entry = new EntryBuilder(transactionCode, routingNumber, dfiAccountNumber, amount, receiverName, identificationNumber);
        configure?.Invoke(entry);
        _entries.Add(entry);
        return this;
    }

    internal Batch Build(int batchNumber, ref int sequence, string? fileOriginatingDfiIdentification = null)
    {
        var originatingDfiIdentification = _originatingDfiIdentification ?? fileOriginatingDfiIdentification
            ?? throw new InvalidOperationException($"Batch {batchNumber} has no originating DFI identification; set it with WithOriginatingDfiIdentification on the file or the batch.");
        var serviceClassCode = _serviceClassCode ?? DeriveServiceClassCode();

        var header = new BatchHeaderRecord(
            serviceClassCode,
            _companyName,
            _companyDiscretionaryData,
            _companyIdentification,
            _standardEntryClassCode,
            _companyEntryDescription,
            _companyDescriptiveDate,
            _effectiveEntryDate,
            string.Empty,
            _originatorStatusCode,
            originatingDfiIdentification,
            batchNumber);

        var isCtx = _standardEntryClassCode == StandardEntryClass.Ctx;
        var entries = new List<Entry>(_entries.Count);
        foreach (var entry in _entries)
        {
            sequence++;
            if (sequence > MaxTraceSequence)
            {
                throw new ArgumentException("The file has more entries than a 7-digit trace number sequence can number.");
            }

            var trace = originatingDfiIdentification + sequence.ToString("0000000", CultureInfo.InvariantCulture);
            entries.Add(entry.Build(trace, sequence, isCtx));
        }

        var control = new BatchControlRecord(serviceClassCode, 0, 0, 0m, 0m, _companyIdentification, string.Empty, originatingDfiIdentification, batchNumber);
        return new Batch(header, entries, control);
    }

    private ServiceClassCode DeriveServiceClassCode()
    {
        if (_entries.Count == 0)
        {
            return ServiceClassCode.MixedDebitsAndCredits;
        }

        var allCredits = true;
        var allDebits = true;
        foreach (var entry in _entries)
        {
            allCredits &= TransactionCode.IsCredit(entry.Code);
            allDebits &= TransactionCode.IsDebit(entry.Code);
        }

        return allCredits ? ServiceClassCode.CreditsOnly : allDebits ? ServiceClassCode.DebitsOnly : ServiceClassCode.MixedDebitsAndCredits;
    }
}
