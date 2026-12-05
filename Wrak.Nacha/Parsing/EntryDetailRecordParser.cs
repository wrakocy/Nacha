using Wrak.Nacha.Layouts;
using Wrak.Nacha.Records;

namespace Wrak.Nacha.Parsing;

/// <summary>
/// Parses the Entry Detail record (type 6). The SEC code of the current batch selects the layout of positions
/// 40-78: CTX reads them differently from every other code.
/// </summary>
internal sealed class EntryDetailRecordParser : IRecordParser<EntryDetailRecord>
{
    private readonly bool _isCtx;

    /// <param name="standardEntryClassCode">The SEC code of the batch the entry belongs to, or <see langword="null"/> for the generic layout.</param>
    public EntryDetailRecordParser(string? standardEntryClassCode = null)
    {
        _isCtx = standardEntryClassCode == StandardEntryClass.Ctx;
    }

    public EntryDetailRecord Parse(string line, int lineNumber)
    {
        var r = new FieldReader(line, lineNumber);
        r.ExpectRecordType('6');

        var transactionCode = r.Integer(EntryDetailLayout.TransactionCode);
        var receivingDfi = r.Digits(EntryDetailLayout.ReceivingDfiIdentification);
        var checkDigit = r.Digits(EntryDetailLayout.CheckDigit)[0];
        var account = r.Alpha(EntryDetailLayout.DfiAccountNumber);
        var amount = r.Amount(EntryDetailLayout.Amount);

        string identification;
        string receiverName;
        string discretionary;
        int? numberOfAddenda = null;
        if (_isCtx)
        {
            identification = r.Alpha(EntryDetailLayout.CtxIdentificationNumber);
            numberOfAddenda = r.Integer(EntryDetailLayout.CtxNumberOfAddendaRecords);
            receiverName = r.Alpha(EntryDetailLayout.CtxReceiverName);
            discretionary = r.Alpha(EntryDetailLayout.CtxDiscretionaryData);
        }
        else
        {
            identification = r.Alpha(EntryDetailLayout.IdentificationNumber);
            receiverName = r.Alpha(EntryDetailLayout.ReceiverName);
            discretionary = r.Alpha(EntryDetailLayout.DiscretionaryData);
        }

        return new EntryDetailRecord(
            transactionCode,
            receivingDfi,
            checkDigit,
            account,
            amount,
            identification,
            receiverName,
            discretionary,
            addendaRecordIndicator: r.Flag(EntryDetailLayout.AddendaRecordIndicator),
            traceNumber: r.Digits(EntryDetailLayout.TraceNumber),
            numberOfAddendaRecords: numberOfAddenda,
            rawLine: line,
            lineNumber: lineNumber);
    }
}
