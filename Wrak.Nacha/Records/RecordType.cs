namespace Wrak.Nacha.Records;

/// <summary>The record type code found in position 1 of every record.</summary>
public enum RecordType
{
    /// <summary>File Header record.</summary>
    FileHeader = 1,

    /// <summary>Batch Header record.</summary>
    BatchHeader = 5,

    /// <summary>Entry Detail record.</summary>
    EntryDetail = 6,

    /// <summary>Addenda record.</summary>
    Addenda = 7,

    /// <summary>Batch Control record.</summary>
    BatchControl = 8,

    /// <summary>File Control record.</summary>
    FileControl = 9,
}
