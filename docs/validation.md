# Validation

```csharp
using Wrak.Nacha.Validation;

IReadOnlyList<NachaValidationError> errors = new NachaFileValidator().Validate(file);

foreach (NachaValidationError error in errors)
{
    Console.WriteLine(error);   // Line 3: Routing number 112233445 has an invalid check digit. (InvalidRoutingNumber)
}
```

The validator returns **every** problem rather than stopping at the first, and never throws for a broken rule. It works on the model alone, so it also checks a file you built in code. An empty list means the file passed.

## What it checks

- The routing-number check digit of every entry.
- Each batch control against its batch: entry/addenda count, entry hash, debit and credit totals, and service class code, company ID, ODFI and batch number against the batch header.
- The file control against the file: batch count, entry/addenda count, entry hash, totals and block count.
- Ascending batch numbers, and ascending trace numbers within a batch.
- Addenda: the indicator agrees with the addenda present, sequence and trace numbers tie each addenda to its entry, and the per-entry limit for the SEC code holds (PPD/CCD/WEB 1, TEL 0, CTX the declared count).
- On a parsed file, records plus filler lines make a multiple of 10.
- Service class 220 holds only credits, 225 only debits.
- Every character is printable ASCII (0x20-0x7E).
