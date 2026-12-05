using Wrak.Nacha.Layouts;
using Wrak.Nacha.Records;

namespace Wrak.Nacha.Parsing;

/// <summary>Parses the File Control record (type 9).</summary>
internal sealed class FileControlRecordParser : IRecordParser<FileControlRecord>
{
    public FileControlRecord Parse(string line, int lineNumber)
    {
        var r = new FieldReader(line, lineNumber);
        r.ExpectRecordType('9');
        return new FileControlRecord(
            batchCount: r.Integer(FileControlLayout.BatchCount),
            blockCount: r.Integer(FileControlLayout.BlockCount),
            entryAddendaCount: r.Integer(FileControlLayout.EntryAddendaCount),
            entryHash: r.Numeric(FileControlLayout.EntryHash),
            totalDebitAmount: r.Amount(FileControlLayout.TotalDebitAmount),
            totalCreditAmount: r.Amount(FileControlLayout.TotalCreditAmount),
            rawLine: line,
            lineNumber: lineNumber);
    }
}
