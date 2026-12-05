using Wrak.Nacha.Records;

namespace Wrak.Nacha.UnitTests.Records;

public class TransactionCode_IsKnown
{
    [Theory]
    [MemberData(nameof(TransactionCodeTable.AllCodes), MemberType = typeof(TransactionCodeTable))]
    public void IsEveryCreditAndDebit(int code)
    {
        var expected = TransactionCodeTable.Credits.Contains(code) || TransactionCodeTable.Debits.Contains(code);
        Assert.Equal(expected, TransactionCode.IsKnown(code));
    }

    [Theory]
    [InlineData(81)]
    [InlineData(82)]
    [InlineData(88)]
    public void AdvCodesAreNotKnown(int code)
    {
        Assert.False(TransactionCode.IsKnown(code));
    }
}
