namespace Wrak.Nacha.Records;

/// <summary>Standard Entry Class (SEC) codes.</summary>
public static class StandardEntryClass
{
    /// <summary>Prearranged Payment and Deposit.</summary>
    public const string Ppd = "PPD";

    /// <summary>Corporate Credit or Debit.</summary>
    public const string Ccd = "CCD";

    /// <summary>Corporate Trade Exchange.</summary>
    public const string Ctx = "CTX";

    /// <summary>Internet-Initiated/Mobile Entry.</summary>
    public const string Web = "WEB";

    /// <summary>Telephone-Initiated Entry.</summary>
    public const string Tel = "TEL";

    /// <summary>Notification of Change or Refused Notification of Change.</summary>
    public const string Cor = "COR";

    /// <summary>Accounts Receivable Entry.</summary>
    public const string Arc = "ARC";

    /// <summary>Back Office Conversion Entry.</summary>
    public const string Boc = "BOC";

    /// <summary>Point-of-Purchase Entry.</summary>
    public const string Pop = "POP";

    /// <summary>Re-presented Check Entry.</summary>
    public const string Rck = "RCK";

    /// <summary>Check Truncation Entry.</summary>
    public const string Trc = "TRC";

    /// <summary>Truncated Entry.</summary>
    public const string Xck = "XCK";

    /// <summary>Customer-Initiated Entry.</summary>
    public const string Cie = "CIE";

    /// <summary>Point-of-Sale Entry.</summary>
    public const string Pos = "POS";

    /// <summary>Shared Network Transaction.</summary>
    public const string Shr = "SHR";

    /// <summary>Machine Transfer Entry.</summary>
    public const string Mte = "MTE";

    /// <summary>International ACH Transaction. Not supported by this library.</summary>
    public const string Iat = "IAT";

    private static readonly string[] Supported =
    {
        Ppd, Ccd, Ctx, Web, Tel, Cor, Arc, Boc, Pop, Rck, Trc, Xck, Cie, Pos, Shr, Mte,
    };

    /// <summary>
    /// Whether this library parses entries of the given SEC code. Every code except <see cref="Iat"/> is
    /// read with the common entry layout, CTX with its own; unrecognized codes are not in this list.
    /// </summary>
    /// <param name="code">The three-letter SEC code.</param>
    /// <returns><see langword="true"/> for a recognized, non-IAT code.</returns>
    public static bool IsSupported(string? code) => code != null && Array.IndexOf(Supported, code) >= 0;
}
