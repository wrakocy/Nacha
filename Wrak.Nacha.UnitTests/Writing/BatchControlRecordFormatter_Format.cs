using Wrak.Nacha.Layouts;
using Wrak.Nacha.Records;
using Wrak.Nacha.Writing;
using static Wrak.Nacha.UnitTests.Writing.FormatterTestSupport;

namespace Wrak.Nacha.UnitTests.Writing;

public class BatchControlRecordFormatter_Format
{
    public static TheoryData<string> FixtureNames => Fixtures();

    [Theory]
    [MemberData(nameof(FixtureNames))]
    public void FormatsEveryFixtureBatchControlBackToItsRawLine(string fixture)
    {
        var formatter = new BatchControlRecordFormatter();

        foreach (var batch in Parse(fixture).Batches)
        {
            Assert.Equal(batch.Control.RawLine, formatter.Format(batch.Control, 5));
        }
    }

    [Fact]
    public void WritesEveryLayoutFieldExactlyOnce()
    {
        var writer = new BatchControlRecordFormatter().Write(PpdCredits().Batches[0].Control, 5);

        WritesEveryFieldOnce(writer, BatchControlLayout.All);
    }

    [Fact]
    public void WritesTheReservedFieldAsBlanks()
    {
        var line = new BatchControlRecordFormatter().Format(PpdCredits().Batches[0].Control, 5);

        Assert.Equal("      ", line.Substring(73, 6));
    }

    [Fact]
    public void ThrowsForServiceClassCode280()
    {
        var good = PpdCredits().Batches[0].Control;
        var control = new BatchControlRecord(ServiceClassCode.AutomatedAccountingAdvice, good.EntryAddendaCount, good.EntryHash, good.TotalDebitAmount, good.TotalCreditAmount, good.CompanyIdentification, good.MessageAuthenticationCode, good.OriginatingDfiIdentification, good.BatchNumber);

        var ex = Assert.Throws<NachaWriteException>(() => new BatchControlRecordFormatter().Format(control, 6));

        Assert.Equal(6, ex.LineNumber);
        Assert.Equal("Service Class Code", ex.FieldName);
        Assert.Contains("280", ex.Message);
    }

    [Fact]
    public void ThrowsWithTheLineAndFieldForABadValue()
    {
        var good = PpdCredits().Batches[0].Control;
        var control = new BatchControlRecord(good.ServiceClassCode, good.EntryAddendaCount, good.EntryHash, good.TotalDebitAmount, 0.001m, good.CompanyIdentification, good.MessageAuthenticationCode, good.OriginatingDfiIdentification, good.BatchNumber);

        var ex = Assert.Throws<NachaWriteException>(() => new BatchControlRecordFormatter().Format(control, 8));

        Assert.Equal(8, ex.LineNumber);
        Assert.Equal('8', ex.RecordType);
        Assert.Equal("Total Credit Entry Dollar Amount", ex.FieldName);
        Assert.Equal(33, ex.Position);
        Assert.DoesNotContain("0.001", ex.Message);
    }
}
