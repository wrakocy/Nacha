[![NuGet](https://img.shields.io/nuget/v/Wrak.Nacha.svg)](https://www.nuget.org/packages/Wrak.Nacha) [![NuGet](https://img.shields.io/nuget/dt/Wrak.Nacha.svg)](https://www.nuget.org/packages/Wrak.Nacha)
[![Build](https://github.com/wrakocy/Nacha/actions/workflows/build.yml/badge.svg)](https://github.com/wrakocy/Nacha/actions/workflows/build.yml)
[![Publish to NuGet](https://github.com/wrakocy/Nacha/actions/workflows/publish.yml/badge.svg)](https://github.com/wrakocy/Nacha/actions/workflows/publish.yml)

# Wrak.Nacha

A zero-dependency .NET library for parsing, writing, and validating Nacha (ACH) files, built around a strongly typed, immutable object model with optional business rule validation.

- Targets `netstandard2.0`: .NET Framework 4.6.1+ and every .NET Core / .NET 5+ runtime.
- No package dependencies.
- Reads and writes every record type (file header, batch header, entry detail, addenda 05 / 98 / 99, batch control, file control). IAT is not supported.

> **Developed with AI tools, reviewed by people.** This library is written with the help of an AI coding assistant (Claude Code). The maintainer reviews every change before it is committed and approves every release, and each change also gets an automated code review and security review. The test suite and the review rules are in the repository.

```
dotnet add package Wrak.Nacha
```

## Read a file

```csharp
using Wrak.Nacha;

NachaFile file = NachaFile.Parse(File.ReadAllText("payroll.ach"));

Console.WriteLine(file.Header.ImmediateOriginName);    // "ACME COMPANY"
Console.WriteLine(file.Control.TotalCreditAmount);     // 4250.5

foreach (Batch batch in file.Batches)
foreach (Entry entry in batch.Entries)
{
    Console.WriteLine($"{entry.Detail.ReceiverName}: {entry.Detail.Amount:C}");
}
```

The model is immutable: `NachaFile` → `Batch` → `Entry`. Parsing checks format only. A malformed file throws `NachaParseException` with the line (when there is one) and, where known, the field and position. Bad check digits and wrong totals still parse, because real files have them.

[More on reading](https://github.com/wrakocy/Nacha/blob/main/.docs/reading.md)

## Validate it

Business rules are opt-in. You get back every problem, not just the first.

```csharp
using Wrak.Nacha.Validation;

foreach (NachaValidationError error in new NachaFileValidator().Validate(file))
{
    Console.WriteLine(error);   // Line 3: Routing number 112233445 has an invalid check digit. (InvalidRoutingNumber)
}
```

[What gets checked](https://github.com/wrakocy/Nacha/blob/main/.docs/validation.md)

## Write a file

```csharp
using Wrak.Nacha;

string text = file.ToNachaString();
file.WriteTo(stream);
```

The writer checks format and writes your control records as they are. If you've changed the entries, call `file.WithComputedControls()` first to recompute the totals and counts.

## Build a file from scratch

```csharp
using Wrak.Nacha;
using Wrak.Nacha.Building;
using Wrak.Nacha.Records;

NachaFile file = new NachaFileBuilder(
        immediateDestination: "322271627",
        immediateDestinationName: "CASCADE TRUST CO",
        immediateOrigin: "061000052",
        immediateOriginName: "PINEWOOD DENTAL",
        fileCreation: new DateTime(2026, 12, 3, 14, 32, 0))
    .WithOriginatingDfiIdentification("06100005")
    .WithBatch(
        standardEntryClassCode: StandardEntryClass.Ppd,
        companyName: "PINEWOOD DENTAL",
        companyIdentification: "1840276395",
        companyEntryDescription: "PAYROLL",
        effectiveEntryDate: new DateTime(2026, 12, 4),
        configure: batch => batch
            .WithServiceClassCode(ServiceClassCode.CreditsOnly)
            .WithEntry(
                transactionCode: TransactionCode.CheckingCredit,
                routingNumber: "322271627",
                dfiAccountNumber: "3310045512",
                amount: 1250.00m,
                receiverName: "MARISOL T DUARTE",
                identificationNumber: "STAFF-07")
            .WithEntry(
                transactionCode: TransactionCode.SavingsCredit,
                routingNumber: "091000019",
                dfiAccountNumber: "3310045598",
                amount: 987.65m,
                receiverName: "GRAHAM E OYELARAN",
                identificationNumber: "STAFF-12",
                configure: entry => entry.AddPaymentAddenda("BONUS")))
    .Build();

string text = file.ToNachaString();
```

The builder numbers batches, sets trace numbers and addenda indicators, and computes the control records. It works out the service class code from the entries unless you state it. Stating it, as above, is what lets the validator flag a stray debit.

[More on writing and building](https://github.com/wrakocy/Nacha/blob/main/.docs/writing.md)

## Good to know

- Supported: PPD, CCD, WEB, TEL, CTX, COR and the other common SEC codes, with addenda 05, 98 and 99. IAT, ADV and addenda 10-18 are not.
- Coming from ChoETL.NACHA? See [migrating from ChoETL.NACHA](https://github.com/wrakocy/Nacha/blob/main/.docs/migrating-from-choetl.md).
- Performance numbers are in [.docs/benchmarks.md](https://github.com/wrakocy/Nacha/blob/main/.docs/benchmarks.md).
