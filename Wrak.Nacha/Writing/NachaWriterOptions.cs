namespace Wrak.Nacha.Writing;

/// <summary>Options for <see cref="NachaFileWriter"/> and <see cref="NachaFile.ToNachaString(NachaWriterOptions?)"/>.</summary>
public sealed class NachaWriterOptions
{
    /// <summary>What follows each record, including the last. Defaults to <see cref="NachaLineEnding.CrLf"/>.</summary>
    public NachaLineEnding LineEnding { get; set; } = NachaLineEnding.CrLf;

    /// <summary>
    /// When <see langword="true"/>, filler lines of 94 nines are added after the file control record until the
    /// line count is a multiple of 10. Defaults to <see langword="true"/>.
    /// </summary>
    public bool PadToBlock { get; set; } = true;
}
