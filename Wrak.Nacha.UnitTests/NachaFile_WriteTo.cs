using Wrak.Nacha.Writing;

namespace Wrak.Nacha.UnitTests;

public class NachaFile_WriteTo
{
    private static NachaFile File() => NachaFile.Parse(TestFiles.Read(TestFiles.PpdCredits));

    [Fact]
    public void WritesToATextWriterWithCrLfByDefault()
    {
        var writer = new StringWriter();

        File().WriteTo(writer);

        Assert.Equal(TestFiles.Read(TestFiles.PpdCredits).Replace("\n", "\r\n"), writer.ToString());
    }

    [Fact]
    public void WritesToATextWriterWithTheOptions()
    {
        var writer = new StringWriter();

        File().WriteTo(writer, new NachaWriterOptions { LineEnding = NachaLineEnding.Lf });

        Assert.Equal(TestFiles.Read(TestFiles.PpdCredits), writer.ToString());
    }

    [Fact]
    public void WritesToAStreamAsAsciiAndLeavesItOpen()
    {
        var stream = new MemoryStream();

        File().WriteTo(stream, new NachaWriterOptions { LineEnding = NachaLineEnding.Lf });

        Assert.True(stream.CanWrite);
        Assert.Equal((byte)'1', stream.ToArray()[0]);
        Assert.Equal(TestFiles.Read(TestFiles.PpdCredits), System.Text.Encoding.ASCII.GetString(stream.ToArray()));
    }

    [Fact]
    public void ThrowsOnANullDestination()
    {
        Assert.Throws<ArgumentNullException>(() => File().WriteTo((TextWriter)null!));
        Assert.Throws<ArgumentNullException>(() => File().WriteTo((Stream)null!));
    }
}
