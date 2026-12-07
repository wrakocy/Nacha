using Wrak.Nacha.Parsing;
using Wrak.Nacha.Records;
using Wrak.Nacha.Writing;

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

    /// <summary>Writes the file as NACHA text. Checks format only; the control records are written as the model holds them.</summary>
    /// <param name="writer">The destination. It is not closed.</param>
    /// <param name="options">Writer options, or <see langword="null"/> for the defaults (CRLF, padded to a block of 10 lines).</param>
    /// <exception cref="NachaWriteException">A field cannot be written in NACHA format; nothing was written.</exception>
    public void WriteTo(TextWriter writer, NachaWriterOptions? options = null) =>
        new NachaFileWriter(options).Write(this, writer);

    /// <summary>Writes the file as ASCII NACHA text with no byte order mark. Checks format only.</summary>
    /// <param name="stream">The destination. It is left open.</param>
    /// <param name="options">Writer options, or <see langword="null"/> for the defaults (CRLF, padded to a block of 10 lines).</param>
    /// <exception cref="NachaWriteException">A field cannot be written in NACHA format; nothing was written.</exception>
    public void WriteTo(Stream stream, NachaWriterOptions? options = null) =>
        new NachaFileWriter(options).Write(this, stream);

    /// <summary>Returns the file as NACHA text. Checks format only; the control records are written as the model holds them.</summary>
    /// <param name="options">Writer options, or <see langword="null"/> for the defaults (CRLF, padded to a block of 10 lines).</param>
    /// <returns>The NACHA text.</returns>
    /// <exception cref="NachaWriteException">A field cannot be written in NACHA format.</exception>
    public string ToNachaString(NachaWriterOptions? options = null) =>
        new NachaFileWriter(options).Write(this);

    /// <summary>
    /// Returns a copy of the file whose batch and file control records are recomputed from the entries: counts, entry
    /// hashes, debit and credit totals and the block count. The service class code, company ID, ODFI and batch number of
    /// each batch control come from its batch header, and the message authentication code is kept. Nothing else changes.
    /// The new control records have no <see cref="NachaRecord.RawLine"/>, and <see cref="FillerLineCount"/> is <see langword="null"/>.
    /// </summary>
    /// <returns>The file with computed control records.</returns>
    public NachaFile WithComputedControls() => ControlCalculator.WithComputedControls(this);
}
