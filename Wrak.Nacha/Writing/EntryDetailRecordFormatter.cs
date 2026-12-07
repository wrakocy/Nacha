using Wrak.Nacha.Layouts;
using Wrak.Nacha.Records;

namespace Wrak.Nacha.Writing;

internal sealed class EntryDetailRecordFormatter : IRecordFormatter<EntryDetailRecord>
{
    private readonly bool _isCtx;

    public EntryDetailRecordFormatter(string? standardEntryClassCode = null)
    {
        _isCtx = standardEntryClassCode == StandardEntryClass.Ctx;
    }

    public FieldWriter Write(EntryDetailRecord record, int lineNumber)
    {
        var w = new FieldWriter('6', lineNumber);
        if (_isCtx && record.NumberOfAddendaRecords == null)
        {
            throw w.Reject(EntryDetailLayout.CtxNumberOfAddendaRecords, "CTX entries need the number of addenda records.");
        }

        if (!_isCtx && record.NumberOfAddendaRecords != null)
        {
            throw w.Reject(EntryDetailLayout.CtxNumberOfAddendaRecords, "only CTX entries have a number of addenda records, and it would be dropped.");
        }

        w.Numeric(EntryDetailLayout.TransactionCode, record.TransactionCode);
        w.Digits(EntryDetailLayout.ReceivingDfiIdentification, record.ReceivingDfiIdentification);
        w.Char(EntryDetailLayout.CheckDigit, record.CheckDigit);
        w.Alpha(EntryDetailLayout.DfiAccountNumber, record.DfiAccountNumber);
        w.Amount(EntryDetailLayout.Amount, record.Amount);
        if (_isCtx)
        {
            w.Alpha(EntryDetailLayout.CtxIdentificationNumber, record.IdentificationNumber);
            w.Numeric(EntryDetailLayout.CtxNumberOfAddendaRecords, record.NumberOfAddendaRecords!.Value);
            w.Alpha(EntryDetailLayout.CtxReceiverName, record.ReceiverName);
            w.Blank(EntryDetailLayout.CtxReserved);
            w.Alpha(EntryDetailLayout.CtxDiscretionaryData, record.DiscretionaryData);
        }
        else
        {
            w.Alpha(EntryDetailLayout.IdentificationNumber, record.IdentificationNumber);
            w.Alpha(EntryDetailLayout.ReceiverName, record.ReceiverName);
            w.Alpha(EntryDetailLayout.DiscretionaryData, record.DiscretionaryData);
        }

        w.Flag(EntryDetailLayout.AddendaRecordIndicator, record.AddendaRecordIndicator);
        w.Digits(EntryDetailLayout.TraceNumber, record.TraceNumber);
        return w;
    }

    public string Format(EntryDetailRecord record, int lineNumber) => Write(record, lineNumber).Line;
}
