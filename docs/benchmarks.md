# Benchmarks

Baseline numbers for `Wrak.Nacha` 1.2.0, measured before any optimization. They are the "before" column for any later
internal change.

## What is measured

Each file is a deterministic, fictional PPD file made by `NachaFileBuilder` (see `FileGenerator.cs`): batches of up to
1,000 credit entries, so 1,000 / 10,000 / 100,000 entries is 1 / 10 / 100 batches (about 0.1 / 1 / 10 MB of text).

| Benchmark | Measures |
|---|---|
| `ParseString` | `NachaFile.Parse(string)` |
| `ParseTextReader` | `NachaFile.Parse(TextReader)` over a `StreamReader` on an in-memory ASCII stream |
| `Validate` | `NachaFileValidator.Validate(file)` on a valid file |
| `ToNachaString` | `NachaFile.ToNachaString()` (CRLF, padded) |
| `Build` | `NachaFileBuilder.Build()`, including computing every control record |

## How to run

```
dotnet run -c Release -f net48 --project Wrak.Nacha.Benchmarks -- --filter '*'
dotnet run -c Release -f net11.0 --project Wrak.Nacha.Benchmarks -- --filter '*' --inprocess
```

`--inprocess` is needed on `net11.0` because BenchmarkDotNet 0.15.8 cannot yet build its own host project for that
runtime. It runs the benchmarks inside the launching process (less isolation than the default), so compare `net11.0`
numbers with other `net11.0` numbers only. CI builds the benchmark project but never runs it.

## Environment

BenchmarkDotNet 0.15.8, Windows 11 (10.0.26300), 13th Gen Intel Core i7-13700H (14 cores), .NET SDK 11.0.100, X64
RyuJIT, default job. A laptop, not a quiet benchmark machine. Two runs of the same code differed by up to about 50% on
some rows (`ParseString` at 100k entries on .NET 11 measured 137 ms in an earlier run and 211 ms in the run below), so
treat differences under about 50% as noise and rerun before drawing a conclusion. Allocation figures are stable between
runs. Because of the `--inprocess` caveat above, cross-runtime comparisons are indicative only.

## Results

Mean time (ms) at each size, then allocated memory (MiB) for one call at 100k entries.

### .NET 11.0

| Benchmark | 1k ms | 10k ms | 100k ms | 100k MiB |
|---|---:|---:|---:|---:|
| ParseString | 0.42 | 10.0 | 210.6 | 106.8 |
| ParseTextReader | 0.64 | 11.8 | 232.3 | 143.6 |
| Validate | 0.22 | 2.3 | 26.4 | 10.7 |
| ToNachaString | 0.78 | 10.5 | 98.8 | 189.6 |
| Build | 0.19 | 2.4 | 91.3 | 35.3 |

### .NET Framework 4.8

| Benchmark | 1k ms | 10k ms | 100k ms | 100k MiB |
|---|---:|---:|---:|---:|
| ParseString | 1.03 | 23.8 | 321.1 | 116.3 |
| ParseTextReader | 1.35 | 26.8 | 367.5 | 153.2 |
| Validate | 1.44 | 14.4 | 144.3 | 16.9 |
| ToNachaString | 1.57 | 21.3 | 184.8 | 203.6 |
| Build | 0.40 | 6.1 | 148.6 | 41.5 |

`ParseTextReader` reads through a `StreamReader` over the ASCII bytes of the file, as a caller parsing a file or an
upload would. (A `StringReader` is not a fair test: `ReadToEnd` on one at position 0 returns the original string, so it
does the same work as `ParseString`.)

## Observations

- A 100,000-entry file (about 9 MiB of text) parses in 0.2 to 0.4 seconds on both runtimes, about 2 to 4 microseconds
  per entry.
- `ParseString` allocates about 107 MiB on .NET 11 and 116 MiB on .NET Framework for that file: about 11.6 and 12.7
  times the size of the text in bytes, or about 6 times its size as a .NET string.
- Reading through a `TextReader` allocates about 37 MiB more than `ParseString` on both runtimes, and takes 10 to 50%
  longer (the gap is largest at 1k entries and is within the noise at some sizes). That is the cost of the reader first
  building the whole file as one string.
- `Validate` is much slower on .NET Framework than on .NET 11: about 5.5 times at 100k entries and about 6 times at 1k
  and 10k. It showed the same gap in an earlier run. Because of the `--inprocess` caveat, read it as indicative.
- From 10k to 100k entries (a tenfold increase), the time grows by these factors on .NET 11 and .NET Framework:
  `ParseString` 21 and 13.5, `ParseTextReader` 20 and 14, `Validate` 11.7 and 10, `ToNachaString` 9.4 and 8.7, `Build`
  38 and 24. `Build` grows most, then the two parse benchmarks; the differences among the parse benchmarks are within
  the noise. BenchmarkDotNet reported Gen1 and Gen2 collections for `Build` and the parse benchmarks at 100k entries, so
  garbage collection is a plausible cause. `ToNachaString` also had Gen1 and Gen2 collections yet grew roughly
  linearly, so this is a guess, not a profiled diagnosis.
- No optimization is made on the strength of these numbers alone. Whether any is worth doing is a separate decision.
