using Wrak.Nacha.Layouts;
using Wrak.Nacha.Records;

namespace Wrak.Nacha.Parsing;

/// <summary>Parses the Batch Header record (type 5).</summary>
internal sealed class BatchHeaderRecordParser : IRecordParser<BatchHeaderRecord>
{
    public BatchHeaderRecord Parse(string line, int lineNumber)
    {
        var r = new FieldReader(line, lineNumber);
        r.ExpectRecordType('5');

        var serviceClassCode = (ServiceClassCode)r.Integer(BatchHeaderLayout.ServiceClassCode);
        var companyName = r.Alpha(BatchHeaderLayout.CompanyName);
        var companyDiscretionaryData = r.Alpha(BatchHeaderLayout.CompanyDiscretionaryData);
        var companyIdentification = r.Alpha(BatchHeaderLayout.CompanyIdentification);
        var sec = r.Alpha(BatchHeaderLayout.StandardEntryClassCode);
        if (sec == StandardEntryClass.Iat)
        {
            throw new NachaParseException(
                "IAT batches are not supported.",
                lineNumber,
                r.RecordTypeChar,
                BatchHeaderLayout.StandardEntryClassCode.Name,
                BatchHeaderLayout.StandardEntryClassCode.Start);
        }

        return new BatchHeaderRecord(
            serviceClassCode,
            companyName,
            companyDiscretionaryData,
            companyIdentification,
            sec,
            companyEntryDescription: r.Alpha(BatchHeaderLayout.CompanyEntryDescription),
            companyDescriptiveDate: r.Alpha(BatchHeaderLayout.CompanyDescriptiveDate),
            effectiveEntryDate: r.Date(BatchHeaderLayout.EffectiveEntryDate),
            settlementDate: r.Alpha(BatchHeaderLayout.SettlementDate),
            originatorStatusCode: r.Char(BatchHeaderLayout.OriginatorStatusCode),
            originatingDfiIdentification: r.Digits(BatchHeaderLayout.OriginatingDfiIdentification),
            batchNumber: r.Integer(BatchHeaderLayout.BatchNumber),
            rawLine: line,
            lineNumber: lineNumber);
    }
}
