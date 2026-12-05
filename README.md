[![NuGet](https://img.shields.io/nuget/v/Wrak.Nacha.svg)](https://www.nuget.org/packages/Wrak.Nacha) [![NuGet](https://img.shields.io/nuget/dt/Wrak.Nacha.svg)](https://www.nuget.org/packages/Wrak.Nacha)
[![Build](https://github.com/wrakocy/Nacha/actions/workflows/build.yml/badge.svg)](https://github.com/wrakocy/Nacha/actions/workflows/build.yml)
[![Publish to NuGet](https://github.com/wrakocy/Nacha/actions/workflows/publish.yml/badge.svg)](https://github.com/wrakocy/Nacha/actions/workflows/publish.yml)

# Wrak.Nacha

A zero-dependency .NET library that parses [NACHA](https://www.nacha.org/) (ACH) flat files into an immutable object model, and optionally checks them against Nacha's business rules.

- Targets `netstandard2.0`: .NET Framework 4.6.1+ and every .NET Core / .NET 5+ runtime.
- No package dependencies.
- Reads every record type (file header, batch header, entry detail, addenda 05 / 98 / 99, batch control, file control). IAT is not supported.

# Getting Started

1. Install the NuGet package

```
PM> Install-Package Wrak.Nacha
```

2. Parse a file

```csharp
using Wrak.Nacha;
using Wrak.Nacha.Parsing;

NachaFile file = NachaFile.Parse(File.ReadAllText("payroll.ach"));   // or NachaFile.Parse(TextReader)

Console.WriteLine(file.Header.ImmediateOriginName);        // "ACME COMPANY"
Console.WriteLine(file.Header.FileCreationDateTime);       // 12/1/2026 8:30:00 AM
Console.WriteLine(file.Control.TotalCreditAmount);         // 4250.50

foreach (Batch batch in file.Batches)
foreach (Entry entry in batch.Entries)
{
    Console.WriteLine($"{entry.Detail.ReceiverName}: {entry.Detail.Amount:C} to {entry.Detail.RoutingNumber}");
}
```

`Parse` throws `NachaParseException` (a `NachaException`) for text that is not a well-formed NACHA file. The exception names the line, record type, field and 1-based position:

```csharp
try
{
    var file = NachaFile.Parse(text);
}
catch (NachaParseException ex)
{
    Console.WriteLine(ex.Message);    // Line 6: Expected 94 characters but found 52.
    Console.WriteLine(ex.LineNumber); // 6
}
```

3. Optionally validate it

```csharp
using Wrak.Nacha.Validation;

IReadOnlyList<NachaValidationError> errors = new NachaFileValidator().Validate(file);

foreach (NachaValidationError error in errors)
{
    Console.WriteLine(error);   // Line 6: Routing number 221002024 has an invalid check digit. (InvalidRoutingNumber)
}
```

# Strict on format, opt-in on rules

`NachaFile.Parse` checks only **format**: every line is 94 characters, numeric and date fields hold digits, and the records come in the right order (`1`, then batches of `5` / `6` / `7` / `8`, then `9`, then only filler). It does **not** check check digits, hashes, totals or counts. Real files often break those rules (test routing numbers, an all-zero ODFI, a filled-in settlement date), and a reader that rejects them is not much use for reading.

`NachaFileValidator` is where the business rules live, and you opt in to it:

- the routing-number check digit of every entry;
- batch control against its batch: entry/addenda count, entry hash, debit and credit totals, and service class code, company ID, ODFI and batch number against the batch header;
- file control against the file: batch count, entry/addenda count, entry hash, totals and block count;
- ascending batch numbers and ascending trace numbers within a batch;
- addenda: the indicator agrees with the addenda present, the sequence/trace numbers tie each addenda to its entry, and the per-entry limit for the SEC code (PPD/CCD/WEB 1, TEL 0, CTX the declared count);
- service class 220 holds only credits, 225 only debits;
- every character is printable ASCII (0x20-0x7E).

It returns **every** problem rather than stopping at the first, and works on the model alone, so it also validates a file you built in code.

# Reading options

```csharp
var file = NachaFile.Parse(text, new NachaReaderOptions { AllowShortRecords = true });
```

`AllowShortRecords` right-pads a short line with spaces before it is parsed (some tools trim trailing blanks). A line longer than 94 characters is always an error.

The reader accepts `\r\n`, `\n` and `\r` line endings, an optional trailing line break, and text with no line breaks at all if its length is a multiple of 94. Filler lines (94 nines) after the file control are counted in `NachaFile.FillerLineCount`.

# The model

Records are immutable and have public constructors, so you can also build a file in code. Every record has an optional `RawLine` and `LineNumber` (set when parsed, `null` when built in code).

| Type | Contents |
|---|---|
| `NachaFile` | `Header`, `Batches`, `Control`, `FillerLineCount` |
| `Batch` | `Header`, `Entries`, `Control` |
| `Entry` | `Detail`, `Addenda` |
| `FileHeaderRecord`, `BatchHeaderRecord`, `EntryDetailRecord`, `BatchControlRecord`, `FileControlRecord` | one property per field |
| `PaymentAddendaRecord` (05), `NotificationOfChangeAddendaRecord` (98), `ReturnAddendaRecord` (99) | derive from `AddendaRecord` |

Values are typed: text is trimmed (empty fields are `""`, never `null`), amounts are `decimal` dollars, counts are `int`, entry hashes are `long`, `YYMMDD` dates are `DateTime` (year = 2000 + YY), and an optional date or time that is blank is `null`. A 9-digit Immediate Origin such as `" 065503681"` comes back as `065503681`; a 10-digit company ID is kept whole.

## Supported

- **SEC codes:** PPD, CCD, WEB, TEL, CTX (its own entry layout, including the declared addenda count), COR, and the other codes that share the common entry layout (ARC, BOC, POP, RCK, TRC, XCK, CIE, POS, SHR, MTE).
- **Addenda types:** 05 (payment related), 98 (notification of change), 99 (return).
- **Not supported:** IAT batches and addenda 10-18, and ADV batches (service class 280). The reader throws `NachaParseException` rather than mis-parse them.

# Specification sources

The authoritative specification is the *Nacha Operating Rules & Guidelines* (Appendix Three, file format). The free [Nacha ACH Developer Guide](https://achdevguide.nacha.org/ach-file-details) describes the same layouts.

# Not yet included

There is no writer in this version. The library is laid out so one can be added without breaking the public API: field positions live in one place (`Layouts`), records hold typed values rather than padded text, and `Parsing` depends on the model, never the other way round.
