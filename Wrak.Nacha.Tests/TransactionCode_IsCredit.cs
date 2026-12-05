using Wrak.Nacha.Records;

namespace Wrak.Nacha.Tests;

public class TransactionCode_IsCredit
{
    [Theory]
    [MemberData(nameof(TransactionCodeTable.AllCodes), MemberType = typeof(TransactionCodeTable))]
    public void MatchesTheCodeTable(int code)
    {
        Assert.Equal(TransactionCodeTable.Credits.Contains(code), TransactionCode.IsCredit(code));
    }
}
