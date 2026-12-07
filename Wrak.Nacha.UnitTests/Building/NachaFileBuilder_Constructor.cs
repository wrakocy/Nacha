using Wrak.Nacha.Building;
using Wrak.Nacha.Records;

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

    [Fact]
    public void AddBatchThrowsOnNullArguments()
    {
        var builder = new NachaFileBuilder("A", "B", "C", "D", Now);
        var code = ServiceClassCode.MixedDebitsAndCredits;

        Assert.Throws<ArgumentNullException>(() => builder.AddBatch(code, null!, "N", "I", "D", Now, "O"));
        Assert.Throws<ArgumentNullException>(() => builder.AddBatch(code, "PPD", null!, "I", "D", Now, "O"));
        Assert.Throws<ArgumentNullException>(() => builder.AddBatch(code, "PPD", "N", null!, "D", Now, "O"));
        Assert.Throws<ArgumentNullException>(() => builder.AddBatch(code, "PPD", "N", "I", null!, Now, "O"));
        Assert.Throws<ArgumentNullException>(() => builder.AddBatch(code, "PPD", "N", "I", "D", Now, null!));
    }
}
