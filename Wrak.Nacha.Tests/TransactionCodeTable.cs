namespace Wrak.Nacha.Tests;

/// <summary>The Nacha transaction code table (Appendix A), used to drive every TransactionCode_* test over 0-99.</summary>
internal static class TransactionCodeTable
{
    public static readonly int[] Credits = { 21, 22, 23, 24, 31, 32, 33, 34, 41, 42, 43, 44, 51, 52, 53, 54 };
    public static readonly int[] Debits = { 26, 27, 28, 29, 36, 37, 38, 39, 46, 47, 48, 49, 55, 56 };
    public static readonly int[] Prenotes = { 23, 28, 33, 38, 43, 48, 53 };
    public static readonly int[] ReturnsAndNocs = { 21, 26, 31, 36, 41, 46, 51, 56 };
    public static readonly int[] ZeroDollarRemittance = { 24, 29, 34, 39, 44, 49, 54 };

    public static IEnumerable<object[]> AllCodes() => Enumerable.Range(0, 100).Select(code => new object[] { code });
}
