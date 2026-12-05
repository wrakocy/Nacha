using Wrak.Nacha.Parsing;
using Wrak.Nacha.Records;

namespace Wrak.Nacha.UnitTests;

public class NachaFile_Parse
{
    [Fact]
    public void ParsesAPpdFileOfPrenotes()
    {
        var content = TestFiles.Read(TestFiles.PpdPrenotes);

        var file = NachaFile.Parse(content);

        var header = file.Header;
        Assert.Equal(new DateTime(2019, 8, 14, 7, 45, 0), header.FileCreationDateTime);
        Assert.Equal("111000025", header.ImmediateOrigin);
        Assert.Equal("071000013", header.ImmediateDestination);
        Assert.Equal("HERON LOGISTICS", header.ImmediateOriginName);
        Assert.Equal("LAKESHORE SAVINGS BANK", header.ImmediateDestinationName);
        Assert.Equal('B', header.FileIdModifier);
        Assert.Equal(content.Split('\n')[0], header.RawLine);

        var control = file.Control;
        Assert.Equal(1, control.BatchCount);
        Assert.Equal(2, control.BlockCount);
        Assert.Equal(8, control.EntryAddendaCount);
        Assert.Equal(73527231, control.EntryHash);
        Assert.Equal(0, control.TotalCreditAmount);
        Assert.Equal(0, control.TotalDebitAmount);

        var batch = Assert.Single(file.Batches);
        Assert.Equal(file.Control.BatchCount, file.Batches.Count);
        Assert.Equal("PPD", batch.Header.StandardEntryClassCode);
        Assert.Equal("HERON LOGISTICS", batch.Header.CompanyName);
        Assert.Equal("PRENOTE", batch.Header.CompanyEntryDescription);
        Assert.Equal(8, batch.Entries.Count);
        Assert.Equal("02100008", batch.Entries[0].Detail.ReceivingDfiIdentification);
        Assert.Equal(0m, batch.Entries[0].Detail.Amount);
        Assert.Equal("ELENA R VASQUEZ", batch.Entries[0].Detail.ReceiverName);
        Assert.Equal(8, batch.Control.EntryAddendaCount);
        Assert.Equal(73527231L, batch.Control.EntryHash);
        Assert.Equal(0m, batch.Control.TotalCreditAmount);
        Assert.Equal(0m, batch.Control.TotalDebitAmount);
        Assert.Equal(8, file.FillerLineCount);
    }

    [Fact]
    public void ParsesAPpdFileOfCredits()
    {
        var file = NachaFile.Parse(TestFiles.Read(TestFiles.PpdCredits));

        var header = file.Header;
        Assert.Equal(new DateTime(2023, 11, 8, 14, 32, 0), header.FileCreationDateTime);
        Assert.Equal("061000052", header.ImmediateOrigin);
        Assert.Equal("322271627", header.ImmediateDestination);
        Assert.Equal("PINEWOOD DENTAL", header.ImmediateOriginName);
        Assert.Equal("CASCADE TRUST CO", header.ImmediateDestinationName);
        Assert.Equal('A', header.FileIdModifier);

        var control = file.Control;
        Assert.Equal(1, control.BatchCount);
        Assert.Equal(1, control.BlockCount);
        Assert.Equal(3, control.EntryAddendaCount);
        Assert.Equal(43427171, control.EntryHash);
        Assert.Equal(2637.77m, control.TotalCreditAmount);
        Assert.Equal(0, control.TotalDebitAmount);

        var batch = Assert.Single(file.Batches);
        Assert.Equal("PPD", batch.Header.StandardEntryClassCode);
        Assert.Equal("PINEWOOD DENTAL", batch.Header.CompanyName);
        Assert.Equal("PAYROLL", batch.Header.CompanyEntryDescription);
        Assert.Equal(new DateTime(2023, 11, 10), batch.Header.EffectiveEntryDate);
        Assert.Equal(3, batch.Entries.Count);
        Assert.Equal("32227162", batch.Entries[0].Detail.ReceivingDfiIdentification);
        Assert.Equal(1250.00m, batch.Entries[0].Detail.Amount);
        Assert.Equal("MARISOL T DUARTE", batch.Entries[0].Detail.ReceiverName);
        Assert.Equal(987.65m, batch.Entries[1].Detail.Amount);
        Assert.Equal(400.12m, batch.Entries[2].Detail.Amount);
        Assert.Equal(2637.77m, batch.Control.TotalCreditAmount);
        Assert.Equal(0m, batch.Control.TotalDebitAmount);
    }

    [Fact]
    public void ParsesACcdFileOfDebitsWithALegacyHeader()
    {
        var file = NachaFile.Parse(TestFiles.Read(TestFiles.CcdDebitsLegacyHeader));

        var header = file.Header;
        Assert.Equal(0, header.PriorityCode);
        Assert.Equal(new DateTime(2022, 3, 11, 9, 56, 0), header.FileCreationDateTime);
        Assert.Equal("5072916384", header.ImmediateOrigin);
        Assert.Equal("091000019", header.ImmediateDestination);
        Assert.Equal("DELTA MILLWORK", header.ImmediateOriginName);
        Assert.Equal("EASTBROOK NATIONAL", header.ImmediateDestinationName);
        Assert.Equal('C', header.FileIdModifier);

        var control = file.Control;
        Assert.Equal(1, control.BatchCount);
        Assert.Equal(1, control.BlockCount);
        Assert.Equal(4, control.EntryAddendaCount);
        Assert.Equal(14800056, control.EntryHash);
        Assert.Equal(0, control.TotalCreditAmount);
        Assert.Equal(31094.59m, control.TotalDebitAmount);

        var batch = Assert.Single(file.Batches);
        Assert.Equal("CCD", batch.Header.StandardEntryClassCode);
        Assert.Equal("DELTA MILLWORK", batch.Header.CompanyName);
        Assert.Equal(4, batch.Entries.Count);
        Assert.Equal("02100008", batch.Entries[0].Detail.ReceivingDfiIdentification);
        Assert.Equal(8412.50m, batch.Entries[0].Detail.Amount);
        Assert.Equal("NORTHGATE FREIGHT INC", batch.Entries[0].Detail.ReceiverName);
        Assert.Equal(31094.59m, batch.Control.TotalDebitAmount);
        Assert.Equal(0m, batch.Control.TotalCreditAmount);
    }

    [Fact]
    public void ParsesADebitsOnlyCcdFileWithLowercaseReceiverNames()
    {
        var file = NachaFile.Parse(TestFiles.Read(TestFiles.CcdDebits));

        var header = file.Header;
        Assert.Equal(new DateTime(2024, 6, 18, 11, 5, 0), header.FileCreationDateTime);
        Assert.Equal("091000019", header.ImmediateOrigin);
        Assert.Equal("061000052", header.ImmediateDestination);
        Assert.Equal("GRANITE BUILDERS", header.ImmediateOriginName);
        Assert.Equal("TIDEWATER BANK", header.ImmediateDestinationName);
        Assert.Equal('A', header.FileIdModifier);

        var control = file.Control;
        Assert.Equal(1, control.BatchCount);
        Assert.Equal(1, control.BlockCount);
        Assert.Equal(3, control.EntryAddendaCount);
        Assert.Equal(45427168, control.EntryHash);
        Assert.Equal(0, control.TotalCreditAmount);
        Assert.Equal(14603.75m, control.TotalDebitAmount);

        var batch = Assert.Single(file.Batches);
        Assert.Equal("CCD", batch.Header.StandardEntryClassCode);
        Assert.Equal(ServiceClassCode.DebitsOnly, batch.Header.ServiceClassCode);
        Assert.Equal("GRANITE BUILDERS", batch.Header.CompanyName);
        Assert.Equal("061824", batch.Header.CompanyDescriptiveDate);
        Assert.Equal(3, batch.Entries.Count);
        Assert.Equal("32227162", batch.Entries[0].Detail.ReceivingDfiIdentification);
        Assert.Equal(3184.00m, batch.Entries[0].Detail.Amount);
        Assert.Equal("river city plumbing", batch.Entries[0].Detail.ReceiverName);
        Assert.Equal(string.Empty, batch.Entries[1].Detail.IdentificationNumber);
        Assert.Equal(14603.75m, batch.Control.TotalDebitAmount);
    }

    [Fact]
    public void ParsesAWebFileWithRecurringAndSinglePaymentTypes()
    {
        var file = NachaFile.Parse(TestFiles.Read(TestFiles.WebDebits));

        var header = file.Header;
        Assert.Equal(new DateTime(2026, 9, 15, 22, 5, 0), header.FileCreationDateTime);
        Assert.Equal("111000025", header.ImmediateOrigin);
        Assert.Equal("021000089", header.ImmediateDestination);
        Assert.Equal("BRIGHTCART MARKET", header.ImmediateOriginName);
        Assert.Equal("CRESTVIEW CLEARING BANK", header.ImmediateDestinationName);

        var control = file.Control;
        Assert.Equal(1, control.BatchCount);
        Assert.Equal(1, control.BlockCount);
        Assert.Equal(5, control.EntryAddendaCount);
        Assert.Equal(54527169, control.EntryHash);
        Assert.Equal(353.98m, control.TotalDebitAmount);
        Assert.Equal(0m, control.TotalCreditAmount);
        Assert.Equal(1, file.FillerLineCount);

        var batch = Assert.Single(file.Batches);
        Assert.Equal("WEB", batch.Header.StandardEntryClassCode);
        Assert.Equal(ServiceClassCode.DebitsOnly, batch.Header.ServiceClassCode);
        Assert.Equal("BRIGHTCART MKT", batch.Header.CompanyName);
        Assert.Equal("SUBSCRIBE", batch.Header.CompanyEntryDescription);
        Assert.Equal(new DateTime(2026, 9, 16), batch.Header.EffectiveEntryDate);
        Assert.Equal(12, batch.Header.BatchNumber);
        Assert.Equal(5, batch.Control.EntryAddendaCount);
        Assert.Equal(54527169L, batch.Control.EntryHash);

        Assert.Equal(4, batch.Entries.Count);
        Assert.Equal(new[] { "R", "S", "R", "S" }, batch.Entries.Select(e => e.Detail.DiscretionaryData));
        Assert.Equal(new[] { 27, 37, 27, 27 }, batch.Entries.Select(e => e.Detail.TransactionCode));
        Assert.Equal(new[] { 24.99m, 159.00m, 49.99m, 120.00m }, batch.Entries.Select(e => e.Detail.Amount));
        Assert.Equal("LUCIA M FERRANTE", batch.Entries[0].Detail.ReceiverName);
        Assert.Equal("WEB-90041", batch.Entries[0].Detail.IdentificationNumber);

        var withAddenda = batch.Entries[1];
        Assert.True(withAddenda.Detail.AddendaRecordIndicator);

        var addenda = Assert.IsType<PaymentAddendaRecord>(Assert.Single(withAddenda.Addenda));
        Assert.Equal("ORDER 90042 ANNUAL PLAN", addenda.PaymentRelatedInformation);
        Assert.Equal(1, addenda.AddendaSequenceNumber);
        Assert.Equal(2, addenda.EntryDetailSequenceNumber);
        Assert.All(new[] { 0, 2, 3 }, i => Assert.Empty(batch.Entries[i].Addenda));
    }

    [Fact]
    public void ParsesATelFileWithoutAddenda()
    {
        var file = NachaFile.Parse(TestFiles.Read(TestFiles.TelDebits));

        Assert.Equal(new DateTime(2026, 9, 22, 13, 40, 0), file.Header.FileCreationDateTime);
        Assert.Equal("072000326", file.Header.ImmediateOrigin);
        Assert.Equal("044000037", file.Header.ImmediateDestination);

        var control = file.Control;
        Assert.Equal(1, control.BatchCount);
        Assert.Equal(1, control.BlockCount);
        Assert.Equal(3, control.EntryAddendaCount);
        Assert.Equal(8500040, control.EntryHash);
        Assert.Equal(275.65m, control.TotalDebitAmount);
        Assert.Equal(0m, control.TotalCreditAmount);
        Assert.Equal(3, file.FillerLineCount);

        var batch = Assert.Single(file.Batches);
        Assert.Equal("TEL", batch.Header.StandardEntryClassCode);
        Assert.Equal(ServiceClassCode.DebitsOnly, batch.Header.ServiceClassCode);
        Assert.Equal("NORTHWIND UTIL", batch.Header.CompanyName);
        Assert.Equal("BILLPAY", batch.Header.CompanyEntryDescription);
        Assert.Equal(3, batch.Header.BatchNumber);
        Assert.Equal(3, batch.Entries.Count);
        Assert.Equal(new[] { "S", "S", "R" }, batch.Entries.Select(e => e.Detail.DiscretionaryData));
        Assert.Equal(new[] { 27, 37, 27 }, batch.Entries.Select(e => e.Detail.TransactionCode));
        Assert.Equal(new[] { 87.50m, 123.95m, 64.20m }, batch.Entries.Select(e => e.Detail.Amount));
        Assert.All(batch.Entries, e => Assert.Empty(e.Addenda));
        Assert.All(batch.Entries, e => Assert.False(e.Detail.AddendaRecordIndicator));
    }

    [Fact]
    public void ParsesAMixedPayrollBatchWhoseOffsettingDebitEqualsTheCredits()
    {
        var file = NachaFile.Parse(TestFiles.Read(TestFiles.PpdPayrollMixed));

        var control = file.Control;
        Assert.Equal(1, control.BatchCount);
        Assert.Equal(2, control.BlockCount);
        Assert.Equal(7, control.EntryAddendaCount);
        Assert.Equal(72127182, control.EntryHash);
        Assert.Equal(11443.00m, control.TotalCreditAmount);
        Assert.Equal(11443.00m, control.TotalDebitAmount);
        Assert.Equal(9, file.FillerLineCount);

        var batch = Assert.Single(file.Batches);
        Assert.Equal("PPD", batch.Header.StandardEntryClassCode);
        Assert.Equal(ServiceClassCode.MixedDebitsAndCredits, batch.Header.ServiceClassCode);
        Assert.Equal("PAYROLL", batch.Header.CompanyEntryDescription);
        Assert.Equal(new DateTime(2026, 11, 6), batch.Header.EffectiveEntryDate);
        Assert.Equal(11443.00m, batch.Control.TotalCreditAmount);
        Assert.Equal(11443.00m, batch.Control.TotalDebitAmount);

        var details = batch.Entries.Select(e => e.Detail).ToList();
        Assert.Equal(7, details.Count);
        Assert.Equal(new[] { 22, 22, 32, 22, 22, 22, 27 }, details.Select(d => d.TransactionCode));
        Assert.Equal(6, details.Count(d => d.IsCredit));

        var offset = Assert.Single(details, d => d.IsDebit);
        Assert.Equal("09100001", offset.ReceivingDfiIdentification);
        Assert.Equal("COPPERLEAF BAKERY", offset.ReceiverName);
        Assert.Equal(details.Where(d => d.IsCredit).Sum(d => d.Amount), offset.Amount);
    }

    [Fact]
    public void ParsesGeneralLedgerAndLoanTransactionCodes()
    {
        var file = NachaFile.Parse(TestFiles.Read(TestFiles.PpdLedgerLoanCodes));

        var control = file.Control;
        Assert.Equal(1, control.BatchCount);
        Assert.Equal(1, control.BlockCount);
        Assert.Equal(4, control.EntryAddendaCount);
        Assert.Equal(28400017, control.EntryHash);
        Assert.Equal(2987.50m, control.TotalCreditAmount);
        Assert.Equal(2987.50m, control.TotalDebitAmount);
        Assert.Equal(2, file.FillerLineCount);

        var batch = Assert.Single(file.Batches);
        Assert.Equal("PPD", batch.Header.StandardEntryClassCode);
        Assert.Equal("LEDGERADJ", batch.Header.CompanyEntryDescription);

        var details = batch.Entries.Select(e => e.Detail).ToList();
        Assert.Equal(new[] { 42, 47, 52, 55 }, details.Select(d => d.TransactionCode));
        Assert.Equal(new[] { true, false, true, false }, details.Select(d => d.IsCredit));
        Assert.Equal(new[] { false, true, false, true }, details.Select(d => d.IsDebit));
        Assert.Equal(new[] { 2500.00m, 2500.00m, 487.50m, 487.50m }, details.Select(d => d.Amount));
        Assert.Equal("LN-77012-RV", details[3].IdentificationNumber);
    }

    [Fact]
    public void ParsesCcdZeroDollarRemittanceEntriesWithTheirAddenda()
    {
        var file = NachaFile.Parse(TestFiles.Read(TestFiles.CcdZeroDollarRemittance));

        var control = file.Control;
        Assert.Equal(1, control.BatchCount);
        Assert.Equal(4, control.EntryAddendaCount);
        Assert.Equal(37527181, control.EntryHash);
        Assert.Equal(0m, control.TotalCreditAmount);
        Assert.Equal(0m, control.TotalDebitAmount);
        Assert.Equal(2, file.FillerLineCount);

        var batch = Assert.Single(file.Batches);
        Assert.Equal("CCD", batch.Header.StandardEntryClassCode);
        Assert.Equal("REMITTANCE", batch.Header.CompanyEntryDescription);
        Assert.Equal(5, batch.Header.BatchNumber);

        var credit = batch.Entries[0];
        Assert.Equal(24, credit.Detail.TransactionCode);
        Assert.True(credit.Detail.IsCredit);
        Assert.True(TransactionCode.IsZeroDollarRemittance(credit.Detail.TransactionCode));
        Assert.Equal(0m, credit.Detail.Amount);

        var creditAddenda = Assert.IsType<PaymentAddendaRecord>(Assert.Single(credit.Addenda));
        Assert.Equal("INV-60417 CREDIT MEMO APPLIED NO BALANCE DUE", creditAddenda.PaymentRelatedInformation);
        Assert.Equal(1, creditAddenda.EntryDetailSequenceNumber);

        var debit = batch.Entries[1];
        Assert.Equal(29, debit.Detail.TransactionCode);
        Assert.True(debit.Detail.IsDebit);
        Assert.True(TransactionCode.IsZeroDollarRemittance(debit.Detail.TransactionCode));
        Assert.Equal(0m, debit.Detail.Amount);

        var debitAddenda = Assert.IsType<PaymentAddendaRecord>(Assert.Single(debit.Addenda));
        Assert.Equal("INV-60418 ADJUSTMENT ONLY NO FUNDS MOVED", debitAddenda.PaymentRelatedInformation);
        Assert.Equal(2, debitAddenda.EntryDetailSequenceNumber);
    }

    [Fact]
    public void ParsesAFileWhoseLineCountIsAlreadyAMultipleOfTenWithoutFiller()
    {
        var content = TestFiles.Read(TestFiles.PpdCreditsNoFiller);

        var file = NachaFile.Parse(content);

        Assert.Equal(10, TestFiles.Lines(TestFiles.PpdCreditsNoFiller).Length);
        Assert.Equal(0, file.FillerLineCount);

        var control = file.Control;
        Assert.Equal(1, control.BatchCount);
        Assert.Equal(1, control.BlockCount);
        Assert.Equal(6, control.EntryAddendaCount);
        Assert.Equal(66927193, control.EntryHash);
        Assert.Equal(9037.50m, control.TotalCreditAmount);
        Assert.Equal(0m, control.TotalDebitAmount);
        Assert.Equal(content.Split('\n')[9], control.RawLine);

        var batch = Assert.Single(file.Batches);
        Assert.Equal(ServiceClassCode.CreditsOnly, batch.Header.ServiceClassCode);
        Assert.Equal(new[] { 22, 22, 32, 22, 22, 32 }, batch.Entries.Select(e => e.Detail.TransactionCode));
    }

    [Fact]
    public void ParsesASameDayBatchAndTheReservedPayrollAndPurchaseDescriptions()
    {
        var file = NachaFile.Parse(TestFiles.Read(TestFiles.SameDayAch));

        Assert.Equal(new DateTime(2026, 12, 3, 10, 15, 0), file.Header.FileCreationDateTime);

        var control = file.Control;
        Assert.Equal(2, control.BatchCount);
        Assert.Equal(2, control.BlockCount);
        Assert.Equal(5, control.EntryAddendaCount);
        Assert.Equal(61627174, control.EntryHash);
        Assert.Equal(2588.15m, control.TotalCreditAmount);
        Assert.Equal(189.25m, control.TotalDebitAmount);
        Assert.Equal(9, file.FillerLineCount);

        var sameDay = file.Batches[0];
        Assert.Equal("PPD", sameDay.Header.StandardEntryClassCode);
        Assert.Equal(ServiceClassCode.CreditsOnly, sameDay.Header.ServiceClassCode);
        Assert.Equal("PAYROLL", sameDay.Header.CompanyEntryDescription);
        Assert.Equal("SD1300", sameDay.Header.CompanyDescriptiveDate);
        Assert.Equal(file.Header.FileCreationDate, sameDay.Header.EffectiveEntryDate);
        Assert.Equal(new DateTime(2026, 12, 3), sameDay.Header.EffectiveEntryDate);
        Assert.Equal(45427172L, sameDay.Control.EntryHash);
        Assert.Equal(2588.15m, sameDay.Control.TotalCreditAmount);

        var purchase = file.Batches[1];
        Assert.Equal("WEB", purchase.Header.StandardEntryClassCode);
        Assert.Equal(ServiceClassCode.DebitsOnly, purchase.Header.ServiceClassCode);
        Assert.Equal("PURCHASE", purchase.Header.CompanyEntryDescription);
        Assert.Equal(string.Empty, purchase.Header.CompanyDescriptiveDate);
        Assert.Equal(new DateTime(2026, 12, 4), purchase.Header.EffectiveEntryDate);
        Assert.Equal(16200002L, purchase.Control.EntryHash);
        Assert.Equal(189.25m, purchase.Control.TotalDebitAmount);
        Assert.Equal(new[] { "S", "S" }, purchase.Entries.Select(e => e.Detail.DiscretionaryData));
    }

    [Fact]
    public void ParsesReturnsWithAndWithoutADateOfDeath()
    {
        var file = NachaFile.Parse(TestFiles.Read(TestFiles.ReturnDatesOfDeath));

        var control = file.Control;
        Assert.Equal(1, control.BatchCount);
        Assert.Equal(6, control.EntryAddendaCount);
        Assert.Equal(12700046, control.EntryHash);
        Assert.Equal(2047.50m, control.TotalDebitAmount);
        Assert.Equal(315.75m, control.TotalCreditAmount);
        Assert.Equal(0, file.FillerLineCount);

        var batch = Assert.Single(file.Batches);
        Assert.Equal("PPD", batch.Header.StandardEntryClassCode);
        Assert.Equal("RETURN", batch.Header.CompanyEntryDescription);
        Assert.Equal(new[] { 26, 36, 21 }, batch.Entries.Select(e => e.Detail.TransactionCode));
        Assert.Equal(new[] { 842.00m, 1205.50m, 315.75m }, batch.Entries.Select(e => e.Detail.Amount));

        var deceasedPayee = Assert.IsType<ReturnAddendaRecord>(Assert.Single(batch.Entries[0].Addenda));
        Assert.Equal("R14", deceasedPayee.ReturnReasonCode);
        Assert.Equal("053000190001207", deceasedPayee.OriginalEntryTraceNumber);
        Assert.Equal(new DateTime(2026, 11, 20), deceasedPayee.DateOfDeath);
        Assert.Equal("07100001", deceasedPayee.OriginalReceivingDfiIdentification);
        Assert.Equal("REPRESENTATIVE PAYEE DECEASED", deceasedPayee.AddendaInformation);
        Assert.Equal(batch.Entries[0].Detail.TraceNumber, deceasedPayee.TraceNumber);

        var deceasedHolder = Assert.IsType<ReturnAddendaRecord>(Assert.Single(batch.Entries[1].Addenda));
        Assert.Equal("R15", deceasedHolder.ReturnReasonCode);
        Assert.Equal("021000080001544", deceasedHolder.OriginalEntryTraceNumber);
        Assert.Equal(new DateTime(2026, 11, 25), deceasedHolder.DateOfDeath);
        Assert.Equal("BENEFICIARY OR ACCOUNT HOLDER DECEASED", deceasedHolder.AddendaInformation);

        var insufficientFunds = Assert.IsType<ReturnAddendaRecord>(Assert.Single(batch.Entries[2].Addenda));
        Assert.Equal("R01", insufficientFunds.ReturnReasonCode);
        Assert.Equal("053000190001208", insufficientFunds.OriginalEntryTraceNumber);
        Assert.Null(insufficientFunds.DateOfDeath);
        Assert.Equal("INSUFFICIENT FUNDS", insufficientFunds.AddendaInformation);
    }

    [Fact]
    public void ParsesNotificationsOfChangeWithTheirCorrectedData()
    {
        var file = NachaFile.Parse(TestFiles.Read(TestFiles.NocChangeCodes));

        var control = file.Control;
        Assert.Equal(1, control.BatchCount);
        Assert.Equal(6, control.EntryAddendaCount);
        Assert.Equal(17300014, control.EntryHash);
        Assert.Equal(0m, control.TotalCreditAmount);
        Assert.Equal(0m, control.TotalDebitAmount);
        Assert.Equal(0, file.FillerLineCount);

        var batch = Assert.Single(file.Batches);
        Assert.Equal("COR", batch.Header.StandardEntryClassCode);
        Assert.Equal("NOC", batch.Header.CompanyEntryDescription);
        Assert.All(batch.Entries, e => Assert.Equal(0m, e.Detail.Amount));

        var notices = batch.Entries
            .Select(e => Assert.IsType<NotificationOfChangeAddendaRecord>(Assert.Single(e.Addenda)))
            .ToList();
        Assert.Equal(new[] { "C02", "C03", "C05" }, notices.Select(n => n.ChangeCode));
        Assert.Equal(new[] { "061000050003301", "091000010004410", "021000080005522" }, notices.Select(n => n.OriginalEntryTraceNumber));
        Assert.All(notices, n => Assert.Equal("32227162", n.OriginalReceivingDfiIdentification));
        Assert.Equal(new[] { "071000013", "071000013   0044556677", "32" }, notices.Select(n => n.CorrectedData));
        Assert.Equal(batch.Entries.Select(e => e.Detail.TraceNumber), notices.Select(n => n.TraceNumber));
    }

    [Fact]
    public void ParsesALargeFileWhoseHashAndTotalsExceedTheirFieldWidths()
    {
        var file = NachaFile.Parse(TestFiles.Read(TestFiles.LargeFile));

        Assert.Equal(new DateTime(2026, 11, 30, 23, 59, 0), file.Header.FileCreationDateTime);

        var control = file.Control;
        Assert.Equal(5, control.BatchCount);
        Assert.Equal(74, control.BlockCount);
        Assert.Equal(719, control.EntryAddendaCount);
        Assert.Equal(973156981, control.EntryHash);
        Assert.Equal(1200729748.08m, control.TotalDebitAmount);
        Assert.Equal(1403249.00m, control.TotalCreditAmount);
        Assert.Equal(9, file.FillerLineCount);
        Assert.Equal(740, TestFiles.Lines(TestFiles.LargeFile).Length);

        Assert.Equal(5, file.Batches.Count);
        Assert.Equal(new[] { "PPD", "CCD", "PPD", "CCD", "TEL" }, file.Batches.Select(b => b.Header.StandardEntryClassCode));
        Assert.Equal(new[] { 330, 14, 310, 20, 25 }, file.Batches.Select(b => b.Entries.Count));
        Assert.Equal(new[] { 330, 14, 310, 40, 25 }, file.Batches.Select(b => b.Control.EntryAddendaCount));
        Assert.Equal(new[] { 1, 2, 3, 4, 5 }, file.Batches.Select(b => b.Header.BatchNumber));
        Assert.Equal(20, file.Batches[3].Entries.Count(e => e.Addenda.Count == 1));
    }

    [Fact]
    public void KeepsOnlyTheLowTenDigitsOfTheEntryHashInBatchesAndTheFile()
    {
        var file = NachaFile.Parse(TestFiles.Read(TestFiles.LargeFile));

        var batchSum = file.Batches[0].Entries.Sum(e => long.Parse(e.Detail.ReceivingDfiIdentification));
        Assert.True(batchSum > 10_000_000_000);
        Assert.Equal(batchSum % 10_000_000_000, file.Batches[0].Control.EntryHash);
        Assert.Equal(634963460L, file.Batches[0].Control.EntryHash);

        var fileSum = file.Batches.SelectMany(b => b.Entries).Sum(e => long.Parse(e.Detail.ReceivingDfiIdentification));
        Assert.True(fileSum > 10_000_000_000);
        Assert.Equal(20973156981L, fileSum);
        Assert.Equal(fileSum % 10_000_000_000, file.Control.EntryHash);

        var sumOfBatchHashes = file.Batches.Sum(b => b.Control.EntryHash);
        Assert.True(sumOfBatchHashes >= 10_000_000_000);
        Assert.Equal(10973156981L, sumOfBatchHashes);
        Assert.Equal(sumOfBatchHashes % 10_000_000_000, file.Control.EntryHash);
        Assert.Equal(973156981L, file.Control.EntryHash);
    }

    [Fact]
    public void ParsesTheMaximumEntryAmountAndTwelveDigitTotals()
    {
        var file = NachaFile.Parse(TestFiles.Read(TestFiles.LargeFile));

        var debits = file.Batches[1];
        var maximum = debits.Entries.Where(e => e.Detail.Amount == 99999999.99m).ToList();
        Assert.Equal(12, maximum.Count);
        Assert.Equal(new[] { 16250.00m, 17500.00m }, debits.Entries.Select(e => e.Detail.Amount).Where(a => a != 99999999.99m));

        Assert.Equal(1200033749.88m, debits.Control.TotalDebitAmount);
        Assert.Equal("120003374988", debits.Control.RawLine!.Substring(20, 12));
        Assert.Equal("120072974808", file.Control.RawLine!.Substring(31, 12));
        Assert.Equal("000140324900", file.Control.RawLine!.Substring(43, 12));
    }

    [Fact]
    public void ThrowsOnATruncatedFile()
    {
        var ex = Assert.Throws<NachaParseException>(() => NachaFile.Parse(TestFiles.Read(TestFiles.Truncated)));

        Assert.Equal(6, ex.LineNumber);
        Assert.Contains("Line 6", ex.Message);
        Assert.Contains("found 47", ex.Message);
    }

    [Fact]
    public void ParsesFromATextReader()
    {
        using var reader = new StringReader(TestFiles.Read(TestFiles.PpdCredits));

        var file = NachaFile.Parse(reader);

        Assert.Equal(43427171, file.Control.EntryHash);
    }

    [Fact]
    public void SetsTheSourceLineAndNumberOnEveryRecord()
    {
        var file = NachaFile.Parse(TestFiles.Read(TestFiles.CcdDebitsLegacyHeader));
        var lines = TestFiles.RecordLines(TestFiles.CcdDebitsLegacyHeader);

        Assert.Equal(lines, TestFiles.RawLines(file));
        Assert.Equal(1, file.Header.LineNumber);
        Assert.Equal(2, file.Batches[0].Header.LineNumber);
        Assert.Equal(3, file.Batches[0].Entries[0].Detail.LineNumber);
        Assert.Equal(8, file.Control.LineNumber);
    }

    [Fact]
    public void ThrowsOnNullContent()
    {
        Assert.Throws<ArgumentNullException>(() => NachaFile.Parse((string)null!));
        Assert.Throws<ArgumentNullException>(() => NachaFile.Parse((TextReader)null!));
    }
}
