using Wrak.Nacha.Records;

namespace Wrak.Nacha;

/// <summary>A batch: its header, its entries and its control record.</summary>
public sealed class Batch
{
    /// <summary>Initializes a new instance of the <see cref="Batch"/> class.</summary>
    /// <param name="header">The batch header record.</param>
    /// <param name="entries">The entries, in order; may be empty.</param>
    /// <param name="control">The batch control record.</param>
    public Batch(BatchHeaderRecord header, IEnumerable<Entry>? entries, BatchControlRecord control)
    {
        Header = header ?? throw new ArgumentNullException(nameof(header));
        Entries = Copy.ToReadOnlyList(entries, nameof(entries));
        Control = control ?? throw new ArgumentNullException(nameof(control));
    }

    /// <summary>The batch header record.</summary>
    public BatchHeaderRecord Header { get; }

    /// <summary>The entries of the batch, in file order.</summary>
    public IReadOnlyList<Entry> Entries { get; }

    /// <summary>The batch control record.</summary>
    public BatchControlRecord Control { get; }
}
