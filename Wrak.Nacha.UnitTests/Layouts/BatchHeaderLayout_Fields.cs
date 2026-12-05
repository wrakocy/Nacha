using Wrak.Nacha.Layouts;

namespace Wrak.Nacha.UnitTests.Layouts;

public class BatchHeaderLayout_Fields
{
    [Fact]
    public void CoverTheWholeRecord() => LayoutAssert.CoversWholeRecord(BatchHeaderLayout.All);

    [Fact]
    public void AreAllListed() => LayoutAssert.EveryDeclaredFieldIsListed(typeof(BatchHeaderLayout), BatchHeaderLayout.All);
}
