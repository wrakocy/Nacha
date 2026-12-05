using Wrak.Nacha.Layouts;

namespace Wrak.Nacha.UnitTests.Layouts;

public class FileControlLayout_Fields
{
    [Fact]
    public void CoverTheWholeRecord() => LayoutAssert.CoversWholeRecord(FileControlLayout.All);

    [Fact]
    public void AreAllListed() => LayoutAssert.EveryDeclaredFieldIsListed(typeof(FileControlLayout), FileControlLayout.All);
}
