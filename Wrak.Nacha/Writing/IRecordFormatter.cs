namespace Wrak.Nacha.Writing;

internal interface IRecordFormatter<in T>
{
    FieldWriter Write(T record, int lineNumber);

    string Format(T record, int lineNumber);
}
