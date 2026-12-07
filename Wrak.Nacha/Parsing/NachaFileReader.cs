using System.Text;
using Wrak.Nacha.Layouts;
using Wrak.Nacha.Records;

namespace Wrak.Nacha.Parsing;

/// <summary>
/// Reads NACHA text into a <see cref="NachaFile"/>. Strict on format only: line length, field syntax and record
/// order. It does not check counts, hashes, totals or check digits; see <see cref="Validation.NachaFileValidator"/>.
/// </summary>
public sealed class NachaFileReader
{
    private readonly bool _allowShortRecords;

    /// <summary>Initializes a new instance of the <see cref="NachaFileReader"/> class.</summary>
    /// <param name="options">Reader options, or <see langword="null"/> for the defaults.</param>
    public NachaFileReader(NachaReaderOptions? options = null)
    {
        _allowShortRecords = options?.AllowShortRecords ?? false;
    }

    /// <summary>Reads a whole file.</summary>
    /// <param name="reader">A reader positioned at the start of the file.</param>
    /// <returns>The parsed file.</returns>
    /// <exception cref="NachaParseException">The text is not a well-formed NACHA file.</exception>
    public NachaFile Read(TextReader reader)
    {
        if (reader == null)
        {
            throw new ArgumentNullException(nameof(reader));
        }

        return Read(SplitLines(reader));
    }

    /// <summary>Reads a whole file.</summary>
    /// <param name="content">The whole file.</param>
    /// <returns>The parsed file.</returns>
    /// <exception cref="NachaParseException">The text is not a well-formed NACHA file.</exception>
    public NachaFile Read(string content)
    {
        if (content == null)
        {
            throw new ArgumentNullException(nameof(content));
        }

        return Read(SplitLines(content));
    }

    private NachaFile Read(List<string> lines)
    {
        if (lines.Count == 0)
        {
            throw new NachaParseException("The content is empty; expected a File Header record.");
        }

        var fileHeaderParser = new FileHeaderRecordParser();
        var batchHeaderParser = new BatchHeaderRecordParser();
        var addendaParser = new AddendaRecordParser();
        var batchControlParser = new BatchControlRecordParser();
        var fileControlParser = new FileControlRecordParser();
        EntryDetailRecordParser? entryParser = null;

        FileHeaderRecord? fileHeader = null;
        BatchHeaderRecord? batchHeader = null;
        EntryDetailRecord? entryDetail = null;
        FileControlRecord? fileControl = null;
        var batches = new List<Batch>();
        var entries = new List<Entry>();
        var addenda = new List<AddendaRecord>();
        var fillerLines = 0;

        for (var i = 0; i < lines.Count; i++)
        {
            var lineNumber = i + 1;
            var line = Normalize(lines[i], lineNumber);

            if (fileControl != null)
            {
                if (line != RecordLayout.FillerLine)
                {
                    throw new NachaParseException(
                        "Only filler lines (94 nines) are allowed after the File Control record.",
                        lineNumber);
                }

                fillerLines++;
                continue;
            }

            var type = new FieldReader(line, lineNumber).RecordTypeChar;
            switch (type)
            {
                case '1':
                    if (fileHeader != null)
                    {
                        throw Unexpected(type, lineNumber, "a second File Header record");
                    }

                    fileHeader = fileHeaderParser.Parse(line, lineNumber);
                    break;

                case '5':
                    RequireHeader(fileHeader, type, lineNumber);
                    if (batchHeader != null)
                    {
                        throw Unexpected(type, lineNumber, "a Batch Header inside a batch; expected an Entry Detail or Batch Control record");
                    }

                    batchHeader = batchHeaderParser.Parse(line, lineNumber);
                    if (batchHeader.ServiceClassCode == ServiceClassCode.AutomatedAccountingAdvice)
                    {
                        throw new NachaParseException(
                            "ADV batches (service class code 280) are not supported.",
                            lineNumber,
                            type,
                            BatchHeaderLayout.ServiceClassCode.Name,
                            BatchHeaderLayout.ServiceClassCode.Start);
                    }

                    entryParser = new EntryDetailRecordParser(batchHeader.StandardEntryClassCode);
                    break;

                case '6':
                    RequireHeader(fileHeader, type, lineNumber);
                    if (batchHeader == null)
                    {
                        throw Unexpected(type, lineNumber, "an Entry Detail record outside a batch");
                    }

                    FlushEntry(ref entryDetail, addenda, entries);
                    entryDetail = entryParser!.Parse(line, lineNumber);
                    break;

                case '7':
                    RequireHeader(fileHeader, type, lineNumber);
                    if (entryDetail == null)
                    {
                        throw Unexpected(type, lineNumber, "an Addenda record without a preceding Entry Detail record");
                    }

                    addenda.Add(addendaParser.Parse(line, lineNumber));
                    break;

                case '8':
                    RequireHeader(fileHeader, type, lineNumber);
                    if (batchHeader == null)
                    {
                        throw Unexpected(type, lineNumber, "a Batch Control record outside a batch");
                    }

                    FlushEntry(ref entryDetail, addenda, entries);
                    batches.Add(new Batch(batchHeader, entries, batchControlParser.Parse(line, lineNumber)));
                    batchHeader = null;
                    entries = new List<Entry>();
                    break;

                case '9':
                    RequireHeader(fileHeader, type, lineNumber);
                    if (batchHeader != null)
                    {
                        throw Unexpected(type, lineNumber, "a File Control record inside a batch; expected an Entry Detail or Batch Control record");
                    }

                    if (batches.Count == 0)
                    {
                        throw Unexpected(type, lineNumber, "a File Control record before any batch");
                    }

                    if (line == RecordLayout.FillerLine)
                    {
                        throw Unexpected(type, lineNumber, "a filler line before the File Control record");
                    }

                    fileControl = fileControlParser.Parse(line, lineNumber);
                    break;

                default:
                    throw Unexpected(type, lineNumber, "an unrecognized record type");
            }
        }

        if (fileControl == null)
        {
            throw new NachaParseException(
                $"Unexpected end of file after line {lines.Count}: the File Control record (type 9) is missing.",
                lines.Count);
        }

        return new NachaFile(fileHeader!, batches, fileControl, fillerLines);
    }

    private static void RequireHeader(FileHeaderRecord? fileHeader, char type, int lineNumber)
    {
        if (fileHeader == null)
        {
            throw Unexpected(type, lineNumber, "a record before the File Header record");
        }
    }

    private static void FlushEntry(ref EntryDetailRecord? entryDetail, List<AddendaRecord> addenda, List<Entry> entries)
    {
        if (entryDetail == null)
        {
            return;
        }

        entries.Add(new Entry(entryDetail, addenda));
        addenda.Clear();
        entryDetail = null;
    }

    private static NachaParseException Unexpected(char type, int lineNumber, string what) =>
        new($"Found {what}.", lineNumber, type);

    private string Normalize(string line, int lineNumber)
    {
        if (line.Length == 0)
        {
            throw new NachaParseException("The line is blank.", lineNumber);
        }

        if (line.Length == RecordLayout.RecordLength)
        {
            return line;
        }

        if (line.Length < RecordLayout.RecordLength && _allowShortRecords)
        {
            return line.PadRight(RecordLayout.RecordLength);
        }

        throw new NachaParseException(
            $"Expected {RecordLayout.RecordLength} characters but found {line.Length}.",
            lineNumber);
    }

    private static List<string> SplitLines(TextReader reader)
    {
        var lines = new List<string>();
        var partial = new StringBuilder();
        var buffer = new char[4096];
        var sawBreak = false;
        var afterCr = false;

        int read;
        while ((read = reader.Read(buffer, 0, buffer.Length)) > 0)
        {
            var start = 0;
            for (var i = 0; i < read; i++)
            {
                var c = buffer[i];
                if (afterCr)
                {
                    afterCr = false;
                    if (c == '\n')
                    {
                        start = i + 1;
                        continue;
                    }
                }

                if (c != '\r' && c != '\n')
                {
                    continue;
                }

                if (partial.Length == 0)
                {
                    lines.Add(new string(buffer, start, i - start));
                }
                else
                {
                    partial.Append(buffer, start, i - start);
                    lines.Add(partial.ToString());
                    partial.Clear();
                }

                sawBreak = true;
                afterCr = c == '\r';
                start = i + 1;
            }

            partial.Append(buffer, start, read - start);
        }

        if (!sawBreak)
        {
            return SplitLines(partial.ToString());
        }

        if (partial.Length > 0)
        {
            lines.Add(partial.ToString());
        }

        return lines;
    }

    private static List<string> SplitLines(string content)
    {
        var lines = new List<string>();
        if (content.Length == 0)
        {
            return lines;
        }

        var hasBreak = content.IndexOf('\n') >= 0 || content.IndexOf('\r') >= 0;
        if (!hasBreak && content.Length % RecordLayout.RecordLength == 0)
        {
            for (var offset = 0; offset < content.Length; offset += RecordLayout.RecordLength)
            {
                lines.Add(content.Substring(offset, RecordLayout.RecordLength));
            }

            return lines;
        }

        var start = 0;
        for (var i = 0; i < content.Length; i++)
        {
            var c = content[i];
            if (c != '\r' && c != '\n')
            {
                continue;
            }

            lines.Add(content.Substring(start, i - start));
            if (c == '\r' && i + 1 < content.Length && content[i + 1] == '\n')
            {
                i++;
            }

            start = i + 1;
        }

        if (start < content.Length)
        {
            lines.Add(content.Substring(start));
        }

        return lines;
    }
}
