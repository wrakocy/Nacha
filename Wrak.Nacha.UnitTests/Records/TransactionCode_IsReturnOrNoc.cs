using Wrak.Nacha.Records;

namespace Wrak.Nacha.UnitTests.Records;

public class TransactionCode_IsReturnOrNoc
{
    [Theory]
    [MemberData(nameof(TransactionCodeTable.AllCodes), MemberType = typeof(TransactionCodeTable))]
    public void MatchesTheCodeTable(int code)
    {
        Assert.Equal(TransactionCodeTable.ReturnsAndNocs.Contains(code), TransactionCode.IsReturnOrNoc(code));
    }
}
