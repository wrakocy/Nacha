using System.Reflection;
using Wrak.Nacha.Layouts;

namespace Wrak.Nacha.UnitTests.Layouts;

internal static class LayoutAssert
{
    public static void CoversWholeRecord(IReadOnlyList<FieldDefinition> fields)
    {
        foreach (var field in fields)
        {
            var expected = field.Name is "Immediate Destination" or "Immediate Origin" ? FieldJustification.Right : FieldJustification.Left;
            Assert.True(field.Justification == expected, $"{field.Name} should be {expected}-justified");
        }

        var next = 1;
        foreach (var field in fields)
        {
            Assert.True(field.Length > 0, $"{field.Name} has no length");
            Assert.True(field.Start == next, $"{field.Name} starts at {field.Start} but position {next} was expected");
            next = field.End + 1;
        }

        Assert.Equal(94, next - 1);
    }

    public static List<FieldDefinition> DeclaredFields(Type layout) =>
        layout.GetFields(BindingFlags.Public | BindingFlags.Static)
            .Where(f => f.FieldType == typeof(FieldDefinition))
            .Select(f => (FieldDefinition)f.GetValue(null)!)
            .ToList();

    public static void EveryDeclaredFieldIsListed(Type layout, params IReadOnlyList<FieldDefinition>[] lists)
    {
        foreach (var field in DeclaredFields(layout))
        {
            Assert.True(
                lists.Any(list => list.Any(f => f.Name == field.Name && f.Start == field.Start && f.Length == field.Length)),
                $"{layout.Name}: {field.Name} ({field.Start}) is declared but missing from every All list");
        }
    }
}
