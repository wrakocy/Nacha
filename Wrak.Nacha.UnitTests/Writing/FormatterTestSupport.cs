using Wrak.Nacha.Layouts;
using Wrak.Nacha.Records;
using Wrak.Nacha.Writing;

namespace Wrak.Nacha.UnitTests.Writing;

internal static class FormatterTestSupport
{
    public static TheoryData<string> Fixtures()
    {
        var data = new TheoryData<string>();
        foreach (var name in TestFiles.ParseableFixtures)
        {
            data.Add(name);
        }

        return data;
    }

    public static NachaFile Parse(string name) => NachaFile.Parse(TestFiles.Read(name));

    public static NachaFile PpdCredits() => Parse(TestFiles.PpdCredits);

    public static IEnumerable<(Batch Batch, Entry Entry)> Entries(NachaFile file) =>
        file.Batches.SelectMany(b => b.Entries.Select(e => (b, e)));

    public static void WritesEveryFieldOnce(FieldWriter writer, IReadOnlyList<FieldDefinition> layout)
    {
        var expected = layout.Select(f => f.Start).OrderBy(s => s).ToList();
        var actual = writer.WrittenFields.Select(f => f.Start).OrderBy(s => s).ToList();

        Assert.Equal(expected, actual);
    }
}
