namespace Wrak.Nacha.Records;

/// <summary>The File Header record (type 1).</summary>
public sealed class FileHeaderRecord : NachaRecord
{
    /// <summary>Initializes a new instance of the <see cref="FileHeaderRecord"/> class.</summary>
    /// <param name="priorityCode">Priority code (<c>01</c>, or <c>00</c> in some files).</param>
    /// <param name="immediateDestination">Receiving point's routing number or ID, trimmed.</param>
    /// <param name="immediateOrigin">Sending point's routing number or 10-digit company ID, trimmed.</param>
    /// <param name="fileCreationDate">Date the file was created.</param>
    /// <param name="fileCreationTime">Time the file was created, if given.</param>
    /// <param name="fileIdModifier">File ID modifier (A-Z, 0-9).</param>
    /// <param name="recordSize">Record size, normally 94.</param>
    /// <param name="blockingFactor">Blocking factor, normally 10.</param>
    /// <param name="formatCode">Format code, normally <c>'1'</c>.</param>
    /// <param name="immediateDestinationName">Name of the receiving point.</param>
    /// <param name="immediateOriginName">Name of the sending point.</param>
    /// <param name="referenceCode">Optional reference code.</param>
    /// <param name="rawLine">The source line, if parsed from text.</param>
    /// <param name="lineNumber">The source line number, if parsed from text.</param>
    public FileHeaderRecord(
        int priorityCode,
        string immediateDestination,
        string immediateOrigin,
        DateTime fileCreationDate,
        TimeSpan? fileCreationTime,
        char fileIdModifier,
        int recordSize,
        int blockingFactor,
        char formatCode,
        string immediateDestinationName,
        string immediateOriginName,
        string referenceCode,
        string? rawLine = null,
        int? lineNumber = null)
        : base(rawLine, lineNumber)
    {
        PriorityCode = priorityCode;
        ImmediateDestination = Required(immediateDestination, nameof(immediateDestination));
        ImmediateOrigin = Required(immediateOrigin, nameof(immediateOrigin));
        FileCreationDate = fileCreationDate;
        FileCreationTime = fileCreationTime;
        FileIdModifier = fileIdModifier;
        RecordSize = recordSize;
        BlockingFactor = blockingFactor;
        FormatCode = formatCode;
        ImmediateDestinationName = Required(immediateDestinationName, nameof(immediateDestinationName));
        ImmediateOriginName = Required(immediateOriginName, nameof(immediateOriginName));
        ReferenceCode = Required(referenceCode, nameof(referenceCode));
    }

    /// <inheritdoc />
    public override RecordType RecordType => RecordType.FileHeader;

    /// <summary>Priority code.</summary>
    public int PriorityCode { get; }

    /// <summary>Receiving point's routing number (9 digits, the leading blank removed) or ID.</summary>
    public string ImmediateDestination { get; }

    /// <summary>Sending point's routing number (9 digits, the leading blank removed) or 10-digit company ID.</summary>
    public string ImmediateOrigin { get; }

    /// <summary>The date the file was created (year is 2000 + YY).</summary>
    public DateTime FileCreationDate { get; }

    /// <summary>The time the file was created, or <see langword="null"/> when blank.</summary>
    public TimeSpan? FileCreationTime { get; }

    /// <summary>The creation date plus the creation time (midnight when the time is blank).</summary>
    public DateTime FileCreationDateTime => FileCreationDate.Date + (FileCreationTime ?? TimeSpan.Zero);

    /// <summary>File ID modifier.</summary>
    public char FileIdModifier { get; }

    /// <summary>Record size, normally 94.</summary>
    public int RecordSize { get; }

    /// <summary>Blocking factor, normally 10.</summary>
    public int BlockingFactor { get; }

    /// <summary>Format code, normally <c>'1'</c>.</summary>
    public char FormatCode { get; }

    /// <summary>Name of the receiving point.</summary>
    public string ImmediateDestinationName { get; }

    /// <summary>Name of the sending point.</summary>
    public string ImmediateOriginName { get; }

    /// <summary>Optional reference code; empty when blank.</summary>
    public string ReferenceCode { get; }
}
