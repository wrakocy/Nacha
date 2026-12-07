using Wrak.Nacha.Layouts;
using Wrak.Nacha.Records;
using Wrak.Nacha.Writing;
using static Wrak.Nacha.UnitTests.Writing.FormatterTestSupport;

namespace Wrak.Nacha.UnitTests.Writing;

public class BatchHeaderRecordFormatter_Format
{
    public static TheoryData<string> FixtureNames => Fixtures();

    [Theory]
    [MemberData(nameof(FixtureNames))]
    public void FormatsEveryFixtureBatchHeaderBackToItsRawLine(string fixture)
    {
        var formatter = new BatchHeaderRecordFormatter();

        foreach (var batch in Parse(fixture).Batches)
        {
            Assert.Equal(batch.Header.RawLine, formatter.Format(batch.Header, 2));
        }
    }

    [Fact]
    public void WritesEveryLayoutFieldExactlyOnce()
    {
        var writer = new BatchHeaderRecordFormatter().Write(PpdCredits().Batches[0].Header, 2);

        WritesEveryFieldOnce(writer, BatchHeaderLayout.All);
    }

    [Fact]
    public void ThrowsOnIat()
    {
        var header = With(sec: StandardEntryClass.Iat);

        var ex = Assert.Throws<NachaWriteException>(() => new BatchHeaderRecordFormatter().Format(header, 2));

        Assert.Equal("Standard Entry Class Code", ex.FieldName);
        Assert.Contains("IAT", ex.Message);
    }

    [Fact]
    public void ThrowsOnServiceClassCode280()
    {
        var header = With(serviceClass: ServiceClassCode.AutomatedAccountingAdvice);

        var ex = Assert.Throws<NachaWriteException>(() => new BatchHeaderRecordFormatter().Format(header, 2));

        Assert.Equal("Service Class Code", ex.FieldName);
        Assert.Contains("280", ex.Message);
    }

    [Fact]
    public void ThrowsWithTheLineAndFieldForABadValue()
    {
        var header = With(companyName: "BAD\rNAME");

        var ex = Assert.Throws<NachaWriteException>(() => new BatchHeaderRecordFormatter().Format(header, 7));

        Assert.Equal(7, ex.LineNumber);
        Assert.Equal('5', ex.RecordType);
        Assert.Equal("Company Name", ex.FieldName);
        Assert.Equal(5, ex.Position);
        Assert.DoesNotContain("BAD", ex.Message);
    }

    private static BatchHeaderRecord With(string? sec = null, ServiceClassCode? serviceClass = null, string? companyName = null)
    {
        var good = PpdCredits().Batches[0].Header;
        return new BatchHeaderRecord(
            serviceClass ?? good.ServiceClassCode,
            companyName ?? good.CompanyName,
            good.CompanyDiscretionaryData,
            good.CompanyIdentification,
            sec ?? good.StandardEntryClassCode,
            good.CompanyEntryDescription,
            good.CompanyDescriptiveDate,
            good.EffectiveEntryDate,
            good.SettlementDate,
            good.OriginatorStatusCode,
            good.OriginatingDfiIdentification,
            good.BatchNumber);
    }
}
