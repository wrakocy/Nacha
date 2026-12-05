namespace Wrak.Nacha.Parsing;

internal interface IRecordParser<out T>
{
    T Parse(string line, int lineNumber);
}
