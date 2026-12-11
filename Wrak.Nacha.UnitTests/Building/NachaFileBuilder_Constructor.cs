using Wrak.Nacha.Building;

namespace Wrak.Nacha.UnitTests.Building;

public class NachaFileBuilder_Constructor
{
    private static readonly DateTime Now = new(2026, 12, 3);

    [Fact]
    public void ThrowsOnNullArguments()
    {
        Assert.Throws<ArgumentNullException>(() => new NachaFileBuilder(null!, "A", "B", "C", Now));
        Assert.Throws<ArgumentNullException>(() => new NachaFileBuilder("A", null!, "B", "C", Now));
        Assert.Throws<ArgumentNullException>(() => new NachaFileBuilder("A", "B", null!, "C", Now));
        Assert.Throws<ArgumentNullException>(() => new NachaFileBuilder("A", "B", "C", null!, Now));
    }

    [Fact]
    public void ThrowsOnNullOptions()
    {
        var builder = new NachaFileBuilder("A", "B", "C", "D", Now);

        Assert.Throws<ArgumentNullException>(() => builder.WithReferenceCode(null!));
    }
}
