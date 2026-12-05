namespace Wrak.Nacha.Parsing;

/// <summary>Options for <see cref="NachaFileReader"/> and <see cref="NachaFile.Parse(string, NachaReaderOptions?)"/>.</summary>
public sealed class NachaReaderOptions
{
    /// <summary>
    /// When <see langword="true"/>, a line shorter than 94 characters is right-padded with spaces before it is
    /// parsed; a longer line is always an error. Defaults to <see langword="false"/>.
    /// </summary>
    public bool AllowShortRecords { get; set; }
}
