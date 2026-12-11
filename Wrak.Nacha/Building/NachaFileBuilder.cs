using Wrak.Nacha.Records;

namespace Wrak.Nacha.Building;

/// <summary>
/// Assembles a <see cref="NachaFile"/> from the values an originator supplies, and works out everything that follows
/// from them: batch numbers, trace numbers, addenda counts and sequence numbers, the header constants and every control
/// record. It does not check formats or business rules: use <see cref="Writing.NachaFileWriter"/> (format) and
/// <see cref="Validation.NachaFileValidator"/> (rules) on the result. It never reads the clock, so the output is deterministic.
/// </summary>
public sealed class NachaFileBuilder
{
    private readonly string _immediateDestination;
    private readonly string _immediateDestinationName;
    private readonly string _immediateOrigin;
    private readonly string _immediateOriginName;
    private readonly DateTime _fileCreation;
    private readonly List<BatchBuilder> _batches = new();
    private char _fileIdModifier = 'A';
    private string _referenceCode = string.Empty;
    private string? _originatingDfiIdentification;

    /// <summary>Initializes a new instance of the <see cref="NachaFileBuilder"/> class.</summary>
    /// <param name="immediateDestination">The receiving point's routing number or ID.</param>
    /// <param name="immediateDestinationName">The receiving point's name.</param>
    /// <param name="immediateOrigin">The sending point's routing number or 10-digit company ID.</param>
    /// <param name="immediateOriginName">The sending point's name.</param>
    /// <param name="fileCreation">When the file is created. The date and the time to the minute are used; seconds are dropped.</param>
    public NachaFileBuilder(string immediateDestination, string immediateDestinationName, string immediateOrigin, string immediateOriginName, DateTime fileCreation)
    {
        _immediateDestination = immediateDestination ?? throw new ArgumentNullException(nameof(immediateDestination));
        _immediateDestinationName = immediateDestinationName ?? throw new ArgumentNullException(nameof(immediateDestinationName));
        _immediateOrigin = immediateOrigin ?? throw new ArgumentNullException(nameof(immediateOrigin));
        _immediateOriginName = immediateOriginName ?? throw new ArgumentNullException(nameof(immediateOriginName));
        _fileCreation = fileCreation;
    }

    /// <summary>Sets the file ID modifier. The default is <c>'A'</c>.</summary>
    /// <param name="modifier">The modifier character.</param>
    /// <returns>This builder.</returns>
    public NachaFileBuilder WithFileIdModifier(char modifier)
    {
        _fileIdModifier = modifier;
        return this;
    }

    /// <summary>Sets the file header's reference code. The default is blank.</summary>
    /// <param name="referenceCode">The reference code.</param>
    /// <returns>This builder.</returns>
    public NachaFileBuilder WithReferenceCode(string referenceCode)
    {
        _referenceCode = referenceCode ?? throw new ArgumentNullException(nameof(referenceCode));
        return this;
    }

    /// <summary>
    /// Sets the originating DFI identification that every batch uses unless it sets its own. It is not worked out from
    /// the file header, because the ODFI is not reliably the immediate origin or destination.
    /// </summary>
    /// <param name="originatingDfiIdentification">The first 8 digits of the ODFI's routing number; it starts every trace number.</param>
    /// <returns>This builder.</returns>
    public NachaFileBuilder WithOriginatingDfiIdentification(string originatingDfiIdentification)
    {
        _originatingDfiIdentification = originatingDfiIdentification ?? throw new ArgumentNullException(nameof(originatingDfiIdentification));
        return this;
    }

    /// <summary>
    /// Adds a batch that uses the file's originating DFI identification and a service class code worked out from its
    /// entries when <see cref="Build"/> is called. Batches are numbered 1, 2, ... in the order they are added.
    /// </summary>
    /// <param name="standardEntryClassCode">The three-letter SEC code, such as <see cref="StandardEntryClass.Ppd"/>.</param>
    /// <param name="companyName">The originator's name.</param>
    /// <param name="companyIdentification">The originator's company ID.</param>
    /// <param name="companyEntryDescription">The purpose of the entries, such as <c>PAYROLL</c>.</param>
    /// <param name="effectiveEntryDate">The date the originator wants the entries to settle. The time of day is dropped, with no time-zone conversion.</param>
    /// <returns>The builder for the new batch.</returns>
    public BatchBuilder AddBatch(
        string standardEntryClassCode,
        string companyName,
        string companyIdentification,
        string companyEntryDescription,
        DateTime effectiveEntryDate)
    {
        var batch = new BatchBuilder(null, standardEntryClassCode, companyName, companyIdentification, companyEntryDescription, effectiveEntryDate, null);
        _batches.Add(batch);
        return batch;
    }

    /// <summary>
    /// Adds a batch and configures it in one step. <paramref name="configure"/> runs before the batch is added, so an
    /// exception in it leaves this builder unchanged. Otherwise it is the same as
    /// <see cref="AddBatch(string, string, string, string, DateTime)"/>.
    /// </summary>
    /// <param name="standardEntryClassCode">The three-letter SEC code, such as <see cref="StandardEntryClass.Ppd"/>.</param>
    /// <param name="companyName">The originator's name.</param>
    /// <param name="companyIdentification">The originator's company ID.</param>
    /// <param name="companyEntryDescription">The purpose of the entries, such as <c>PAYROLL</c>.</param>
    /// <param name="effectiveEntryDate">The date the originator wants the entries to settle. The time of day is dropped, with no time-zone conversion.</param>
    /// <param name="configure">Sets the batch's options and adds its entries.</param>
    /// <returns>This builder.</returns>
    public NachaFileBuilder WithBatch(
        string standardEntryClassCode,
        string companyName,
        string companyIdentification,
        string companyEntryDescription,
        DateTime effectiveEntryDate,
        Action<BatchBuilder> configure)
    {
        if (configure == null)
        {
            throw new ArgumentNullException(nameof(configure));
        }

        var batch = new BatchBuilder(null, standardEntryClassCode, companyName, companyIdentification, companyEntryDescription, effectiveEntryDate, null);
        configure(batch);
        _batches.Add(batch);
        return this;
    }

    /// <summary>Adds a batch. Batches are numbered 1, 2, ... in the order they are added.</summary>
    /// <param name="serviceClassCode">The service class code.</param>
    /// <param name="standardEntryClassCode">The three-letter SEC code, such as <c>PPD</c>.</param>
    /// <param name="companyName">The originator's name.</param>
    /// <param name="companyIdentification">The originator's company ID.</param>
    /// <param name="companyEntryDescription">The purpose of the entries, such as <c>PAYROLL</c>.</param>
    /// <param name="effectiveEntryDate">The date the originator wants the entries to settle. The time of day is dropped, with no time-zone conversion.</param>
    /// <param name="originatingDfiIdentification">The first 8 digits of the ODFI's routing number; it starts every trace number in the batch and beats the file's default.</param>
    /// <returns>The builder for the new batch.</returns>
    public BatchBuilder AddBatch(
        ServiceClassCode serviceClassCode,
        string standardEntryClassCode,
        string companyName,
        string companyIdentification,
        string companyEntryDescription,
        DateTime effectiveEntryDate,
        string originatingDfiIdentification)
    {
        if (originatingDfiIdentification == null)
        {
            throw new ArgumentNullException(nameof(originatingDfiIdentification));
        }

        var batch = new BatchBuilder(serviceClassCode, standardEntryClassCode, companyName, companyIdentification, companyEntryDescription, effectiveEntryDate, originatingDfiIdentification);
        _batches.Add(batch);
        return batch;
    }

    /// <summary>Builds the file. It can be called again, and it does not change the builder.</summary>
    /// <returns>A file with every control record computed.</returns>
    /// <exception cref="ArgumentException">The file has more entries than a 7-digit trace sequence can number.</exception>
    /// <exception cref="InvalidOperationException">A batch has no originating DFI identification, from itself or from <see cref="WithOriginatingDfiIdentification"/>.</exception>
    public NachaFile Build()
    {
        var time = new TimeSpan(_fileCreation.Hour, _fileCreation.Minute, 0);
        var header = new FileHeaderRecord(1, _immediateDestination, _immediateOrigin, _fileCreation.Date, time, _fileIdModifier, 94, 10, '1', _immediateDestinationName, _immediateOriginName, _referenceCode);

        var batches = new List<Batch>(_batches.Count);
        var sequence = 0;
        for (var i = 0; i < _batches.Count; i++)
        {
            batches.Add(_batches[i].Build(i + 1, ref sequence, _originatingDfiIdentification));
        }

        return new NachaFile(header, batches, new FileControlRecord(0, 0, 0, 0, 0m, 0m)).WithComputedControls();
    }
}
