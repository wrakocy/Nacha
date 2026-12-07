namespace Wrak.Nacha.Writing;

/// <summary>What <see cref="NachaFileWriter"/> puts after each 94-character record.</summary>
public enum NachaLineEnding
{
    /// <summary>A carriage return and a line feed (<c>\r\n</c>).</summary>
    CrLf,

    /// <summary>A line feed (<c>\n</c>).</summary>
    Lf,

    /// <summary>Nothing: the records run together as one stream of 94-character records.</summary>
    None,
}
