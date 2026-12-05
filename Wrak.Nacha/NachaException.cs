namespace Wrak.Nacha;

/// <summary>
/// Base class for every exception thrown by this library for a NACHA-specific failure.
/// </summary>
public class NachaException : Exception
{
    /// <summary>Initializes a new instance of the <see cref="NachaException"/> class.</summary>
    /// <param name="message">The error message.</param>
    public NachaException(string message)
        : base(message)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="NachaException"/> class.</summary>
    /// <param name="message">The error message.</param>
    /// <param name="innerException">The exception that caused this one.</param>
    public NachaException(string message, Exception? innerException)
        : base(message, innerException)
    {
    }
}
