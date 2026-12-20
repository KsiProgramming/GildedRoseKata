# Implementation plan: Add a CONTRIBUTING guide

## Technical context
The repository is a .NET solution using C# and xUnit. Tests run with the .NET CLI; CI uses .NET 9 and runs `dotnet test --no-build --verbosity normal`.

## Approach
Add a concise root-level guide with the test command contributors can run from the repository root. Add one sentence with a relative link to the guide in the README, following its existing Markdown style.

## Files
- `CONTRIBUTING.md` — explain how to run the solution’s tests.
- `README.md` — add a single-sentence link to `CONTRIBUTING.md`.

## Risks
No application code, public interfaces, migrations, or automation change. The instructions should use a command supported by the .NET 9 setup used in CI.

## Test plan
- **FR-001, FR-002:** Confirm `CONTRIBUTING.md` exists at the root and gives the test command; run `dotnet test`.
- **FR-003, FR-004:** Confirm the README contains one sentence linking to `CONTRIBUTING.md`; check that the relative link resolves.