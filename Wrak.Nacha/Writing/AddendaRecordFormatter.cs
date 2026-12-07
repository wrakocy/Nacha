using Wrak.Nacha.Layouts;
using Wrak.Nacha.Records;

namespace Wrak.Nacha.Writing;

internal sealed class AddendaRecordFormatter : IRecordFormatter<AddendaRecord>
{
    public FieldWriter Write(AddendaRecord record, int lineNumber)
    {
        var w = new FieldWriter('7', lineNumber);
        switch (record)
        {
            case PaymentAddendaRecord payment:
                WritePayment(w, payment);
                break;
            case NotificationOfChangeAddendaRecord change:
                WriteNotificationOfChange(w, change);
                break;
            case ReturnAddendaRecord returned:
                WriteReturn(w, returned);
                break;
            default:
                throw w.Reject(AddendaLayout.AddendaTypeCode, "only addenda types 05, 98 and 99 are supported.");
        }

        return w;
    }

    public string Format(AddendaRecord record, int lineNumber) => Write(record, lineNumber).Line;

    private static void WritePayment(FieldWriter w, PaymentAddendaRecord record)
    {
        w.Numeric(AddendaLayout.AddendaTypeCode, record.AddendaTypeCode);
        w.Alpha(AddendaLayout.Payment.PaymentRelatedInformation, record.PaymentRelatedInformation);
        w.Numeric(AddendaLayout.Payment.AddendaSequenceNumber, record.AddendaSequenceNumber);
        w.Numeric(AddendaLayout.Payment.EntryDetailSequenceNumber, record.EntryDetailSequenceNumber);
    }

    private static void WriteNotificationOfChange(FieldWriter w, NotificationOfChangeAddendaRecord record)
    {
        w.Numeric(AddendaLayout.AddendaTypeCode, record.AddendaTypeCode);
        w.Alpha(AddendaLayout.NotificationOfChange.ChangeCode, record.ChangeCode);
        w.Digits(AddendaLayout.NotificationOfChange.OriginalEntryTraceNumber, record.OriginalEntryTraceNumber);
        w.Blank(AddendaLayout.NotificationOfChange.Reserved1);
        w.Digits(AddendaLayout.NotificationOfChange.OriginalReceivingDfiIdentification, record.OriginalReceivingDfiIdentification);
        w.Alpha(AddendaLayout.NotificationOfChange.CorrectedData, record.CorrectedData);
        w.Blank(AddendaLayout.NotificationOfChange.Reserved2);
        w.Digits(AddendaLayout.NotificationOfChange.TraceNumber, record.TraceNumber);
    }

    private static void WriteReturn(FieldWriter w, ReturnAddendaRecord record)
    {
        w.Numeric(AddendaLayout.AddendaTypeCode, record.AddendaTypeCode);
        w.Alpha(AddendaLayout.Return.ReturnReasonCode, record.ReturnReasonCode);
        w.Digits(AddendaLayout.Return.OriginalEntryTraceNumber, record.OriginalEntryTraceNumber);
        w.OptionalDate(AddendaLayout.Return.DateOfDeath, record.DateOfDeath);
        w.Digits(AddendaLayout.Return.OriginalReceivingDfiIdentification, record.OriginalReceivingDfiIdentification);
        w.Alpha(AddendaLayout.Return.AddendaInformation, record.AddendaInformation);
        w.Digits(AddendaLayout.Return.TraceNumber, record.TraceNumber);
    }
}
