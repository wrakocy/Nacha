# Writing and building

## Writing a file

```csharp
using Wrak.Nacha.Writing;

string text = file.ToNachaString();                       // CRLF line endings, padded to a block of 10 lines
file.WriteTo(textWriter);                                 // or WriteTo(stream): ASCII bytes, no BOM, the stream stays open
string lf = file.ToNachaString(new NachaWriterOptions { LineEnding = NachaLineEnding.Lf, PadToBlock = false });
```

`NachaWriterOptions.LineEnding` is `CrLf` (the default), `Lf` or `None` (records run together as one stream of 94-character records). `PadToBlock` (default `true`) adds filler lines of 94 nines until the line count is a multiple of 10. `NachaFileWriter` does the same work for code that prefers an object.

### Format only, like the parser

The writer checks **format only**. It writes control records exactly as your model holds them, so a file with wrong totals is written wrong; it never changes a value. To get correct controls, ask for them:

```csharp
NachaFile ready = file.WithComputedControls();            // a copy with recomputed batch and file control records
string text = ready.ToNachaString();
```

`WithComputedControls` recomputes each batch control's entry/addenda count, entry hash and debit and credit totals, and the file control's batch count, entry/addenda count, entry hash, totals and block count. The batch control's service class code, company ID, ODFI and batch number are copied from its batch header, and its message authentication code is kept. The new control records have no `RawLine` or `LineNumber`, and `FillerLineCount` becomes `null`. Nothing else changes: batch numbers, trace numbers and addenda indicators are yours to set.

### Write errors

A value the format can't hold throws `NachaWriteException` (a `NachaException`). It names the output line, record type, field and 1-based position, never the value. Nothing is truncated or cleaned up:

- Text must be printable ASCII (0x20-0x7E) and fit its field, so a CR, LF or tab can never inject a record.
- DFI identifications, trace numbers and similar digit strings must be all digits and exactly as long as the field.
- Numbers must be 0 or more and fit the field. Amounts must be whole cents, dates must fall in 2000-2099 with no time of day, and times must be whole minutes.
- IAT, service class 280 and addenda other than 05 / 98 / 99 are not supported, as when reading. A CTX entry needs its number of addenda records; every other entry must not have one.

The writer formats every line before writing anything, so a failure leaves no partial output.

### Round trips

The writer works from the typed values and ignores `RawLine`, `LineNumber` and `FillerLineCount`: a parsed file is normalized, not preserved. A file that `Parse` accepts and that is already in canonical form (one record per line, only the filler lines needed to reach the next multiple of 10 after the file control, and a line ending after the last line) comes back byte for byte with `NachaLineEnding.Lf`, except:

- The writer is stricter than the reader about the Format Code and Originator Status Code (they must be digits) and about text outside printable ASCII. Such a file throws `NachaWriteException`.
- Text fields are trimmed when read, so a value with leading spaces comes back left-justified.
- Reserved fields are written blank, whatever the file held.
- A 9-character Immediate Destination or Immediate Origin is written right-justified behind a space.

## Building a file

`NachaFileBuilder` assembles a file from the values you supply and works out the rest:

```csharp
using Wrak.Nacha.Building;
using Wrak.Nacha.Records;

var builder = new NachaFileBuilder("322271627", "CASCADE TRUST CO", "061000052", "PINEWOOD DENTAL", new DateTime(2026, 12, 3, 14, 32, 0));

var batch = builder.AddBatch(ServiceClassCode.CreditsOnly, "PPD", "PINEWOOD DENTAL", "1840276395", "PAYROLL", new DateTime(2026, 12, 4), "06100005");
batch.AddEntry(22, "322271627", "3310045512", 1250.00m, "MARISOL T DUARTE", "STAFF-07");
batch.AddEntry(32, "091000019", "3310045598", 987.65m, "GRAHAM E OYELARAN", "STAFF-12").AddPaymentAddenda("BONUS");

NachaFile file = builder.Build();                         // repeatable; the builder is not changed
```

`Build()`:

- numbers the batches 1, 2, ...;
- makes each trace number the batch's ODFI plus a 7-digit sequence that runs through the whole file;
- sets the addenda indicators, addenda sequence numbers and (for CTX) the number of addenda records;
- fills in the header constants (priority 01, record size 94, blocking factor 10, format code 1);
- computes every control record.

The file creation date and time (to the minute) come from the `DateTime` you pass in, because the library never reads the clock.

### What the builder doesn't do

- It doesn't check formats or business rules. The writer checks format and the [validator](validation.md) checks the rules.
- It doesn't recompute check digits. A routing number is split into its 8-digit DFI identification and check digit exactly as given, so a typo shows up in validation instead of being silently fixed.
- It builds payment addenda (05) only. Use the record constructors for 98 and 99.
- `AddEntry` throws `ArgumentException` if a routing number isn't 9 characters. `Build()` throws it if the file has more than 9,999,999 entries.

## Not yet included

Reading and writing IAT, ADV batches and addenda 10-18. The layout leaves room for them without breaking the public API: field positions live in one place (`Layouts`), records hold typed values rather than padded text, and `Parsing` and `Writing` depend on the model, never the other way round.
