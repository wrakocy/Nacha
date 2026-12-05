using Wrak.Nacha.Layouts;

namespace Wrak.Nacha.UnitTests.Layouts;

public class AddendaLayout_Fields
{
    [Fact]
    public void PaymentCoversTheWholeRecord() => LayoutAssert.CoversWholeRecord(AddendaLayout.Payment.All);

    [Fact]
    public void NotificationOfChangeCoversTheWholeRecord() => LayoutAssert.CoversWholeRecord(AddendaLayout.NotificationOfChange.All);

    [Fact]
    public void ReturnCoversTheWholeRecord() => LayoutAssert.CoversWholeRecord(AddendaLayout.Return.All);

    [Fact]
    public void AreAllListed()
    {
        LayoutAssert.EveryDeclaredFieldIsListed(typeof(AddendaLayout.Payment), AddendaLayout.Payment.All);
        LayoutAssert.EveryDeclaredFieldIsListed(typeof(AddendaLayout.NotificationOfChange), AddendaLayout.NotificationOfChange.All);
        LayoutAssert.EveryDeclaredFieldIsListed(typeof(AddendaLayout.Return), AddendaLayout.Return.All);
    }

    [Fact]
    public void AllVariantsShareTheTypeCodeField()
    {
        foreach (var all in new[] { AddendaLayout.Payment.All, AddendaLayout.NotificationOfChange.All, AddendaLayout.Return.All })
        {
            Assert.Contains(AddendaLayout.AddendaTypeCode, all.Select(f => f).ToList());
        }
    }
}
