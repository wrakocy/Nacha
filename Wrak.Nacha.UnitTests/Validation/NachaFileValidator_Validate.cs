using Wrak.Nacha.Records;
using Wrak.Nacha.Validation;
using static Wrak.Nacha.Validation.NachaValidationCode;

namespace Wrak.Nacha.UnitTests.Validation;

public class NachaFileValidator_Validate
{
    private static readonly NachaFileValidator Validator = new();

    private static IReadOnlyList<NachaValidationError> Validate(NachaFile file) => Validator.Validate(file);

    private static NachaFile Mutated(string fixture, Action<List<string>> edit)
    {
        var lines = TestFiles.Lines(fixture).ToList();
        edit(lines);
        return NachaFile.Parse(TestFiles.Join(lines));
    }

    private static void AssertExactly(NachaFile file, NachaValidationCode expected)
    {
        var errors = Validate(file);
        var error = Assert.Single(errors);
        Assert.Equal(expected, error.Code);
    }

    // multi-batch.ach line indexes
    private const int FileHeader = 0;
    private const int BatchHeader1 = 1;
    private const int Entry1 = 2;
    private const int Entry2 = 3;
    private const int BatchControl1 = 4;
    private const int BatchHeader2 = 5;
    private const int Entry3 = 6;
    private const int Addenda3 = 7;
    private const int Entry4 = 8;
    private const int BatchControl2 = 9;
    private const int FileControl = 10;

    // --- the fixtures

    [Theory]
    [InlineData(TestFiles.PpdPrenotes)]
    [InlineData(TestFiles.PpdCredits)]
    [InlineData(TestFiles.CcdDebitsLegacyHeader)]
    [InlineData(TestFiles.CcdDebits)]
    [InlineData(TestFiles.MultiBatch)]
    [InlineData(TestFiles.CtxThreeAddenda)]
    [InlineData(TestFiles.Return)]
    [InlineData(TestFiles.Noc)]
    [InlineData(TestFiles.WebDebits)]
    [InlineData(TestFiles.TelDebits)]
    [InlineData(TestFiles.PpdPayrollMixed)]
    [InlineData(TestFiles.PpdLedgerLoanCodes)]
    [InlineData(TestFiles.CcdZeroDollarRemittance)]
    [InlineData(TestFiles.PpdCreditsNoFiller)]
    [InlineData(TestFiles.SameDayAch)]
    [InlineData(TestFiles.ReturnDatesOfDeath)]
    [InlineData(TestFiles.NocChangeCodes)]
    [InlineData(TestFiles.LargeFile)]
    public void FindsNothingInAValidFile(string fixture)
    {
        var errors = Validate(NachaFile.Parse(TestFiles.Read(fixture)));
        Assert.Empty(errors);
    }

    [Fact]
    public void FlagsOnlyTheRoutingNumbersThatFailTheirCheckDigit()
    {
        var errors = Validate(NachaFile.Parse(TestFiles.Read(TestFiles.PpdCreditsBadRouting)));

        Assert.Equal(new[] { InvalidRoutingNumber, InvalidRoutingNumber }, errors.Select(e => e.Code));
        Assert.Equal(new int?[] { 3, 4 }, errors.Select(e => e.LineNumber));
        Assert.Contains("112233445", errors[0].Message);
        Assert.Contains("556677889", errors[1].Message);
        Assert.Equal(8, RoutingNumber.ComputeCheckDigit("11223344"));
        Assert.Equal(0, RoutingNumber.ComputeCheckDigit("55667788"));
    }

    [Fact]
    public void ReturnsEveryErrorNotJustTheFirst()
    {
        var file = Mutated(TestFiles.MultiBatch, lines =>
        {
            lines[BatchControl1] = TestFiles.Put(lines[BatchControl1], 11, "0000000001");
            lines[FileControl] = TestFiles.Put(lines[FileControl], 2, "000009");
        });

        Assert.Equal(new[] { BatchEntryHashMismatch, FileBatchCountMismatch }, Validate(file).Select(e => e.Code));
    }

    [Fact]
    public void ReportsTheLineNumberOfTheOffendingRecord()
    {
        var file = Mutated(TestFiles.MultiBatch, lines =>
            lines[BatchControl2] = TestFiles.Put(lines[BatchControl2], 21, "000000000001"));

        var error = Assert.Single(Validate(file));
        Assert.Equal(BatchTotalDebitMismatch, error.Code);
        Assert.Equal(BatchControl2 + 1, error.LineNumber);
        Assert.Contains("Line 10", error.ToString());
    }

    // --- one negative test per rule: mutate exactly one field of a valid file

    [Fact]
    public void BatchEntryAddendaCount() =>
        AssertExactly(Mutated(TestFiles.MultiBatch, l => l[BatchControl1] = TestFiles.Put(l[BatchControl1], 5, "000003")), BatchEntryAddendaCountMismatch);

    [Fact]
    public void BatchEntryHash() =>
        AssertExactly(Mutated(TestFiles.MultiBatch, l => l[BatchControl1] = TestFiles.Put(l[BatchControl1], 11, "0000000001")), BatchEntryHashMismatch);

    [Fact]
    public void BatchTotalCredit() =>
        AssertExactly(Mutated(TestFiles.MultiBatch, l => l[BatchControl1] = TestFiles.Put(l[BatchControl1], 33, "000000425051")), BatchTotalCreditMismatch);

    [Fact]
    public void BatchTotalDebit() =>
        AssertExactly(Mutated(TestFiles.MultiBatch, l => l[BatchControl2] = TestFiles.Put(l[BatchControl2], 21, "000000062346")), BatchTotalDebitMismatch);

    [Fact]
    public void BatchControlServiceClassCode() =>
        AssertExactly(Mutated(TestFiles.MultiBatch, l => l[BatchControl1] = TestFiles.Put(l[BatchControl1], 2, "200")), BatchServiceClassCodeMismatch);

    [Fact]
    public void BatchControlCompanyIdentification() =>
        AssertExactly(Mutated(TestFiles.MultiBatch, l => l[BatchControl1] = TestFiles.Put(l[BatchControl1], 45, "1555000009")), BatchCompanyIdentificationMismatch);

    [Fact]
    public void BatchControlCompanyIdentificationMessageEchoesNeitherValue()
    {
        var file = Mutated(TestFiles.MultiBatch, l => l[BatchControl1] = TestFiles.Put(l[BatchControl1], 45, "1555000009"));
        var error = Assert.Single(Validate(file));

        var headerId = file.Batches[0].Header.CompanyIdentification;
        Assert.NotEmpty(headerId);
        Assert.DoesNotContain("1555000009", error.Message);
        Assert.DoesNotContain(headerId, error.Message);
    }

    [Fact]
    public void BatchControlOriginatingDfi() =>
        AssertExactly(Mutated(TestFiles.MultiBatch, l => l[BatchControl1] = TestFiles.Put(l[BatchControl1], 80, "01100002")), BatchOriginatingDfiMismatch);

    [Fact]
    public void BatchControlBatchNumber() =>
        AssertExactly(Mutated(TestFiles.MultiBatch, l => l[BatchControl1] = TestFiles.Put(l[BatchControl1], 88, "0000009")), BatchNumberMismatch);

    [Fact]
    public void BatchNumbersMustAscend()
    {
        var file = Mutated(TestFiles.MultiBatch, l =>
        {
            l[BatchHeader2] = TestFiles.Put(l[BatchHeader2], 88, "0000001");
            l[BatchControl2] = TestFiles.Put(l[BatchControl2], 88, "0000001");
        });

        AssertExactly(file, BatchNumberNotAscending);
    }

    [Fact]
    public void TraceNumbersMustAscendWithinABatch() =>
        AssertExactly(Mutated(TestFiles.MultiBatch, l => l[Entry2] = TestFiles.Put(l[Entry2], 80, "053000190000000")), TraceNumberNotAscending);

    [Fact]
    public void TraceNumbersMayRestartInANewBatch()
    {
        // Batch 2 starting below batch 1's last trace number is fine: the rule is per batch.
        var file = Mutated(TestFiles.MultiBatch, l =>
        {
            l[Entry3] = TestFiles.Put(l[Entry3], 80, "053000190000001");
            l[Addenda3] = TestFiles.Put(l[Addenda3], 88, "0000001");
            l[Entry4] = TestFiles.Put(l[Entry4], 80, "053000190000002");
        });

        Assert.Empty(Validate(file));
    }

    [Fact]
    public void RoutingNumberCheckDigit() =>
        AssertExactly(Mutated(TestFiles.MultiBatch, l => l[Entry1] = TestFiles.Put(l[Entry1], 12, "4")), InvalidRoutingNumber);

    [Fact]
    public void CreditInADebitsOnlyBatch()
    {
        // Batch 1 holds two credits; call it a 225 (debits only) batch in both its header and its control.
        var file = Mutated(TestFiles.MultiBatch, l =>
        {
            l[BatchHeader1] = TestFiles.Put(l[BatchHeader1], 2, "225");
            l[BatchControl1] = TestFiles.Put(l[BatchControl1], 2, "225");
        });

        var errors = Validate(file);
        Assert.Equal(2, errors.Count);
        Assert.All(errors, e => Assert.Equal(CreditInDebitsOnlyBatch, e.Code));
    }

    [Fact]
    public void DebitInACreditsOnlyBatch()
    {
        var file = Mutated(TestFiles.MultiBatch, l =>
        {
            l[BatchHeader2] = TestFiles.Put(l[BatchHeader2], 2, "220");
            l[BatchControl2] = TestFiles.Put(l[BatchControl2], 2, "220");
        });

        var errors = Validate(file);
        Assert.Equal(2, errors.Count);
        Assert.All(errors, e => Assert.Equal(DebitInCreditsOnlyBatch, e.Code));
    }

    [Fact]
    public void AddendaIndicatorSaysNoneButOneFollows() =>
        AssertExactly(Mutated(TestFiles.MultiBatch, l => l[Entry3] = TestFiles.Put(l[Entry3], 79, "0")), AddendaIndicatorMismatch);

    [Fact]
    public void AddendaIndicatorSaysOneButNoneFollows() =>
        AssertExactly(Mutated(TestFiles.MultiBatch, l => l[Entry4] = TestFiles.Put(l[Entry4], 79, "1")), AddendaIndicatorMismatch);

    [Fact]
    public void AddendaEntryDetailSequenceMustMatchTheTrace() =>
        AssertExactly(Mutated(TestFiles.MultiBatch, l => l[Addenda3] = TestFiles.Put(l[Addenda3], 88, "0000009")), AddendaEntrySequenceMismatch);

    [Fact]
    public void ReturnAddendaTraceMustMatchTheEntry() =>
        AssertExactly(Mutated(TestFiles.Return, l => l[3] = TestFiles.Put(l[3], 80, "072000320000002")), AddendaEntrySequenceMismatch);

    [Fact]
    public void NocAddendaTraceMustMatchTheEntry() =>
        AssertExactly(Mutated(TestFiles.Noc, l => l[3] = TestFiles.Put(l[3], 80, "011000130000002")), AddendaEntrySequenceMismatch);

    [Fact]
    public void ACcdEntryMayHaveOnlyOneAddenda()
    {
        // A second 05 addenda after entry 3, with every count corrected so only the limit is broken.
        var file = Mutated(TestFiles.MultiBatch, l =>
        {
            l.Insert(Addenda3 + 1, TestFiles.Put(l[Addenda3], 84, "0002"));
            l[BatchControl2 + 1] = TestFiles.Put(l[BatchControl2 + 1], 5, "000004");
            l[FileControl + 1] = TestFiles.Put(l[FileControl + 1], 14, "00000006");
            l.RemoveAt(l.Count - 1); // one filler line fewer keeps the file a multiple of 10 lines
        });

        AssertExactly(file, TooManyAddenda);
    }

    [Fact]
    public void ACtxEntryMayNotHaveMoreAddendaThanItDeclares()
    {
        var file = Mutated(TestFiles.CtxThreeAddenda, l =>
        {
            l.Insert(6, TestFiles.Put(l[5], 84, "0004"));
            l[7] = TestFiles.Put(l[7], 5, "000005");
            l[8] = TestFiles.Put(l[8], 14, "00000005");
            l.RemoveAt(l.Count - 1);
        });

        AssertExactly(file, TooManyAddenda);
    }

    [Fact]
    public void ATelEntryMayNotHaveAddenda()
    {
        var file = Mutated(TestFiles.MultiBatch, l =>
        {
            l[BatchHeader2] = TestFiles.Put(l[BatchHeader2], 51, "TEL");
        });

        AssertExactly(file, TooManyAddenda);
    }

    [Fact]
    public void FileBatchCount() =>
        AssertExactly(Mutated(TestFiles.MultiBatch, l => l[FileControl] = TestFiles.Put(l[FileControl], 2, "000003")), FileBatchCountMismatch);

    [Fact]
    public void FileBlockCount() =>
        AssertExactly(Mutated(TestFiles.MultiBatch, l => l[FileControl] = TestFiles.Put(l[FileControl], 8, "000003")), FileBlockCountMismatch);

    [Fact]
    public void FileEntryAddendaCount() =>
        AssertExactly(Mutated(TestFiles.MultiBatch, l => l[FileControl] = TestFiles.Put(l[FileControl], 14, "00000006")), FileEntryAddendaCountMismatch);

    [Fact]
    public void FileEntryHash() =>
        AssertExactly(Mutated(TestFiles.MultiBatch, l => l[FileControl] = TestFiles.Put(l[FileControl], 22, "0000000001")), FileEntryHashMismatch);

    [Fact]
    public void FileTotalDebit() =>
        AssertExactly(Mutated(TestFiles.MultiBatch, l => l[FileControl] = TestFiles.Put(l[FileControl], 32, "000000062346")), FileTotalDebitMismatch);

    [Fact]
    public void FileTotalCredit() =>
        AssertExactly(Mutated(TestFiles.MultiBatch, l => l[FileControl] = TestFiles.Put(l[FileControl], 44, "000000425051")), FileTotalCreditMismatch);

    [Fact]
    public void FillerMustPadTheFileToAMultipleOfTenLines() =>
        AssertExactly(Mutated(TestFiles.MultiBatch, l => l.RemoveAt(l.Count - 1)), FillerLineCountInvalid);

    [Fact]
    public void AFileWithNoFillerAtAllIsFlaggedWhenItIsNotAMultipleOfTen()
    {
        var content = TestFiles.Join(TestFiles.RecordLines(TestFiles.MultiBatch));

        AssertExactly(NachaFile.Parse(content), FillerLineCountInvalid);
    }


    [Fact]
    public void ANonAsciiCharacterInAName()
    {
        var file = Mutated(TestFiles.MultiBatch, l => l[Entry1] = TestFiles.Put(l[Entry1], 55, "ALICE EXAMPLÉ"));

        var error = Assert.Single(Validate(file));
        Assert.Equal(InvalidCharacter, error.Code);
        Assert.Contains("ReceiverName", error.Message);
        Assert.Contains("U+00C9", error.Message);
        Assert.Equal(Entry1 + 1, error.LineNumber);
    }

    [Theory]
    [InlineData(FileHeader, 64)] // file header: immediate origin name
    [InlineData(BatchHeader1, 5)] // batch header: company name
    [InlineData(Addenda3, 4)] // addenda: payment related information
    public void NonAsciiCharactersAreFoundInEveryRecordType(int lineIndex, int position)
    {
        var file = Mutated(TestFiles.MultiBatch, l => l[lineIndex] = TestFiles.Put(l[lineIndex], position, "é"));

        AssertExactly(file, InvalidCharacter);
    }

    [Fact]
    public void ControlCharactersAreNotAllowed()
    {
        var file = Mutated(TestFiles.MultiBatch, l => l[Entry1] = TestFiles.Put(l[Entry1], 55, "ALICE\tEXAMPLE"));

        AssertExactly(file, InvalidCharacter);
    }

    [Fact]
    public void TildeAndSpaceAreTheEdgesOfTheAllowedRange()
    {
        var file = Mutated(TestFiles.MultiBatch, l => l[Entry1] = TestFiles.Put(l[Entry1], 55, "~ALICE EXAMPLE ~"));

        Assert.Empty(Validate(file));
    }

    // --- a file built in code, with no RawLine

    private static NachaFile BuildFile(
        string receivingDfi = "02100002",
        char checkDigit = '1',
        decimal amount = 10.00m,
        decimal controlCredits = 10.00m,
        string name = "ALICE EXAMPLE")
    {
        var header = new FileHeaderRecord(1, "021000021", "011000015", new DateTime(2026, 12, 1), new TimeSpan(8, 30, 0), 'A', 94, 10, '1', "TEST DEST BANK", "TEST ORIGIN CO", string.Empty);
        var detail = new EntryDetailRecord(22, receivingDfi, checkDigit, "1000000011", amount, "EMP0001", name, string.Empty, false, "053000190000001");
        var batchHeader = new BatchHeaderRecord(ServiceClassCode.CreditsOnly, "TEST PAYROLL CO", string.Empty, "1555000001", "PPD", "PAYROLL", string.Empty, new DateTime(2026, 12, 3), string.Empty, '1', "01100001", 1);
        var batchControl = new BatchControlRecord(ServiceClassCode.CreditsOnly, 1, long.Parse(receivingDfi.Length == 8 && receivingDfi.All(char.IsDigit) ? receivingDfi : "0"), 0m, controlCredits, "1555000001", string.Empty, "01100001", 1);
        var batch = new Batch(batchHeader, new[] { new Entry(detail) }, batchControl);
        var fileControl = new FileControlRecord(1, 1, 1, batchControl.EntryHash, 0m, controlCredits);
        return new NachaFile(header, new[] { batch }, fileControl);
    }

    [Fact]
    public void ValidatesAFileBuiltInCode()
    {
        var file = BuildFile();

        Assert.Null(file.Header.RawLine);
        Assert.Null(file.Batches[0].Entries[0].Detail.LineNumber);
        Assert.Empty(Validate(file));
    }

    [Fact]
    public void FindsErrorsInAFileBuiltInCodeWithoutLineNumbers()
    {
        var file = BuildFile(amount: 11.00m);

        var errors = Validate(file);

        Assert.Equal(new[] { BatchTotalCreditMismatch, FileTotalCreditMismatch }, errors.Select(e => e.Code));
        Assert.All(errors, e => Assert.Null(e.LineNumber));
    }

    [Fact]
    public void ChecksTheCharacterSetOfAFileBuiltInCode()
    {
        AssertExactly(BuildFile(name: "ALICE EXAMPLÉ"), InvalidCharacter);
    }

    [Fact]
    public void ANonAsciiCharacterInACharProperty()
    {
        var good = BuildFile();
        var header = new FileHeaderRecord(1, "021000021", "011000015", new DateTime(2026, 12, 1), new TimeSpan(8, 30, 0), 'É', 94, 10, '1', "TEST DEST BANK", "TEST ORIGIN CO", string.Empty);
        var file = new NachaFile(header, good.Batches, good.Control);

        var error = Assert.Single(Validate(file));

        Assert.Equal(InvalidCharacter, error.Code);
        Assert.Contains("FileIdModifier", error.Message);
        Assert.Contains("U+00C9", error.Message);
    }

    [Fact]
    public void ChecksATextPropertyWithANonPublicGetterOnACustomAddendaRecord()
    {
        var good = BuildFile();
        var entry = new Entry(good.Batches[0].Entries[0].Detail, new AddendaRecord[] { new CustomAddenda { Hidden = "É" } });
        var batch = new Batch(good.Batches[0].Header, new[] { entry }, good.Batches[0].Control);
        var file = new NachaFile(good.Header, new[] { batch }, good.Control);

        var errors = Validate(file);

        var error = Assert.Single(errors, e => e.Code == InvalidCharacter);
        Assert.Contains("Hidden", error.Message);
    }

    private sealed class CustomAddenda : AddendaRecord
    {
        public CustomAddenda()
            : base(PaymentTypeCode, null, null)
        {
        }

        public string Hidden { private get; set; } = string.Empty;

        public string WriteOnly
        {
            set => _ = value;
        }
    }

    [Fact]
    public void ChecksTheRoutingNumberOfAFileBuiltInCode()
    {
        AssertExactly(BuildFile(checkDigit: '2'), InvalidRoutingNumber);
    }

    [Fact]
    public void DoesNotThrowOnAMalformedRoutingNumber()
    {
        var file = BuildFile(receivingDfi: "NOTDIGIT", checkDigit: '1');

        var errors = Validate(file);

        Assert.Contains(errors, e => e.Code == InvalidRoutingNumber);
    }

    [Fact]
    public void AFileBuiltInCodeHasNoFillerLineCount()
    {
        var file = BuildFile();

        Assert.Null(file.FillerLineCount);
        Assert.DoesNotContain(Validate(file), e => e.Code == FillerLineCountInvalid);
    }

    [Fact]
    public void ThrowsOnNull()
    {
        Assert.Throws<ArgumentNullException>(() => Validator.Validate(null!));
    }
}
