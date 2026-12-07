using Wrak.Nacha.Layouts;
using Wrak.Nacha.Records;

namespace Wrak.Nacha.Writing;

internal sealed class FileControlRecordFormatter : IRecordFormatter<FileControlRecord>
{
    public FieldWriter Write(FileControlRecord record, int lineNumber)
    {
        var w = new FieldWriter('9', lineNumber);
        w.Numeric(FileControlLayout.BatchCount, record.BatchCount);
        w.Numeric(FileControlLayout.BlockCount, record.BlockCount);
        w.Numeric(FileControlLayout.EntryAddendaCount, record.EntryAddendaCount);
        w.Numeric(FileControlLayout.EntryHash, record.EntryHash);
        w.Amount(FileControlLayout.TotalDebitAmount, record.TotalDebitAmount);
        w.Amount(FileControlLayout.TotalCreditAmount, record.TotalCreditAmount);
        w.Blank(FileControlLayout.Reserved);
        return w;
    }

    public string Format(FileControlRecord record, int lineNumber) => Write(record, lineNumber).Line;
}
