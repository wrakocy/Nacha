namespace Wrak.Nacha.Records;

/// <summary>
/// Helpers over the two-digit Transaction Code of an Entry Detail record. The first digit is the account type
/// (2 checking, 3 savings, 4 general ledger, 5 loan); the second says what the entry does. Every helper is
/// <see langword="false"/> for a code that is not in the Nacha table.
/// </summary>
public static class TransactionCode
{
    /// <summary>Checking account credit (22).</summary>
    public const int CheckingCredit = 22;

    /// <summary>Prenotification of a checking account credit (23).</summary>
    public const int CheckingCreditPrenote = 23;

    /// <summary>Zero-dollar checking account credit with remittance data (24, CCD and CTX).</summary>
    public const int CheckingCreditZeroDollarRemittance = 24;

    /// <summary>Checking account debit (27).</summary>
    public const int CheckingDebit = 27;

    /// <summary>Prenotification of a checking account debit (28).</summary>
    public const int CheckingDebitPrenote = 28;

    /// <summary>Zero-dollar checking account debit with remittance data (29, CCD and CTX).</summary>
    public const int CheckingDebitZeroDollarRemittance = 29;

    /// <summary>Savings account credit (32).</summary>
    public const int SavingsCredit = 32;

    /// <summary>Prenotification of a savings account credit (33).</summary>
    public const int SavingsCreditPrenote = 33;

    /// <summary>Zero-dollar savings account credit with remittance data (34, CCD and CTX).</summary>
    public const int SavingsCreditZeroDollarRemittance = 34;

    /// <summary>Savings account debit (37).</summary>
    public const int SavingsDebit = 37;

    /// <summary>Prenotification of a savings account debit (38).</summary>
    public const int SavingsDebitPrenote = 38;

    /// <summary>Zero-dollar savings account debit with remittance data (39, CCD and CTX).</summary>
    public const int SavingsDebitZeroDollarRemittance = 39;

    /// <summary>General ledger account credit (42).</summary>
    public const int GeneralLedgerCredit = 42;

    /// <summary>Prenotification of a general ledger account credit (43).</summary>
    public const int GeneralLedgerCreditPrenote = 43;

    /// <summary>Zero-dollar general ledger account credit with remittance data (44, CCD and CTX).</summary>
    public const int GeneralLedgerCreditZeroDollarRemittance = 44;

    /// <summary>General ledger account debit (47).</summary>
    public const int GeneralLedgerDebit = 47;

    /// <summary>Prenotification of a general ledger account debit (48).</summary>
    public const int GeneralLedgerDebitPrenote = 48;

    /// <summary>Zero-dollar general ledger account debit with remittance data (49, CCD and CTX).</summary>
    public const int GeneralLedgerDebitZeroDollarRemittance = 49;

    /// <summary>Loan account credit (52).</summary>
    public const int LoanCredit = 52;

    /// <summary>Prenotification of a loan account credit (53).</summary>
    public const int LoanCreditPrenote = 53;

    /// <summary>Zero-dollar loan account credit with remittance data (54, CCD and CTX).</summary>
    public const int LoanCreditZeroDollarRemittance = 54;

    /// <summary>Loan account debit (55), for reversals only.</summary>
    public const int LoanDebitReversal = 55;

    /// <summary>Whether the code is in the Nacha transaction code table (ADV codes 81-88 are not).</summary>
    /// <param name="code">The transaction code.</param>
    /// <returns><see langword="true"/> for 21-24, 26-29, 31-34, 36-39, 41-44, 46-49 and 51-56.</returns>
    public static bool IsKnown(int code)
    {
        var account = code / 10;
        var action = code % 10;
        return account switch
        {
            >= 2 and <= 4 => action is >= 1 and <= 4 or >= 6 and <= 9,
            5 => action is >= 1 and <= 6,
            _ => false,
        };
    }

    /// <summary>Whether the code is a credit (including return/NOC credits and zero-dollar remittance credits).</summary>
    /// <param name="code">The transaction code.</param>
    /// <returns><see langword="true"/> for 21-24, 31-34, 41-44 and 51-54.</returns>
    public static bool IsCredit(int code) => IsKnown(code) && code % 10 <= 4;

    /// <summary>Whether the code is a debit (including return/NOC debits and zero-dollar remittance debits).</summary>
    /// <param name="code">The transaction code.</param>
    /// <returns><see langword="true"/> for 26-29, 36-39, 46-49, 55 and 56.</returns>
    public static bool IsDebit(int code) => IsKnown(code) && code % 10 >= 5;

    /// <summary>Whether the code is a prenotification.</summary>
    /// <param name="code">The transaction code.</param>
    /// <returns><see langword="true"/> for 23, 28, 33, 38, 43, 48 and 53.</returns>
    public static bool IsPrenote(int code) => IsKnown(code) && code % 10 is 3 or 8;

    /// <summary>Whether the code marks a return or Notification of Change entry.</summary>
    /// <param name="code">The transaction code.</param>
    /// <returns><see langword="true"/> for 21, 26, 31, 36, 41, 46, 51 and 56.</returns>
    public static bool IsReturnOrNoc(int code) => IsKnown(code) && code % 10 is 1 or 6;

    /// <summary>Whether the code is a zero-dollar entry with remittance data (CCD and CTX).</summary>
    /// <param name="code">The transaction code.</param>
    /// <returns><see langword="true"/> for 24, 29, 34, 39, 44, 49 and 54.</returns>
    public static bool IsZeroDollarRemittance(int code) => IsKnown(code) && code % 10 is 4 or 9;
}
