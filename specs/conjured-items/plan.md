# Implementation plan: Conjured items

## Technical context

The repository uses C# on .NET 8. The proposed implementation classifies item names with `ItemKind`, applies rules through `ItemMaturingPolicy`, and enforces quality bounds in the `Quality` value object. Tests use xUnit and FluentAssertions; CI runs `dotnet test`.

## Approach

Extend `ItemKind.FromName` to classify any name starting with `Conjured` as `ItemKind.Conjured`, preserving the existing policy that decreases quality by two before expiry and four after expiry. Keep quality clamping in `Quality`; verify it through maturation tests. Retain regression coverage for all non-Conjured item kinds and their existing rules.

## Files

- `src/Core/ProposedCode/Domain/ItemKind.cs` — recognize all names with the `Conjured` prefix.
- `tests/Core.Tests/ProposedCode/Domain/ItemKindTests.cs` — cover the named example and a different Conjured-prefixed name, plus a nonmatching name.
- `tests/Core.Tests/ProposedCode/ItemMaturationServiceTests.cs` — verify normal and expired Conjured quality changes, nonnegative quality, and unchanged behavior across non-Conjured item kinds.

## Risks

Prefix matching intentionally classifies more names as Conjured than the current exact-name cases. Sell-by expiry follows the existing `SellIn` and maturation-policy semantics. No public interfaces or migrations need to change.

## Test plan

Run `dotnet test tests/Core.Tests/GildedRoseKata.Core.Tests.csproj`.

- **FR-001:** Service tests verify that “Conjured Mana Cake” and another Conjured-prefixed name lose two quality before expiry.
- **FR-002:** Service tests verify four quality lost for an expired Conjured item.
- **FR-003:** Service tests verify quality remains zero when the decrease would take it below zero.
- **FR-004:** Regression cases verify existing behavior for standard, Aged Brie, Backstage, and Sulfuras items.
- **FR-005:** The test suite includes cases for FR-001 through FR-004.