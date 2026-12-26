# Ionide Test Explorer MTP Repro

A small F# test project for reproducing and verifying Test Explorer failure-reporting behavior when Ionide runs tests through Microsoft Testing Platform (MTP).

## Test cases

`tests/MTPv2.xUnit.Tests/XUnitTests.fs` includes intentionally failing xUnit facts and FsCheck.Xunit properties, as well as passing property baselines:

- `failure with diff view` uses an ordinary xUnit `Assert.Equal(1, 2)`, independently of FsCheck.
- `Failure without expected/actual values` reports a diagnostic failure without an expected/actual pair.
- `failure includes a helper stack frame` fails in a helper method for stack-trace inspection.
- The `goodSort` and `badSort` properties compare the sorting functions in `Library.fs` using both raw FsCheck properties and xUnit assertions. The `goodSort` cases are passing baselines. The `badSort` cases deliberately include `Int32.MaxValue` and `-1`: the `x + 1` sort key overflows, producing a different order. FsCheck can shrink the remaining generated values while preserving this boundary case.
- The model-based `GoodCounter` and `BadCounter` properties provide additional passing and failing cases with raw and xUnit-assertion variants.

The plain xUnit and FsCheck.Xunit cases allow the result display to be compared without assuming that the issue is specific to FsCheck.

## Running

The project targets `net11.0`, and `global.json` selects .NET SDK `11.0.101` and the Microsoft Testing Platform runner. Run the tests from the repository root:

```sh
dotnet tool restore
dotnet test
```

The xUnit facts and `badSort` properties are intentionally failing; the `BadCounter` properties exercise a deliberately incorrect counter. To inspect the extension behavior, open the repository in VS Code with Ionide configured to use MTP, run the tests from Test Explorer, and inspect Test Results and the test tree after completion. The tests do not assert the extension UI or guarantee that a result is received in both progress and final updates.
