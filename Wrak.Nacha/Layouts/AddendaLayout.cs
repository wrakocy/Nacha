namespace Wrak.Nacha.Layouts;

/// <summary>Field positions of the Addenda record (type 7): 05 payment, 98 notification of change, 99 return.</summary>
internal static class AddendaLayout
{
    public static readonly FieldDefinition RecordType = Layouts.RecordLayout.RecordType;
    public static readonly FieldDefinition AddendaTypeCode = new("Addenda Type Code", 2, 2, FieldFormat.Numeric);

    /// <summary>Type 05, payment-related information.</summary>
    public static class Payment
    {
        public static readonly FieldDefinition PaymentRelatedInformation = new("Payment Related Information", 4, 80, FieldFormat.Alphanumeric);
        public static readonly FieldDefinition AddendaSequenceNumber = new("Addenda Sequence Number", 84, 4, FieldFormat.Numeric);
        public static readonly FieldDefinition EntryDetailSequenceNumber = new("Entry Detail Sequence Number", 88, 7, FieldFormat.Numeric);

        /// <summary>Every field, in position order.</summary>
        public static IReadOnlyList<FieldDefinition> All { get; } = new[]
        {
            RecordType, AddendaTypeCode, PaymentRelatedInformation, AddendaSequenceNumber, EntryDetailSequenceNumber,
        };
    }

    /// <summary>Type 98, notification of change.</summary>
    public static class NotificationOfChange
    {
        public static readonly FieldDefinition ChangeCode = new("Change Code", 4, 3, FieldFormat.Alphanumeric);
        public static readonly FieldDefinition OriginalEntryTraceNumber = new("Original Entry Trace Number", 7, 15, FieldFormat.Numeric);
        public static readonly FieldDefinition Reserved1 = new("Reserved", 22, 6, FieldFormat.Alphanumeric);
        public static readonly FieldDefinition OriginalReceivingDfiIdentification = new("Original Receiving DFI Identification", 28, 8, FieldFormat.Numeric);
        public static readonly FieldDefinition CorrectedData = new("Corrected Data", 36, 29, FieldFormat.Alphanumeric);
        public static readonly FieldDefinition Reserved2 = new("Reserved", 65, 15, FieldFormat.Alphanumeric);
        public static readonly FieldDefinition TraceNumber = new("Trace Number", 80, 15, FieldFormat.Numeric);

        /// <summary>Every field, in position order.</summary>
        public static IReadOnlyList<FieldDefinition> All { get; } = new[]
        {
            RecordType, AddendaTypeCode, ChangeCode, OriginalEntryTraceNumber, Reserved1,
            OriginalReceivingDfiIdentification, CorrectedData, Reserved2, TraceNumber,
        };
    }

    /// <summary>Type 99, return.</summary>
    public static class Return
    {
        public static readonly FieldDefinition ReturnReasonCode = new("Return Reason Code", 4, 3, FieldFormat.Alphanumeric);
        public static readonly FieldDefinition OriginalEntryTraceNumber = new("Original Entry Trace Number", 7, 15, FieldFormat.Numeric);
        public static readonly FieldDefinition DateOfDeath = new("Date of Death", 22, 6, FieldFormat.Date);
        public static readonly FieldDefinition OriginalReceivingDfiIdentification = new("Original Receiving DFI Identification", 28, 8, FieldFormat.Numeric);
        public static readonly FieldDefinition AddendaInformation = new("Addenda Information", 36, 44, FieldFormat.Alphanumeric);
        public static readonly FieldDefinition TraceNumber = new("Trace Number", 80, 15, FieldFormat.Numeric);

        /// <summary>Every field, in position order.</summary>
        public static IReadOnlyList<FieldDefinition> All { get; } = new[]
        {
            RecordType, AddendaTypeCode, ReturnReasonCode, OriginalEntryTraceNumber, DateOfDeath,
            OriginalReceivingDfiIdentification, AddendaInformation, TraceNumber,
        };
    }
}
