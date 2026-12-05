using Wrak.Nacha.Records;

namespace Wrak.Nacha.Tests;

/// <summary>Records are built in code with public constructors; they null-check only, and RawLine/LineNumber are optional.</summary>
public class Records_Constructors
{
    private static readonly DateTime Date = new(2026, 12, 1);

    [Fact]
    public void FileHeaderRecordIsBuiltWithoutSourceInfo()
    {
        var record = new FileHeaderRecord(1, "021000021", "011000015", Date, new TimeSpan(8, 30, 0), 'A', 94, 10, '1', "BANK", "CO", string.Empty);

        Assert.Null(record.RawLine);
        Assert.Null(record.LineNumber);
        Assert.Equal(RecordType.FileHeader, record.RecordType);
        Assert.Equal(new DateTime(2026, 12, 1, 8, 30, 0), record.FileCreationDateTime);
    }

    [Fact]
    public void FileCreationDateTimeIsMidnightWithoutATime()
    {
        var record = new FileHeaderRecord(1, "021000021", "011000015", new DateTime(2026, 12, 1, 5, 6, 7), null, 'A', 94, 10, '1', "BANK", "CO", string.Empty);

        Assert.Equal(new DateTime(2026, 12, 1), record.FileCreationDateTime);
    }

    [Fact]
    public void EntryDetailRecordDerivesTheRoutingNumberAndDirection()
    {
        var credit = new EntryDetailRecord(22, "02100002", '1', "1", 5m, string.Empty, "NAME", string.Empty, false, "011000010000001");
        var debit = new EntryDetailRecord(27, "02100002", '1', "1", 5m, string.Empty, "NAME", string.Empty, false, "011000010000002");

        Assert.Equal("021000021", credit.RoutingNumber);
        Assert.True(credit.IsCredit);
        Assert.False(credit.IsDebit);
        Assert.True(debit.IsDebit);
        Assert.False(debit.IsCredit);
        Assert.Null(credit.NumberOfAddendaRecords);
    }

    [Fact]
    public void AddendaRecordsKnowTheirTypeCode()
    {
        Assert.Equal(5, new PaymentAddendaRecord("INFO", 1, 1).AddendaTypeCode);
        Assert.Equal(98, new NotificationOfChangeAddendaRecord("C01", "011000010000001", "02100002", "X", "011000010000001").AddendaTypeCode);
        Assert.Equal(99, new ReturnAddendaRecord("R01", "011000010000001", null, "02100002", string.Empty, "011000010000001").AddendaTypeCode);
        Assert.All(
            new AddendaRecord[] { new PaymentAddendaRecord("INFO", 1, 1), new ReturnAddendaRecord("R01", "1", null, "1", string.Empty, "1") },
            a => Assert.Equal(RecordType.Addenda, a.RecordType));
    }

    [Fact]
    public void RecordsKeepOptionalSourceInfo()
    {
        var record = new FileControlRecord(1, 1, 1, 0, 0m, 0m, "raw", 9);

        Assert.Equal("raw", record.RawLine);
        Assert.Equal(9, record.LineNumber);
        Assert.Equal(RecordType.FileControl, record.RecordType);
    }

    [Fact]
    public void ConstructorsThrowOnNullStrings()
    {
        Assert.Throws<ArgumentNullException>(() => new FileHeaderRecord(1, null!, "o", Date, null, 'A', 94, 10, '1', "d", "o", string.Empty));
        Assert.Throws<ArgumentNullException>(() => new BatchHeaderRecord(ServiceClassCode.CreditsOnly, null!, string.Empty, "1", "PPD", "PAY", string.Empty, Date, string.Empty, '1', "01100001", 1));
        Assert.Throws<ArgumentNullException>(() => new EntryDetailRecord(22, "02100002", '1', null!, 1m, string.Empty, "N", string.Empty, false, "1"));
        Assert.Throws<ArgumentNullException>(() => new PaymentAddendaRecord(null!, 1, 1));
        Assert.Throws<ArgumentNullException>(() => new NotificationOfChangeAddendaRecord("C01", "1", "1", null!, "1"));
        Assert.Throws<ArgumentNullException>(() => new ReturnAddendaRecord("R01", "1", null, "1", null!, "1"));
        Assert.Throws<ArgumentNullException>(() => new BatchControlRecord(ServiceClassCode.CreditsOnly, 0, 0, 0m, 0m, null!, string.Empty, "01100001", 1));
    }

    [Fact]
    public void ConstructorsDoNotApplyBusinessRules()
    {
        // Wrong routing digit, absurd amount, impossible codes: construction accepts them; the validator reports them.
        var record = new EntryDetailRecord(99, "ABC", 'Z', "x", -1m, string.Empty, "n", string.Empty, true, "t");

        Assert.Equal(99, record.TransactionCode);
        Assert.False(record.IsCredit);
        Assert.False(record.IsDebit);
    }
}
