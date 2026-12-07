using Wrak.Nacha.Layouts;
using Wrak.Nacha.Records;
using Wrak.Nacha.Writing;
using static Wrak.Nacha.UnitTests.Writing.FormatterTestSupport;

namespace Wrak.Nacha.UnitTests.Writing;

public class EntryDetailRecordFormatter_Format
{
    public static TheoryData<string> FixtureNames => Fixtures();

    [Theory]
    [MemberData(nameof(FixtureNames))]
    public void FormatsEveryFixtureEntryBackToItsRawLine(string fixture)
    {
        foreach (var (batch, entry) in Entries(Parse(fixture)))
        {
            var formatter = new EntryDetailRecordFormatter(batch.Header.StandardEntryClassCode);

            Assert.Equal(entry.Detail.RawLine, formatter.Format(entry.Detail, 3));
        }
    }

    [Fact]
    public void WritesEveryGenericLayoutFieldExactlyOnce()
    {
        var detail = PpdCredits().Batches[0].Entries[0].Detail;

        var writer = new EntryDetailRecordFormatter(StandardEntryClass.Ppd).Write(detail, 3);

        WritesEveryFieldOnce(writer, EntryDetailLayout.Generic);
    }

    [Fact]
    public void WritesEveryCtxLayoutFieldExactlyOnce()
    {
        var detail = Parse(TestFiles.CtxThreeAddenda).Batches[0].Entries[0].Detail;

        var writer = new EntryDetailRecordFormatter(StandardEntryClass.Ctx).Write(detail, 3);

        WritesEveryFieldOnce(writer, EntryDetailLayout.Ctx);
    }

    [Fact]
    public void WritesTheCtxReservedFieldAsBlanks()
    {
        var detail = Parse(TestFiles.CtxThreeAddenda).Batches[0].Entries[0].Detail;

        var line = new EntryDetailRecordFormatter(StandardEntryClass.Ctx).Format(detail, 3);

        Assert.Equal("  ", line.Substring(74, 2));
    }

    [Fact]
    public void ThrowsWhenACtxEntryHasNoAddendaCount()
    {
        var detail = With(numberOfAddenda: null);

        var ex = Assert.Throws<NachaWriteException>(() => new EntryDetailRecordFormatter(StandardEntryClass.Ctx).Format(detail, 3));

        Assert.Equal("Number of Addenda Records", ex.FieldName);
        Assert.Equal(55, ex.Position);
    }

    [Fact]
    public void ThrowsWhenANonCtxEntryHasAnAddendaCount()
    {
        var detail = With(numberOfAddenda: 2);

        var ex = Assert.Throws<NachaWriteException>(() => new EntryDetailRecordFormatter(StandardEntryClass.Ppd).Format(detail, 3));

        Assert.Equal("Number of Addenda Records", ex.FieldName);
        Assert.Contains("dropped", ex.Message);
    }

    [Fact]
    public void ThrowsWithTheLineAndFieldForABadValue()
    {
        var detail = With(numberOfAddenda: null, account: "ACCT\n123");

        var ex = Assert.Throws<NachaWriteException>(() => new EntryDetailRecordFormatter(StandardEntryClass.Ppd).Format(detail, 9));

        Assert.Equal(9, ex.LineNumber);
        Assert.Equal('6', ex.RecordType);
        Assert.Equal("DFI Account Number", ex.FieldName);
        Assert.Equal(13, ex.Position);
        Assert.DoesNotContain("ACCT", ex.Message);
    }

    [Fact]
    public void ThrowsOnANegativeAmountWithoutNamingIt()
    {
        var good = PpdCredits().Batches[0].Entries[0].Detail;
        var detail = new EntryDetailRecord(good.TransactionCode, good.ReceivingDfiIdentification, good.CheckDigit, good.DfiAccountNumber, -12.34m, good.IdentificationNumber, good.ReceiverName, good.DiscretionaryData, good.AddendaRecordIndicator, good.TraceNumber);

        var ex = Assert.Throws<NachaWriteException>(() => new EntryDetailRecordFormatter(StandardEntryClass.Ppd).Format(detail, 3));

        Assert.Equal("Amount", ex.FieldName);
        Assert.DoesNotContain("12.34", ex.Message);
    }

    private static EntryDetailRecord With(int? numberOfAddenda, string? account = null)
    {
        var good = PpdCredits().Batches[0].Entries[0].Detail;
        return new EntryDetailRecord(
            good.TransactionCode,
            good.ReceivingDfiIdentification,
            good.CheckDigit,
            account ?? good.DfiAccountNumber,
            good.Amount,
            good.IdentificationNumber,
            good.ReceiverName,
            good.DiscretionaryData,
            good.AddendaRecordIndicator,
            good.TraceNumber,
            numberOfAddenda);
    }
}
