using System.Reflection;
using Wrak.Nacha.Layouts;

namespace Wrak.Nacha.Tests;

internal static class LayoutAssert
{
    /// <summary>Asserts the fields are contiguous, non-overlapping and cover positions 1-94 exactly.</summary>
    public static void CoversWholeRecord(IReadOnlyList<FieldDefinition> fields)
    {
        var next = 1;
        foreach (var field in fields)
        {
            Assert.True(field.Length > 0, $"{field.Name} has no length");
            Assert.True(field.Start == next, $"{field.Name} starts at {field.Start} but position {next} was expected");
            next = field.End + 1;
        }

        Assert.Equal(94, next - 1);
    }

    /// <summary>Every <see cref="FieldDefinition"/> field declared on the type, so a field left out of an All list is caught.</summary>
    public static List<FieldDefinition> DeclaredFields(Type layout) =>
        layout.GetFields(BindingFlags.Public | BindingFlags.Static)
            .Where(f => f.FieldType == typeof(FieldDefinition))
            .Select(f => (FieldDefinition)f.GetValue(null)!)
            .ToList();

    /// <summary>Asserts every declared field is in at least one of the lists.</summary>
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
