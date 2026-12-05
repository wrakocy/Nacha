using Wrak.Nacha.Records;

namespace Wrak.Nacha;

/// <summary>An Entry Detail record together with the addenda records that follow it.</summary>
public sealed class Entry
{
    /// <summary>Initializes a new instance of the <see cref="Entry"/> class.</summary>
    /// <param name="detail">The entry detail record.</param>
    /// <param name="addenda">The addenda records following it, in order; may be empty.</param>
    public Entry(EntryDetailRecord detail, IEnumerable<AddendaRecord>? addenda = null)
    {
        Detail = detail ?? throw new ArgumentNullException(nameof(detail));
        Addenda = Copy.ToReadOnlyList(addenda, nameof(addenda));
    }

    /// <summary>The entry detail record.</summary>
    public EntryDetailRecord Detail { get; }

    /// <summary>The addenda records following the entry detail, in file order.</summary>
    public IReadOnlyList<AddendaRecord> Addenda { get; }
}
