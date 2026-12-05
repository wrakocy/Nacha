namespace Wrak.Nacha.Validation;

/// <summary>ABA routing number check-digit helpers (3-7-1 weights).</summary>
public static class RoutingNumber
{
    private static readonly int[] Weights = { 3, 7, 1, 3, 7, 1, 3, 7 };

    /// <summary>Computes the check digit for the first eight digits of a routing number.</summary>
    /// <param name="eightDigits">Exactly eight digits.</param>
    /// <returns>The check digit, 0-9.</returns>
    /// <exception cref="ArgumentException"><paramref name="eightDigits"/> is not exactly eight digits.</exception>
    public static int ComputeCheckDigit(string eightDigits)
    {
        if (eightDigits == null)
        {
            throw new ArgumentNullException(nameof(eightDigits));
        }

        if (!TryComputeCheckDigit(eightDigits, out var checkDigit))
        {
            throw new ArgumentException("Expected exactly eight digits.", nameof(eightDigits));
        }

        return checkDigit;
    }

    /// <summary>Whether a nine-digit routing number has a correct check digit.</summary>
    /// <param name="nineDigits">Exactly nine digits.</param>
    /// <returns><see langword="true"/> when the ninth digit is the check digit of the first eight.</returns>
    /// <exception cref="ArgumentException"><paramref name="nineDigits"/> is not exactly nine digits.</exception>
    public static bool IsValid(string nineDigits)
    {
        if (nineDigits == null)
        {
            throw new ArgumentNullException(nameof(nineDigits));
        }

        if (nineDigits.Length != 9 || !AllDigits(nineDigits))
        {
            throw new ArgumentException("Expected exactly nine digits.", nameof(nineDigits));
        }

        return ComputeCheckDigit(nineDigits.Substring(0, 8)) == nineDigits[8] - '0';
    }

    internal static bool TryComputeCheckDigit(string? eightDigits, out int checkDigit)
    {
        checkDigit = 0;
        if (eightDigits == null || eightDigits.Length != 8 || !AllDigits(eightDigits))
        {
            return false;
        }

        var sum = 0;
        for (var i = 0; i < 8; i++)
        {
            sum += (eightDigits[i] - '0') * Weights[i];
        }

        checkDigit = (10 - (sum % 10)) % 10;
        return true;
    }

    private static bool AllDigits(string text)
    {
        foreach (var c in text)
        {
            if (c < '0' || c > '9')
            {
                return false;
            }
        }

        return true;
    }
}
