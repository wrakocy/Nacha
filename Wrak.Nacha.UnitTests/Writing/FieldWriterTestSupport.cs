using Wrak.Nacha.Layouts;
using Wrak.Nacha.Writing;

namespace Wrak.Nacha.UnitTests.Writing;

internal static class FieldWriterTestSupport
{
    public static FieldDefinition Field(int start, int length, FieldFormat format = FieldFormat.Alphanumeric, FieldJustification justification = FieldJustification.Left) =>
        new("Test Field", start, length, format, justification);

    public static FieldWriter Writer(int lineNumber = 7) => new('6', lineNumber);

    public static string Text(FieldWriter writer, FieldDefinition field) =>
        writer.Line.Substring(field.Start - 1, field.Length);

    public static NachaWriteException Fails(Action action)
    {
        var ex = Assert.Throws<NachaWriteException>(action);
        Assert.Equal("Test Field", ex.FieldName);
        Assert.Equal(7, ex.LineNumber);
        Assert.Equal('6', ex.RecordType);
        return ex;
    }
}
