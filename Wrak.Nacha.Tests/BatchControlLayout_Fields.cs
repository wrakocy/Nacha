using Wrak.Nacha.Layouts;

namespace Wrak.Nacha.Tests;

public class BatchControlLayout_Fields
{
    [Fact]
    public void CoverTheWholeRecord() => LayoutAssert.CoversWholeRecord(BatchControlLayout.All);

    [Fact]
    public void AreAllListed() => LayoutAssert.EveryDeclaredFieldIsListed(typeof(BatchControlLayout), BatchControlLayout.All);
}
