# Reading

```csharp
using Wrak.Nacha;

NachaFile file = NachaFile.Parse(text);                    // or NachaFile.Parse(TextReader)
```

## What the parser checks

`Parse` checks **format only**: every line is 94 characters, numeric and date fields hold digits, and records come in the right order (`1`, then batches of `5` / `6` / `7` / `8`, then `9`, then only filler).

It does not check check digits, hashes, totals or counts. Real files often break those rules (test routing numbers, an all-zero ODFI, a filled-in settlement date), and a reader that rejects them isn't much use. Use the [validator](validation.md) when you want the rules enforced.

## Errors

A malformed file throws `NachaParseException` (a `NachaException`). It names the line (when there is one) and, where known, the record type, field and 1-based position.

```csharp
using Wrak.Nacha;
using Wrak.Nacha.Parsing;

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

## Options

```csharp
using Wrak.Nacha.Parsing;

var file = NachaFile.Parse(text, new NachaReaderOptions { AllowShortRecords = true });
```

`AllowShortRecords` right-pads a short line with spaces before parsing, for tools that trim trailing blanks. A line longer than 94 characters is always an error.

The reader accepts `\r\n`, `\n` and `\r` line endings, an optional trailing line break, and text with no line breaks at all if its length is a multiple of 94. Filler lines (94 nines) after the file control are counted in `NachaFile.FillerLineCount`.

## The model

Records are immutable and have public constructors, so you can build a file in code too. Every record has an optional `RawLine` and `LineNumber`: set when parsed, `null` when built in code. Use them to map a parse or validation error back to the text.

| Type | Contents |
|---|---|
| `NachaFile` | `Header`, `Batches`, `Control`, `FillerLineCount` |
| `Batch` | `Header`, `Entries`, `Control` |
| `Entry` | `Detail`, `Addenda` |
| `FileHeaderRecord`, `BatchHeaderRecord`, `EntryDetailRecord`, `BatchControlRecord`, `FileControlRecord` | one property per field |
| `PaymentAddendaRecord` (05), `NotificationOfChangeAddendaRecord` (98), `ReturnAddendaRecord` (99) | derive from `AddendaRecord` |

Values are typed:

- Text is trimmed. Empty fields are `""`, never `null`.
- Amounts are `decimal` dollars, counts are `int`, entry hashes are `long`.
- `YYMMDD` dates are `DateTime` (year = 2000 + YY). A blank optional date or time is `null`.
- A 9-digit Immediate Origin such as `" 111000025"` comes back as `111000025`. A 10-digit company ID is kept whole.

## Supported

- **SEC codes:** PPD, CCD, WEB, TEL, CTX (its own entry layout, including the declared addenda count), COR, and the other codes that share the common entry layout (ARC, BOC, POP, RCK, TRC, XCK, CIE, POS, SHR, MTE).
- **Addenda:** 05 (payment related), 98 (notification of change), 99 (return).
- **Not supported:** IAT batches, addenda 10-18, and ADV batches (service class 280). The reader throws `NachaParseException` rather than mis-parse them.

## Specification

The authoritative source is the *Nacha Operating Rules & Guidelines* (Appendix Three, file format). The free [Nacha ACH Developer Guide](https://achdevguide.nacha.org/ach-file-details) describes the same layouts.
