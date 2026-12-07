[![NuGet](https://img.shields.io/nuget/v/Wrak.Nacha.svg)](https://www.nuget.org/packages/Wrak.Nacha) [![NuGet](https://img.shields.io/nuget/dt/Wrak.Nacha.svg)](https://www.nuget.org/packages/Wrak.Nacha)
[![Build](https://github.com/wrakocy/Nacha/actions/workflows/build.yml/badge.svg)](https://github.com/wrakocy/Nacha/actions/workflows/build.yml)
[![Publish to NuGet](https://github.com/wrakocy/Nacha/actions/workflows/publish.yml/badge.svg)](https://github.com/wrakocy/Nacha/actions/workflows/publish.yml)

# Wrak.Nacha

A zero-dependency .NET library that parses [NACHA](https://www.nacha.org/) (ACH) flat files into an immutable object model, writes them back out, and optionally checks them against Nacha's business rules.

- Targets `netstandard2.0`: .NET Framework 4.6.1+ and every .NET Core / .NET 5+ runtime.
- No package dependencies.
- Reads and writes every record type (file header, batch header, entry detail, addenda 05 / 98 / 99, batch control, file control). IAT is not supported.

> **Developed with AI tools, reviewed by people.** This library is written with the help of an AI coding assistant (Claude Code). The maintainer reviews every change before it is committed and approves every release, and each change also gets an automated code review and security review. The test suite and the review rules are in the repository.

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
    Console.WriteLine(ex.Message);    // Line 6: Expected 94 characters but found 47.
    Console.WriteLine(ex.LineNumber); // 6
}
```

3. Optionally validate it

```csharp
using Wrak.Nacha.Validation;

IReadOnlyList<NachaValidationError> errors = new NachaFileValidator().Validate(file);

foreach (NachaValidationError error in errors)
{
    Console.WriteLine(error);   // Line 3: Routing number 112233445 has an invalid check digit. (InvalidRoutingNumber)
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

Values are typed: text is trimmed (empty fields are `""`, never `null`), amounts are `decimal` dollars, counts are `int`, entry hashes are `long`, `YYMMDD` dates are `DateTime` (year = 2000 + YY), and an optional date or time that is blank is `null`. A 9-digit Immediate Origin such as `" 111000025"` comes back as `111000025`; a 10-digit company ID is kept whole.

## Supported

- **SEC codes:** PPD, CCD, WEB, TEL, CTX (its own entry layout, including the declared addenda count), COR, and the other codes that share the common entry layout (ARC, BOC, POP, RCK, TRC, XCK, CIE, POS, SHR, MTE).
- **Addenda types:** 05 (payment related), 98 (notification of change), 99 (return).
- **Not supported:** IAT batches and addenda 10-18, and ADV batches (service class 280). The reader throws `NachaParseException` rather than mis-parse them.

# Specification sources

The authoritative specification is the *Nacha Operating Rules & Guidelines* (Appendix Three, file format). The free [Nacha ACH Developer Guide](https://achdevguide.nacha.org/ach-file-details) describes the same layouts.

# Building a file

`NachaFileBuilder` assembles a file from the values you supply and works out the rest:

```csharp
using Wrak.Nacha.Building;
using Wrak.Nacha.Records;
using Wrak.Nacha.Validation;

var builder = new NachaFileBuilder("322271627", "CASCADE TRUST CO", "061000052", "PINEWOOD DENTAL", new DateTime(2026, 12, 3, 14, 32, 0));

var batch = builder.AddBatch(ServiceClassCode.CreditsOnly, "PPD", "PINEWOOD DENTAL", "1840276395", "PAYROLL", new DateTime(2026, 12, 4), "06100005");
batch.AddEntry(22, "322271627", "3310045512", 1250.00m, "MARISOL T DUARTE", "STAFF-07");
batch.AddEntry(32, "091000019", "3310045598", 987.65m, "GRAHAM E OYELARAN", "STAFF-12").AddPaymentAddenda("BONUS");

NachaFile file = builder.Build();                                  // repeatable; the builder is not changed
IReadOnlyList<NachaValidationError> errors = new NachaFileValidator().Validate(file);
string text = file.ToNachaString();
```

`Build()` numbers the batches 1, 2, ...; makes each trace number the batch's ODFI plus a 7-digit sequence that runs through the whole file; sets the addenda indicators, addenda sequence numbers and (for CTX) the number of addenda records; fills in the header constants (priority 01, record size 94, blocking factor 10, format code 1); and computes every control record. The file creation date and time (to the minute) come from the `DateTime` you pass in, because the library never reads the clock.

The builder does **not** check formats or business rules, and it does not recompute check digits: a routing number is split into its 8-digit DFI identification and check digit exactly as given, so a typo is caught by the validator instead of being silently fixed. Format is checked when you write. It builds payment addenda (type 05) only; use the record constructors for 98 and 99. It throws `ArgumentException` if a routing number is not 9 characters, or if the file has more than 9,999,999 entries.

# Writing

```csharp
using Wrak.Nacha.Writing;

string text = file.ToNachaString();                       // CRLF line endings, padded to a block of 10 lines
file.WriteTo(textWriter);                                 // or WriteTo(stream): ASCII bytes, no BOM, the stream stays open
string lf = file.ToNachaString(new NachaWriterOptions { LineEnding = NachaLineEnding.Lf, PadToBlock = false });
```

`NachaWriterOptions.LineEnding` is `CrLf` (the default), `Lf` or `None` (the records run together as one stream of 94-character records). `PadToBlock` (default `true`) adds filler lines of 94 nines until the line count is a multiple of 10. `NachaFileWriter` does the same work for code that prefers an object.

The writer checks **format only**, the same way `Parse` does. It writes the control records exactly as your model holds them, so a file whose totals are wrong is written wrong; it never changes a value. To get correct controls, ask for them:

```csharp
NachaFile ready = file.WithComputedControls();            // a copy with recomputed batch and file control records
string text = ready.ToNachaString();
```

`WithComputedControls` recomputes each batch control's entry/addenda count, entry hash and debit and credit totals, and the file control's batch count, entry/addenda count, entry hash, totals and block count. The batch control's service class code, company ID, ODFI and batch number are copied from its batch header, and its message authentication code is kept. Nothing else changes: batch numbers, trace numbers and addenda indicators are yours to set. `NachaFileValidator` then has nothing to report about the controls.

A value the format cannot hold throws `NachaWriteException` (a `NachaException`) naming the output line, record type, field and 1-based position, and never the value. Nothing is truncated or cleaned up:

- text must be printable ASCII (0x20-0x7E) and fit its field, so a CR, LF or tab can never inject a record;
- DFI identifications, trace numbers and similar digit strings must be exactly as long as the field and all digits;
- numbers must be 0 or more and fit the field, amounts must also be whole cents, dates must fall in 2000-2099 and have no time of day, and times must be whole minutes;
- IAT, service class 280 and addenda other than 05 / 98 / 99 are not supported, as when reading; a CTX entry needs its number of addenda records and every other entry must not have one.

The writer formats every line before it writes anything, so a failure leaves no partial output. It writes from the typed values and ignores `RawLine`, `LineNumber` and `FillerLineCount`: a parsed file is normalized, not preserved. Any file that `Parse` accepts and that is already in canonical form (one record per line, a multiple of 10 lines, nothing but filler after the file control) comes back byte for byte with `LineEnding.Lf`, with these exceptions: the writer is stricter than the reader about the Format Code and the Originator Status Code (they must be digits) and about text outside printable ASCII, so a file that has such a value throws `NachaWriteException` when written; text fields are trimmed when read, so a value with leading spaces comes back left-justified; reserved fields are written blank whatever the file held; and a 9-character Immediate Destination or Immediate Origin is written right-justified behind a space.

# Locating records

Every parsed record keeps its 1-based `LineNumber` and its `RawLine`, and the validator and the parser report errors by line number, so you can map any error back to the text. A record built in code has `null` for both; `NachaWriteException.LineNumber` is the line the record would take in the output.

# Not yet included

A writer for IAT, ADV batches or addenda 10-18. The library is laid out so these can be added without breaking the public API: field positions live in one place (`Layouts`), records hold typed values rather than padded text, and `Parsing` and `Writing` depend on the model, never the other way round.
