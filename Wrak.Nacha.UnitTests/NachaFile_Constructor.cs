using Wrak.Nacha.Records;

namespace Wrak.Nacha.UnitTests;

public class NachaFile_Constructor
{
    private static FileHeaderRecord Header() =>
        new(1, "021000021", "011000015", new DateTime(2026, 12, 1), null, 'A', 94, 10, '1', "BANK", "COMPANY", string.Empty);

    private static FileControlRecord Control() => new(0, 0, 0, 0, 0m, 0m);

    private static Batch Batch() => new(
        new BatchHeaderRecord(ServiceClassCode.MixedDebitsAndCredits, "CO", string.Empty, "1555000001", "PPD", "PAY", string.Empty, new DateTime(2026, 12, 3), string.Empty, '1', "01100001", 1),
        null,
        new BatchControlRecord(ServiceClassCode.MixedDebitsAndCredits, 0, 0, 0m, 0m, "1555000001", string.Empty, "01100001", 1));

    [Fact]
    public void KeepsTheArguments()
    {
        var header = Header();
        var control = Control();
        var batch = Batch();

        var file = new NachaFile(header, new[] { batch }, control, 3);

        Assert.Same(header, file.Header);
        Assert.Same(control, file.Control);
        Assert.Same(batch, Assert.Single(file.Batches));
        Assert.Equal(3, file.FillerLineCount);
    }

    [Fact]
    public void FillerLineCountDefaultsToNull()
    {
        Assert.Null(new NachaFile(Header(), new[] { Batch() }, Control()).FillerLineCount);
    }

    [Fact]
    public void CopiesTheBatches()
    {
        var batches = new List<Batch> { Batch() };

        var file = new NachaFile(Header(), batches, Control());
        batches.Add(Batch());

        Assert.Single(file.Batches);
    }

    [Fact]
    public void NullBatchesAreAnEmptyList()
    {
        Assert.Empty(new NachaFile(Header(), null, Control()).Batches);
    }

    [Fact]
    public void ThrowsOnANullBatch()
    {
        Assert.Throws<ArgumentException>(() => new NachaFile(Header(), new Batch?[] { null }!, Control()));
    }

    [Fact]
    public void ThrowsOnANullHeaderOrControl()
    {
        Assert.Throws<ArgumentNullException>(() => new NachaFile(null!, null, Control()));
        Assert.Throws<ArgumentNullException>(() => new NachaFile(Header(), null, null!));
    }

    [Fact]
    public void BatchThrowsOnANullHeaderOrControl()
    {
        var good = Batch();
        Assert.Throws<ArgumentNullException>(() => new Batch(null!, null, good.Control));
        Assert.Throws<ArgumentNullException>(() => new Batch(good.Header, null, null!));
    }

    [Fact]
    public void EntryCopiesItsAddendaAndRejectsANullDetail()
    {
        var detail = new EntryDetailRecord(22, "02100002", '1', "1", 1m, string.Empty, "NAME", string.Empty, true, "011000010000001");
        var addenda = new List<AddendaRecord> { new PaymentAddendaRecord("INFO", 1, 1) };

        var entry = new Entry(detail, addenda);
        addenda.Clear();

        Assert.Same(detail, entry.Detail);
        Assert.Single(entry.Addenda);
        Assert.Empty(new Entry(detail).Addenda);
        Assert.Throws<ArgumentNullException>(() => new Entry(null!));
    }
}
