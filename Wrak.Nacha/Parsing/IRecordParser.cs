namespace Wrak.Nacha.Parsing;

/// <summary>Parses one 94-character line into a record.</summary>
/// <typeparam name="T">The record type produced.</typeparam>
internal interface IRecordParser<out T>
{
    /// <summary>Parses a line.</summary>
    /// <param name="line">The 94-character line.</param>
    /// <param name="lineNumber">The line's 1-based number in the source, used in error messages and stored on the record.</param>
    /// <returns>The record.</returns>
    /// <exception cref="NachaParseException">The line is malformed.</exception>
    T Parse(string line, int lineNumber);
}
