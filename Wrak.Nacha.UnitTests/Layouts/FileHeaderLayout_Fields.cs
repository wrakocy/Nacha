using Wrak.Nacha.Layouts;

namespace Wrak.Nacha.UnitTests.Layouts;

public class FileHeaderLayout_Fields
{
    [Fact]
    public void CoverTheWholeRecord() => LayoutAssert.CoversWholeRecord(FileHeaderLayout.All);

    [Fact]
    public void AreAllListed() => LayoutAssert.EveryDeclaredFieldIsListed(typeof(FileHeaderLayout), FileHeaderLayout.All);

    [Fact]
    public void ImmediateOriginIsPositions14To23()
    {
        Assert.Equal(14, FileHeaderLayout.ImmediateOrigin.Start);
        Assert.Equal(23, FileHeaderLayout.ImmediateOrigin.End);
    }
}
