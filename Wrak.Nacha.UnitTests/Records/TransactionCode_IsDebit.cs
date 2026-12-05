using Wrak.Nacha.Records;

namespace Wrak.Nacha.UnitTests.Records;

public class TransactionCode_IsDebit
{
    [Theory]
    [MemberData(nameof(TransactionCodeTable.AllCodes), MemberType = typeof(TransactionCodeTable))]
    public void MatchesTheCodeTable(int code)
    {
        Assert.Equal(TransactionCodeTable.Debits.Contains(code), TransactionCode.IsDebit(code));
    }

    [Theory]
    [InlineData(-27)]
    [InlineData(127)]
    public void IsFalseOutsideTwoDigits(int code)
    {
        Assert.False(TransactionCode.IsDebit(code));
        Assert.False(TransactionCode.IsCredit(code));
    }
}
