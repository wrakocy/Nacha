using Wrak.Nacha.Layouts;
using Wrak.Nacha.Records;

namespace Wrak.Nacha.Parsing;

/// <summary>Parses the Batch Control record (type 8).</summary>
internal sealed class BatchControlRecordParser : IRecordParser<BatchControlRecord>
{
    public BatchControlRecord Parse(string line, int lineNumber)
    {
        var r = new FieldReader(line, lineNumber);
        r.ExpectRecordType('8');
        return new BatchControlRecord(
            serviceClassCode: (ServiceClassCode)r.Integer(BatchControlLayout.ServiceClassCode),
            entryAddendaCount: r.Integer(BatchControlLayout.EntryAddendaCount),
            entryHash: r.Numeric(BatchControlLayout.EntryHash),
            totalDebitAmount: r.Amount(BatchControlLayout.TotalDebitAmount),
            totalCreditAmount: r.Amount(BatchControlLayout.TotalCreditAmount),
            companyIdentification: r.Alpha(BatchControlLayout.CompanyIdentification),
            messageAuthenticationCode: r.Alpha(BatchControlLayout.MessageAuthenticationCode),
            originatingDfiIdentification: r.Digits(BatchControlLayout.OriginatingDfiIdentification),
            batchNumber: r.Integer(BatchControlLayout.BatchNumber),
            rawLine: line,
            lineNumber: lineNumber);
    }
}
