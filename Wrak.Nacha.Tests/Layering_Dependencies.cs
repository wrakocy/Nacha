using System.Reflection;

namespace Wrak.Nacha.Tests;

/// <summary>
/// Writer-ready design: reading is one direction only. Records, Layouts and Validation never depend on Parsing,
/// so a future Wrak.Nacha.Writing namespace can reuse them. The only root type allowed to call into Parsing is
/// the NachaFile.Parse convenience facade.
/// </summary>
public class Layering_Dependencies
{
    private const string Parsing = "Wrak.Nacha.Parsing";
    private static readonly Assembly Library = typeof(NachaFile).Assembly;

    private static IEnumerable<Type> TypesIn(string ns) =>
        Library.GetTypes().Where(t => t.Namespace == ns || (t.Namespace?.StartsWith(ns + ".", StringComparison.Ordinal) ?? false));

    private static IEnumerable<Type> ReferencedTypes(Type type)
    {
        const BindingFlags all = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
        foreach (var field in type.GetFields(all))
        {
            yield return field.FieldType;
        }

        foreach (var method in type.GetMethods(all).Cast<MethodBase>().Concat(type.GetConstructors(all)))
        {
            foreach (var parameter in method.GetParameters())
            {
                yield return parameter.ParameterType;
            }

            if (method is MethodInfo info)
            {
                yield return info.ReturnType;
            }
        }

        foreach (var property in type.GetProperties(all))
        {
            yield return property.PropertyType;
        }

        if (type.BaseType != null)
        {
            yield return type.BaseType;
        }
    }

    private static bool InParsing(Type t) =>
        (t.IsArray || t.IsByRef ? t.GetElementType()! : t).Namespace == Parsing
        || (t.IsGenericType && t.GetGenericArguments().Any(InParsing));

    [Theory]
    [InlineData("Wrak.Nacha.Records")]
    [InlineData("Wrak.Nacha.Layouts")]
    [InlineData("Wrak.Nacha.Validation")]
    public void DoesNotReferenceParsing(string ns)
    {
        var types = TypesIn(ns).ToList();
        Assert.NotEmpty(types);
        foreach (var type in types)
        {
            Assert.DoesNotContain(ReferencedTypes(type), InParsing);
        }
    }

    [Theory]
    [InlineData(nameof(Batch))]
    [InlineData(nameof(Entry))]
    [InlineData(nameof(NachaException))]
    public void RootModelTypesDoNotReferenceParsing(string name)
    {
        var type = Library.GetType("Wrak.Nacha." + name)!;
        Assert.DoesNotContain(ReferencedTypes(type), InParsing);
    }

    [Fact]
    public void ParsingExceptionDerivesFromTheSharedBase()
    {
        Assert.True(typeof(NachaException).IsAssignableFrom(typeof(Parsing.NachaParseException)));
    }
}
