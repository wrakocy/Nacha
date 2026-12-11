using System.Reflection;
using Wrak.Nacha.Records;

namespace Wrak.Nacha.UnitTests.Records;

public class TransactionCode_Constants
{
    [Theory]
    [InlineData(TransactionCode.CheckingCredit, 22)]
    [InlineData(TransactionCode.CheckingCreditPrenote, 23)]
    [InlineData(TransactionCode.CheckingCreditZeroDollarRemittance, 24)]
    [InlineData(TransactionCode.CheckingDebit, 27)]
    [InlineData(TransactionCode.CheckingDebitPrenote, 28)]
    [InlineData(TransactionCode.CheckingDebitZeroDollarRemittance, 29)]
    [InlineData(TransactionCode.SavingsCredit, 32)]
    [InlineData(TransactionCode.SavingsCreditPrenote, 33)]
    [InlineData(TransactionCode.SavingsCreditZeroDollarRemittance, 34)]
    [InlineData(TransactionCode.SavingsDebit, 37)]
    [InlineData(TransactionCode.SavingsDebitPrenote, 38)]
    [InlineData(TransactionCode.SavingsDebitZeroDollarRemittance, 39)]
    [InlineData(TransactionCode.GeneralLedgerCredit, 42)]
    [InlineData(TransactionCode.GeneralLedgerCreditPrenote, 43)]
    [InlineData(TransactionCode.GeneralLedgerCreditZeroDollarRemittance, 44)]
    [InlineData(TransactionCode.GeneralLedgerDebit, 47)]
    [InlineData(TransactionCode.GeneralLedgerDebitPrenote, 48)]
    [InlineData(TransactionCode.GeneralLedgerDebitZeroDollarRemittance, 49)]
    [InlineData(TransactionCode.LoanCredit, 52)]
    [InlineData(TransactionCode.LoanCreditPrenote, 53)]
    [InlineData(TransactionCode.LoanCreditZeroDollarRemittance, 54)]
    [InlineData(TransactionCode.LoanDebitReversal, 55)]
    public void HasTheNachaValueAndClassification(int constant, int expected)
    {
        Assert.Equal(expected, constant);
        Assert.True(TransactionCode.IsKnown(constant));
        Assert.Equal(TransactionCodeTable.Credits.Contains(constant), TransactionCode.IsCredit(constant));
        Assert.Equal(TransactionCodeTable.Debits.Contains(constant), TransactionCode.IsDebit(constant));
        Assert.Equal(TransactionCodeTable.Prenotes.Contains(constant), TransactionCode.IsPrenote(constant));
        Assert.Equal(TransactionCodeTable.ZeroDollarRemittance.Contains(constant), TransactionCode.IsZeroDollarRemittance(constant));
        Assert.False(TransactionCode.IsReturnOrNoc(constant));
    }

    [Fact]
    public void NamesEveryOriginatorCodeOnce()
    {
        var values = typeof(TransactionCode)
            .GetFields(BindingFlags.Public | BindingFlags.Static)
            .Where(f => f.IsLiteral)
            .Select(f => (int)f.GetRawConstantValue()!)
            .ToList();

        var originatorCodes = TransactionCodeTable.Credits.Concat(TransactionCodeTable.Debits)
            .Where(code => !TransactionCode.IsReturnOrNoc(code) && code != 56);

        Assert.Equal(22, values.Count);
        Assert.Equal(originatorCodes.OrderBy(c => c), values.OrderBy(c => c));
    }
}
