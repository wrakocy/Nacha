using Wrak.Nacha.Layouts;
using Wrak.Nacha.Records;

namespace Wrak.Nacha.Writing;

internal sealed class FileHeaderRecordFormatter : IRecordFormatter<FileHeaderRecord>
{
    public FieldWriter Write(FileHeaderRecord record, int lineNumber)
    {
        var w = new FieldWriter('1', lineNumber);
        w.Numeric(FileHeaderLayout.PriorityCode, record.PriorityCode);
        w.Alpha(FileHeaderLayout.ImmediateDestination, record.ImmediateDestination);
        w.Alpha(FileHeaderLayout.ImmediateOrigin, record.ImmediateOrigin);
        w.Date(FileHeaderLayout.FileCreationDate, record.FileCreationDate);
        w.OptionalTime(FileHeaderLayout.FileCreationTime, record.FileCreationTime);
        w.Char(FileHeaderLayout.FileIdModifier, record.FileIdModifier);
        w.Numeric(FileHeaderLayout.RecordSize, record.RecordSize);
        w.Numeric(FileHeaderLayout.BlockingFactor, record.BlockingFactor);
        w.Char(FileHeaderLayout.FormatCode, record.FormatCode);
        w.Alpha(FileHeaderLayout.ImmediateDestinationName, record.ImmediateDestinationName);
        w.Alpha(FileHeaderLayout.ImmediateOriginName, record.ImmediateOriginName);
        w.Alpha(FileHeaderLayout.ReferenceCode, record.ReferenceCode);
        return w;
    }

    public string Format(FileHeaderRecord record, int lineNumber) => Write(record, lineNumber).Line;
}
