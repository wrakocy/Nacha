namespace Wrak.Nacha.Records;

/// <summary>The File Control record (type 9).</summary>
public sealed class FileControlRecord : NachaRecord
{
    /// <summary>Initializes a new instance of the <see cref="FileControlRecord"/> class.</summary>
    /// <param name="batchCount">Number of batches.</param>
    /// <param name="blockCount">Number of 10-record blocks, including filler.</param>
    /// <param name="entryAddendaCount">Number of entry detail and addenda records in the file.</param>
    /// <param name="entryHash">Sum of the batch entry hashes, low 10 digits.</param>
    /// <param name="totalDebitAmount">Total debits in dollars.</param>
    /// <param name="totalCreditAmount">Total credits in dollars.</param>
    /// <param name="rawLine">The source line, if parsed from text.</param>
    /// <param name="lineNumber">The source line number, if parsed from text.</param>
    public FileControlRecord(
        int batchCount,
        int blockCount,
        int entryAddendaCount,
        long entryHash,
        decimal totalDebitAmount,
        decimal totalCreditAmount,
        string? rawLine = null,
        int? lineNumber = null)
        : base(rawLine, lineNumber)
    {
        BatchCount = batchCount;
        BlockCount = blockCount;
        EntryAddendaCount = entryAddendaCount;
        EntryHash = entryHash;
        TotalDebitAmount = totalDebitAmount;
        TotalCreditAmount = totalCreditAmount;
    }

    /// <inheritdoc />
    public override RecordType RecordType => RecordType.FileControl;

    /// <summary>Declared number of batches.</summary>
    public int BatchCount { get; }

    /// <summary>Declared number of 10-record blocks.</summary>
    public int BlockCount { get; }

    /// <summary>Declared number of entry detail and addenda records.</summary>
    public int EntryAddendaCount { get; }

    /// <summary>Declared entry hash.</summary>
    public long EntryHash { get; }

    /// <summary>Declared total debits in dollars.</summary>
    public decimal TotalDebitAmount { get; }

    /// <summary>Declared total credits in dollars.</summary>
    public decimal TotalCreditAmount { get; }
}
