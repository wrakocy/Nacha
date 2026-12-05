using Wrak.Nacha.Records;

namespace Wrak.Nacha.UnitTests.Records;

public class TransactionCode_IsPrenote
{
    [Theory]
    [MemberData(nameof(TransactionCodeTable.AllCodes), MemberType = typeof(TransactionCodeTable))]
    public void MatchesTheCodeTable(int code)
    {
        Assert.Equal(TransactionCodeTable.Prenotes.Contains(code), TransactionCode.IsPrenote(code));
    }
}
