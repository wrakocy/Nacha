using System.Text;
using Wrak.Nacha.Layouts;

namespace Wrak.Nacha.Writing;

/// <summary>
/// Writes a <see cref="NachaFile"/> as NACHA text. It checks format only (field lengths, digits, printable ASCII) and
/// writes the control records exactly as the model holds them; use <see cref="NachaFile.WithComputedControls"/> or
/// <see cref="Validation.NachaFileValidator"/> for the business rules. Every line is formatted before anything is
/// written, so a failure leaves no partial output.
/// </summary>
public sealed class NachaFileWriter
{
    private const int BlockSize = 10;

    private readonly NachaLineEnding _lineEnding;
    private readonly bool _padToBlock;

    /// <summary>Initializes a new instance of the <see cref="NachaFileWriter"/> class.</summary>
    /// <param name="options">Writer options, or <see langword="null"/> for the defaults. The values are copied.</param>
    /// <exception cref="ArgumentOutOfRangeException"><see cref="NachaWriterOptions.LineEnding"/> is not a defined value.</exception>
    public NachaFileWriter(NachaWriterOptions? options = null)
    {
        var effective = options ?? new NachaWriterOptions();
        if (effective.LineEnding != NachaLineEnding.CrLf
            && effective.LineEnding != NachaLineEnding.Lf
            && effective.LineEnding != NachaLineEnding.None)
        {
            throw new ArgumentOutOfRangeException(nameof(options), "The line ending is not a defined value.");
        }

        _lineEnding = effective.LineEnding;
        _padToBlock = effective.PadToBlock;
    }

    /// <summary>Writes a file to a text writer.</summary>
    /// <param name="file">The file to write.</param>
    /// <param name="writer">The destination. It is not closed.</param>
    /// <exception cref="NachaWriteException">A field cannot be written in NACHA format; nothing was written.</exception>
    public void Write(NachaFile file, TextWriter writer)
    {
        if (writer == null)
        {
            throw new ArgumentNullException(nameof(writer));
        }

        writer.Write(Write(file));
    }

    /// <summary>Writes a file to a stream as ASCII bytes with no byte order mark.</summary>
    /// <param name="file">The file to write.</param>
    /// <param name="stream">The destination. It is left open.</param>
    /// <exception cref="NachaWriteException">A field cannot be written in NACHA format; nothing was written.</exception>
    public void Write(NachaFile file, Stream stream)
    {
        if (stream == null)
        {
            throw new ArgumentNullException(nameof(stream));
        }

        var bytes = Encoding.ASCII.GetBytes(Write(file));
        stream.Write(bytes, 0, bytes.Length);
    }

    /// <summary>Writes a file to a string.</summary>
    /// <param name="file">The file to write.</param>
    /// <returns>The NACHA text.</returns>
    /// <exception cref="NachaWriteException">A field cannot be written in NACHA format.</exception>
    public string Write(NachaFile file)
    {
        if (file == null)
        {
            throw new ArgumentNullException(nameof(file));
        }

        var lines = FormatLines(file);
        var ending = _lineEnding == NachaLineEnding.CrLf ? "\r\n" : _lineEnding == NachaLineEnding.Lf ? "\n" : string.Empty;

        var builder = new StringBuilder(lines.Count * (RecordLayout.RecordLength + ending.Length));
        foreach (var line in lines)
        {
            builder.Append(line).Append(ending);
        }

        return builder.ToString();
    }

    private List<string> FormatLines(NachaFile file)
    {
        var lines = new List<string>();
        var fileHeader = new FileHeaderRecordFormatter();
        var batchHeader = new BatchHeaderRecordFormatter();
        var addenda = new AddendaRecordFormatter();
        var batchControl = new BatchControlRecordFormatter();

        lines.Add(fileHeader.Format(file.Header, lines.Count + 1));
        foreach (var batch in file.Batches)
        {
            lines.Add(batchHeader.Format(batch.Header, lines.Count + 1));

            var entryDetail = new EntryDetailRecordFormatter(batch.Header.StandardEntryClassCode);
            foreach (var entry in batch.Entries)
            {
                lines.Add(entryDetail.Format(entry.Detail, lines.Count + 1));
                foreach (var record in entry.Addenda)
                {
                    lines.Add(addenda.Format(record, lines.Count + 1));
                }
            }

            lines.Add(batchControl.Format(batch.Control, lines.Count + 1));
        }

        lines.Add(new FileControlRecordFormatter().Format(file.Control, lines.Count + 1));

        if (_padToBlock)
        {
            var filler = new string('9', RecordLayout.RecordLength);
            while (lines.Count % BlockSize != 0)
            {
                lines.Add(filler);
            }
        }

        return lines;
    }
}
