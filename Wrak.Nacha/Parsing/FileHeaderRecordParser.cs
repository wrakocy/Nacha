using Wrak.Nacha.Layouts;
using Wrak.Nacha.Records;

namespace Wrak.Nacha.Parsing;

/// <summary>Parses the File Header record (type 1).</summary>
internal sealed class FileHeaderRecordParser : IRecordParser<FileHeaderRecord>
{
    public FileHeaderRecord Parse(string line, int lineNumber)
    {
        var r = new FieldReader(line, lineNumber);
        r.ExpectRecordType('1');
        return new FileHeaderRecord(
            priorityCode: r.Integer(FileHeaderLayout.PriorityCode),
            immediateDestination: r.Alpha(FileHeaderLayout.ImmediateDestination),
            immediateOrigin: r.Alpha(FileHeaderLayout.ImmediateOrigin),
            fileCreationDate: r.Date(FileHeaderLayout.FileCreationDate),
            fileCreationTime: r.OptionalTime(FileHeaderLayout.FileCreationTime),
            fileIdModifier: r.Char(FileHeaderLayout.FileIdModifier),
            recordSize: r.Integer(FileHeaderLayout.RecordSize),
            blockingFactor: r.Integer(FileHeaderLayout.BlockingFactor),
            formatCode: r.Char(FileHeaderLayout.FormatCode),
            immediateDestinationName: r.Alpha(FileHeaderLayout.ImmediateDestinationName),
            immediateOriginName: r.Alpha(FileHeaderLayout.ImmediateOriginName),
            referenceCode: r.Alpha(FileHeaderLayout.ReferenceCode),
            rawLine: line,
            lineNumber: lineNumber);
    }
}
