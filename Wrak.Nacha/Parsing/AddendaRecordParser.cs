using Wrak.Nacha.Layouts;
using Wrak.Nacha.Records;

namespace Wrak.Nacha.Parsing;

/// <summary>Parses the Addenda record (type 7), dispatching on the Addenda Type Code: 05, 98 or 99.</summary>
internal sealed class AddendaRecordParser : IRecordParser<AddendaRecord>
{
    public AddendaRecord Parse(string line, int lineNumber)
    {
        var r = new FieldReader(line, lineNumber);
        r.ExpectRecordType('7');

        var typeCode = r.Integer(AddendaLayout.AddendaTypeCode);
        switch (typeCode)
        {
            case AddendaRecord.PaymentTypeCode:
                return ParsePayment(r, line, lineNumber);
            case AddendaRecord.NotificationOfChangeTypeCode:
                return ParseNotificationOfChange(r, line, lineNumber);
            case AddendaRecord.ReturnTypeCode:
                return ParseReturn(r, line, lineNumber);
            default:
                var detail = typeCode >= 10 && typeCode <= 18
                    ? $"IAT addenda type {typeCode:00} is not supported."
                    : $"Unknown addenda type code '{typeCode:00}'; expected 05, 98 or 99.";
                throw new NachaParseException(
                    detail,
                    lineNumber,
                    r.RecordTypeChar,
                    AddendaLayout.AddendaTypeCode.Name,
                    AddendaLayout.AddendaTypeCode.Start);
        }
    }

    private static PaymentAddendaRecord ParsePayment(FieldReader r, string line, int lineNumber) =>
        new(
            r.Alpha(AddendaLayout.Payment.PaymentRelatedInformation),
            r.Integer(AddendaLayout.Payment.AddendaSequenceNumber),
            r.Integer(AddendaLayout.Payment.EntryDetailSequenceNumber),
            line,
            lineNumber);

    private static NotificationOfChangeAddendaRecord ParseNotificationOfChange(FieldReader r, string line, int lineNumber) =>
        new(
            r.Alpha(AddendaLayout.NotificationOfChange.ChangeCode),
            r.Digits(AddendaLayout.NotificationOfChange.OriginalEntryTraceNumber),
            r.Digits(AddendaLayout.NotificationOfChange.OriginalReceivingDfiIdentification),
            r.Alpha(AddendaLayout.NotificationOfChange.CorrectedData),
            r.Digits(AddendaLayout.NotificationOfChange.TraceNumber),
            line,
            lineNumber);

    private static ReturnAddendaRecord ParseReturn(FieldReader r, string line, int lineNumber) =>
        new(
            r.Alpha(AddendaLayout.Return.ReturnReasonCode),
            r.Digits(AddendaLayout.Return.OriginalEntryTraceNumber),
            r.OptionalDate(AddendaLayout.Return.DateOfDeath),
            r.Digits(AddendaLayout.Return.OriginalReceivingDfiIdentification),
            r.Alpha(AddendaLayout.Return.AddendaInformation),
            r.Digits(AddendaLayout.Return.TraceNumber),
            line,
            lineNumber);
}
