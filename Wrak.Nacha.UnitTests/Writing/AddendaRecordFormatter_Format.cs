using Wrak.Nacha.Layouts;
using Wrak.Nacha.Records;
using Wrak.Nacha.Writing;
using static Wrak.Nacha.UnitTests.Writing.FormatterTestSupport;

namespace Wrak.Nacha.UnitTests.Writing;

public class AddendaRecordFormatter_Format
{
    public static TheoryData<string> FixtureNames => Fixtures();

    [Theory]
    [MemberData(nameof(FixtureNames))]
    public void FormatsEveryFixtureAddendaBackToItsRawLine(string fixture)
    {
        var formatter = new AddendaRecordFormatter();

        foreach (var (_, entry) in Entries(Parse(fixture)))
        {
            foreach (var addenda in entry.Addenda)
            {
                Assert.Equal(addenda.RawLine, formatter.Format(addenda, 4));
            }
        }
    }

    [Fact]
    public void WritesEveryPaymentLayoutFieldExactlyOnce()
    {
        var addenda = Parse(TestFiles.CtxThreeAddenda).Batches[0].Entries[0].Addenda[0];

        WritesEveryFieldOnce(new AddendaRecordFormatter().Write(addenda, 4), AddendaLayout.Payment.All);
    }

    [Fact]
    public void WritesEveryNotificationOfChangeLayoutFieldExactlyOnce()
    {
        var addenda = Parse(TestFiles.Noc).Batches[0].Entries[0].Addenda[0];

        WritesEveryFieldOnce(new AddendaRecordFormatter().Write(addenda, 4), AddendaLayout.NotificationOfChange.All);
    }

    [Fact]
    public void WritesEveryReturnLayoutFieldExactlyOnce()
    {
        var addenda = Parse(TestFiles.Return).Batches[0].Entries[0].Addenda[0];

        WritesEveryFieldOnce(new AddendaRecordFormatter().Write(addenda, 4), AddendaLayout.Return.All);
    }

    [Fact]
    public void WritesBlanksForAMissingDateOfDeath()
    {
        var good = (ReturnAddendaRecord)Parse(TestFiles.Return).Batches[0].Entries[0].Addenda[0];
        var addenda = new ReturnAddendaRecord(good.ReturnReasonCode, good.OriginalEntryTraceNumber, null, good.OriginalReceivingDfiIdentification, good.AddendaInformation, good.TraceNumber);

        var line = new AddendaRecordFormatter().Format(addenda, 4);

        Assert.Equal("      ", line.Substring(21, 6));
    }

    [Fact]
    public void ThrowsOnAnAddendaTypeItDoesNotSupport()
    {
        var ex = Assert.Throws<NachaWriteException>(() => new AddendaRecordFormatter().Format(new UnsupportedAddenda(), 4));

        Assert.Equal(4, ex.LineNumber);
        Assert.Equal('7', ex.RecordType);
        Assert.Equal("Addenda Type Code", ex.FieldName);
    }

    [Fact]
    public void ThrowsWithTheLineAndFieldForABadValue()
    {
        var addenda = new PaymentAddendaRecord("BAD\tINFO", 1, 1);

        var ex = Assert.Throws<NachaWriteException>(() => new AddendaRecordFormatter().Format(addenda, 6));

        Assert.Equal(6, ex.LineNumber);
        Assert.Equal("Payment Related Information", ex.FieldName);
        Assert.Equal(4, ex.Position);
        Assert.DoesNotContain("BAD", ex.Message);
    }

    private sealed class UnsupportedAddenda : AddendaRecord
    {
        public UnsupportedAddenda()
            : base(10, null, null)
        {
        }
    }
}
