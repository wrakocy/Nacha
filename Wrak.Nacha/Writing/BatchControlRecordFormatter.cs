using Wrak.Nacha.Layouts;
using Wrak.Nacha.Records;

namespace Wrak.Nacha.Writing;

internal sealed class BatchControlRecordFormatter : IRecordFormatter<BatchControlRecord>
{
    public FieldWriter Write(BatchControlRecord record, int lineNumber)
    {
        var w = new FieldWriter('8', lineNumber);
        if (record.ServiceClassCode == ServiceClassCode.AutomatedAccountingAdvice)
        {
            throw w.Reject(BatchControlLayout.ServiceClassCode, "ADV batches (service class code 280) are not supported.");
        }

        w.Numeric(BatchControlLayout.ServiceClassCode, (int)record.ServiceClassCode);
        w.Numeric(BatchControlLayout.EntryAddendaCount, record.EntryAddendaCount);
        w.Numeric(BatchControlLayout.EntryHash, record.EntryHash);
        w.Amount(BatchControlLayout.TotalDebitAmount, record.TotalDebitAmount);
        w.Amount(BatchControlLayout.TotalCreditAmount, record.TotalCreditAmount);
        w.Alpha(BatchControlLayout.CompanyIdentification, record.CompanyIdentification);
        w.Alpha(BatchControlLayout.MessageAuthenticationCode, record.MessageAuthenticationCode);
        w.Blank(BatchControlLayout.Reserved);
        w.Digits(BatchControlLayout.OriginatingDfiIdentification, record.OriginatingDfiIdentification);
        w.Numeric(BatchControlLayout.BatchNumber, record.BatchNumber);
        return w;
    }

    public string Format(BatchControlRecord record, int lineNumber) => Write(record, lineNumber).Line;
}
