# Migrating from ChoETL.NACHA

If you read NACHA files with ChoETL.NACHA and want to move to Wrak.Nacha, this page covers what changes.

## Why people move

- **No dependency tree.** ChoETL.NACHA depends on ChoETL, which, depending on the version and target framework, can pull in `System.Data.SqlClient`. Older versions of that package carry advisories (for example [CVE-2024-0056](https://github.com/advisories/GHSA-98g6-xh36-x2p7)), so NuGet audit can raise NU1902 / NU1903 warnings (when it includes transitive packages) in projects that only wanted to read a flat file. Wrak.Nacha has no package dependencies at all.
- **A typed, immutable model.** Amounts are `decimal`, counts are `int`, dates are `DateTime`, and nothing changes after parsing.
- **Precise errors.** A malformed file throws `NachaParseException` naming the line (when there is one) and, where known, the field and position.
- **More than reading.** The same package validates against Nacha business rules, writes files, and builds them from scratch.

Check the current state of both packages on NuGet before you decide. Last-updated dates and advisories change. Wrak.Nacha is an independent library and is not affiliated with ChoETL.

## The shape of the model

```
NachaFile
├── Header   (FileHeaderRecord, record type 1)
├── Batches
│   └── Batch
│       ├── Header   (BatchHeaderRecord, 5)
│       ├── Entries
│       │   └── Entry: Detail (EntryDetailRecord, 6) + Addenda (7)
│       └── Control  (BatchControlRecord, 8)
└── Control  (FileControlRecord, 9)
```

## Reading a file

```csharp
using System.IO;
using Wrak.Nacha;
using Wrak.Nacha.Parsing;      // NachaParseException, NachaReaderOptions
using Wrak.Nacha.Validation;   // NachaFileValidator

NachaFile file = NachaFile.Parse(File.ReadAllText("payroll.ach"));
```

The common fields:

| You want | Wrak.Nacha |
|---|---|
| Origin / destination routing | `file.Header.ImmediateOrigin`, `file.Header.ImmediateDestination` |
| Origin / destination names | `file.Header.ImmediateOriginName`, `file.Header.ImmediateDestinationName` |
| Creation date and time | `file.Header.FileCreationDate` (`DateTime`), `file.Header.FileCreationTime` (`TimeSpan?`) |
| File ID modifier | `file.Header.FileIdModifier` (`char`) |
| Batch, block and entry counts | `file.Control.BatchCount`, `BlockCount`, `EntryAddendaCount` |
| Entry hash | `file.Control.EntryHash` (`long`) |
| Debit and credit totals | `file.Control.TotalDebitAmount`, `TotalCreditAmount` (`decimal` dollars) |
| Each payment | `batch.Entries[i].Detail` (`ReceiverName`, `Amount`, and so on) |

Every record also keeps its original text in `RawLine` and its `LineNumber`.

## Differences to expect

- **Parsing is strict on format, silent on business rules.** Bad check digits, wrong totals and wrong hashes still parse. If your old code relied on the reader to reject those, run `new NachaFileValidator().Validate(file)` and act on the errors it returns. See [validation](validation.md).
- **Exceptions.** Catch `NachaParseException` (a `NachaException`). See [reading](reading.md#errors).
- **Short lines.** Lines must be 94 characters. If your files have trailing blanks trimmed, pass `new NachaReaderOptions { AllowShortRecords = true }`.
- **Values are trimmed and typed.** Text fields are trimmed, empty fields are `""` rather than `null`, and amounts are `decimal` dollars (the file's cents divided by 100).
- **Not supported:** IAT batches, ADV batches (service class 280) and addenda 10-18. The reader throws rather than mis-parse them.

## Next steps

- [Reading](reading.md)
- [Validation](validation.md)
- [Writing and building](writing.md)
