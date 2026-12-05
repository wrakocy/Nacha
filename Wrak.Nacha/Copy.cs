using System.Collections.ObjectModel;

namespace Wrak.Nacha;

internal static class Copy
{
    /// <summary>Copies a sequence into a read-only list; a null sequence is an empty list, a null element is an error.</summary>
    public static IReadOnlyList<T> ToReadOnlyList<T>(IEnumerable<T>? source, string paramName)
        where T : class
    {
        var list = new List<T>();
        if (source != null)
        {
            foreach (var item in source)
            {
                list.Add(item ?? throw new ArgumentException("The sequence contains a null element.", paramName));
            }
        }

        return new ReadOnlyCollection<T>(list);
    }
}
