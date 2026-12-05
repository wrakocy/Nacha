using Wrak.Nacha.Records;

namespace Wrak.Nacha.UnitTests.Records;

public class TransactionCode_IsZeroDollarRemittance
{
    [Theory]
    [MemberData(nameof(TransactionCodeTable.AllCodes), MemberType = typeof(TransactionCodeTable))]
    public void MatchesTheCodeTable(int code)
    {
        Assert.Equal(TransactionCodeTable.ZeroDollarRemittance.Contains(code), TransactionCode.IsZeroDollarRemittance(code));
    }
}
