using Wrak.Nacha.Layouts;

namespace Wrak.Nacha.UnitTests.Layouts;

public class EntryDetailLayout_Fields
{
    [Fact]
    public void GenericVariantCoversTheWholeRecord() => LayoutAssert.CoversWholeRecord(EntryDetailLayout.Generic);

    [Fact]
    public void CtxVariantCoversTheWholeRecord() => LayoutAssert.CoversWholeRecord(EntryDetailLayout.Ctx);

    [Fact]
    public void AreAllListed() =>
        LayoutAssert.EveryDeclaredFieldIsListed(typeof(EntryDetailLayout), EntryDetailLayout.Generic, EntryDetailLayout.Ctx);

    [Fact]
    public void VariantsShareTheCommonFields()
    {
        // Positions 1-39 and 79-94 are the same for every SEC code.
        var generic = EntryDetailLayout.Generic.Where(f => f.End <= 39 || f.Start >= 79).Select(f => (f.Name, f.Start, f.Length));
        var ctx = EntryDetailLayout.Ctx.Where(f => f.End <= 39 || f.Start >= 79).Select(f => (f.Name, f.Start, f.Length));
        Assert.Equal(generic, ctx);
    }
}
