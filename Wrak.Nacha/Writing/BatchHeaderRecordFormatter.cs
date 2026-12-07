using Wrak.Nacha.Layouts;
using Wrak.Nacha.Records;

namespace Wrak.Nacha.Writing;

internal sealed class BatchHeaderRecordFormatter : IRecordFormatter<BatchHeaderRecord>
{
    public FieldWriter Write(BatchHeaderRecord record, int lineNumber)
    {
        var w = new FieldWriter('5', lineNumber);
        if (record.ServiceClassCode == ServiceClassCode.AutomatedAccountingAdvice)
        {
            throw w.Reject(BatchHeaderLayout.ServiceClassCode, "ADV batches (service class code 280) are not supported.");
        }

        if (record.StandardEntryClassCode == StandardEntryClass.Iat)
        {
            throw w.Reject(BatchHeaderLayout.StandardEntryClassCode, "IAT batches are not supported.");
        }

        w.Numeric(BatchHeaderLayout.ServiceClassCode, (int)record.ServiceClassCode);
        w.Alpha(BatchHeaderLayout.CompanyName, record.CompanyName);
        w.Alpha(BatchHeaderLayout.CompanyDiscretionaryData, record.CompanyDiscretionaryData);
        w.Alpha(BatchHeaderLayout.CompanyIdentification, record.CompanyIdentification);
        w.Alpha(BatchHeaderLayout.StandardEntryClassCode, record.StandardEntryClassCode);
        w.Alpha(BatchHeaderLayout.CompanyEntryDescription, record.CompanyEntryDescription);
        w.Alpha(BatchHeaderLayout.CompanyDescriptiveDate, record.CompanyDescriptiveDate);
        w.Date(BatchHeaderLayout.EffectiveEntryDate, record.EffectiveEntryDate);
        w.Alpha(BatchHeaderLayout.SettlementDate, record.SettlementDate);
        w.Char(BatchHeaderLayout.OriginatorStatusCode, record.OriginatorStatusCode);
        w.Digits(BatchHeaderLayout.OriginatingDfiIdentification, record.OriginatingDfiIdentification);
        w.Numeric(BatchHeaderLayout.BatchNumber, record.BatchNumber);
        return w;
    }

    public string Format(BatchHeaderRecord record, int lineNumber) => Write(record, lineNumber).Line;
}
