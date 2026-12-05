using Wrak.Nacha.Layouts;
using Wrak.Nacha.Parsing;

namespace Wrak.Nacha.UnitTests.Parsing;

// Shared by the FieldReader_<Method> classes.
internal static class FieldReaderTestSupport
{
    public static FieldDefinition Field(int start, int length, FieldFormat format = FieldFormat.Alphanumeric) =>
        new("Test Field", start, length, format);

    public static FieldReader Reader(int position, string text, int lineNumber = 7) =>
        new(TestFiles.At(position, text), lineNumber);

    public static NachaParseException Fails(Action action)
    {
        var ex = Assert.Throws<NachaParseException>(action);
        Assert.Equal("Test Field", ex.FieldName);
        return ex;
    }
}
