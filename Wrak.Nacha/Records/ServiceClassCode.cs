namespace Wrak.Nacha.Records;

/// <summary>The Service Class Code of a batch.</summary>
public enum ServiceClassCode
{
    /// <summary>Mixed debits and credits.</summary>
    MixedDebitsAndCredits = 200,

    /// <summary>Credits only.</summary>
    CreditsOnly = 220,

    /// <summary>Debits only.</summary>
    DebitsOnly = 225,

    /// <summary>Automated Accounting Advice (ADV).</summary>
    AutomatedAccountingAdvice = 280,
}
