using Wrak.Nacha.Parsing;
using Wrak.Nacha.Records;

namespace Wrak.Nacha;

/// <summary>A whole NACHA file: header, batches and control. The model is immutable.</summary>
public sealed class NachaFile
{
    /// <summary>Initializes a new instance of the <see cref="NachaFile"/> class.</summary>
    /// <param name="header">The file header record.</param>
    /// <param name="batches">The batches, in order.</param>
    /// <param name="control">The file control record.</param>
    /// <param name="fillerLineCount">The number of filler lines that followed the file control record in the source text, or <see langword="null"/> when not parsed from text.</param>
    public NachaFile(FileHeaderRecord header, IEnumerable<Batch>? batches, FileControlRecord control, int? fillerLineCount = null)
    {
        Header = header ?? throw new ArgumentNullException(nameof(header));
        Batches = Copy.ToReadOnlyList(batches, nameof(batches));
        Control = control ?? throw new ArgumentNullException(nameof(control));
        FillerLineCount = fillerLineCount;
    }

    /// <summary>The file header record.</summary>
    public FileHeaderRecord Header { get; }

    /// <summary>The batches, in file order.</summary>
    public IReadOnlyList<Batch> Batches { get; }

    /// <summary>The file control record.</summary>
    public FileControlRecord Control { get; }

    /// <summary>
    /// The number of filler lines (94 nines) after the file control record in the source text.
    /// <see langword="null"/> when the file was built in code.
    /// </summary>
    public int? FillerLineCount { get; }

    /// <summary>Parses NACHA text. Strict on format only; use <see cref="Validation.NachaFileValidator"/> for business rules.</summary>
    /// <param name="content">The whole file.</param>
    /// <param name="options">Reader options, or <see langword="null"/> for the defaults.</param>
    /// <returns>The parsed file.</returns>
    /// <exception cref="NachaParseException">The text is not a well-formed NACHA file.</exception>
    public static NachaFile Parse(string content, NachaReaderOptions? options = null) =>
        new NachaFileReader(options).Read(content);

    /// <summary>Parses NACHA text from a reader. Strict on format only; use <see cref="Validation.NachaFileValidator"/> for business rules.</summary>
    /// <param name="reader">A reader positioned at the start of the file.</param>
    /// <param name="options">Reader options, or <see langword="null"/> for the defaults.</param>
    /// <returns>The parsed file.</returns>
    /// <exception cref="NachaParseException">The text is not a well-formed NACHA file.</exception>
    public static NachaFile Parse(TextReader reader, NachaReaderOptions? options = null) =>
        new NachaFileReader(options).Read(reader);
}
