# Wrak.Nacha

A zero-dependency .NET library that parses NACHA (ACH) files into an immutable model and optionally validates them against Nacha business rules. Targets `netstandard2.0`. Published to NuGet as `Wrak.Nacha`. IAT is out of scope; a writer is planned but not built.

## Build & test

```
dotnet build Wrak.Nacha.slnx
dotnet test Wrak.Nacha.UnitTests/Wrak.Nacha.UnitTests.csproj
dotnet format Wrak.Nacha.slnx --verify-no-changes
```

CI is GitHub Actions ([.github/workflows/build.yml](.github/workflows/build.yml)): restore, `dotnet format --verify-no-changes`, build, test. The library has `TreatWarningsAsErrors` and `GenerateDocumentationFile`, so every public member needs an XML doc comment. Only public API gets `///` comments: none on internal or private code, and none in tests.

## Architecture

- `Wrak.Nacha` (root): `NachaFile` → `Batch` → `Entry`, `NachaException`. `NachaFile.Parse` is the only root member that touches `Parsing`.
- `Records/`: one immutable class per record type with a public constructor (null-checks only), plus `TransactionCode`, `StandardEntryClass`, `ServiceClassCode`. `RawLine` / `LineNumber` are nullable: `null` for records built in code.
- `Layouts/`: **every** field position is defined here once, as an internal `FieldDefinition`. Parsers never hard-code `(start, length)`; a future writer reuses the same definitions.
- `Parsing/`: `FieldReader` (typed reads that throw `NachaParseException` with line, field and position), one `*RecordParser` per record type, `NachaFileReader` (line splitting + record-order state machine).
- `Validation/`: `NachaFileValidator` (opt-in business rules, returns every error, never throws for a broken rule), `RoutingNumber`.

## Guardrails

- **Never** add a package dependency to `Wrak.Nacha`; it must stay zero-dependency (no `System.Memory`, so no `Span<T>`; use `Substring`). Test-only packages go in `Wrak.Nacha.UnitTests`.
- **Never** narrow the library's `TargetFramework` (`netstandard2.0`) or the test project's `TargetFrameworks` (`net48;net11.0`: .NET Framework plus the newest .NET). `net48` tests need Windows, so CI runs on `windows-latest`.
- **Always** bump `<Version>` in [Wrak.Nacha.csproj](Wrak.Nacha/Wrak.Nacha.csproj) for any public API change.
- Parsing is strict on **format only** (length, numeric/date syntax, record order). Business rules (check digits, hashes, totals, counts) belong in `NachaFileValidator`, never in a parser. Real files break these rules and must still parse.
- Nothing in `Records/`, `Layouts/` or `Validation/` may reference `Parsing`. Parsing depends on the model, never the reverse.
- Test fixtures must stay fictional: no real company names, IDs or account numbers. Bank names and routing numbers are public.

## Tests

xUnit, one class per member under test, named `<Type>_<Member>` in a matching file (`FieldReader_Date`, `EntryDetailRecordParser_Parse`). Test files mirror the library's folders and namespaces (`Parsing/` → `Wrak.Nacha.UnitTests.Parsing`); a test helper lives in the folder of the code it supports. No XML doc comments (`///`) in tests: they're for the public API only. Style (all code): put a blank line between logically different segments, e.g. before `var control = file.Control;` when it follows the asserts on `header`. `[Theory]`/`[InlineData]` for input→output cases; a dedicated `[Fact]` with `Assert.Throws` for exceptions. Fixtures are `TestData/*.ach`, embedded resources, always LF (see `.gitattributes`); `TestFiles` loads them. To check a rule, parse a valid fixture after changing exactly one field and assert exactly one error code.

## Publishing to NuGet

Publishing runs through the `Publish to NuGet` workflow ([.github/workflows/publish.yml](.github/workflows/publish.yml)) using NuGet Trusted Publishing (OIDC); the agent never runs `dotnet nuget push`. Pushing a `vX.Y.Z` tag triggers it.

After finishing a feature, ask the user whether to publish; don't publish unprompted. **Never push a `vX.Y.Z` release tag without the user explicitly confirming the exact version number first**; a NuGet version can never be overwritten or deleted. Use the `publish-nuget-package` skill.
