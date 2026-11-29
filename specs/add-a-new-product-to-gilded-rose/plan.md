# Implementation plan: Add Mature Cheese to Gilded Rose

## Technical context

The proposed implementation is C# on .NET 8. Product classification, quality bounds, and daily maturation are handled in `src/Core/ProposedCode`; unit tests use xUnit and FluentAssertions. CI restores, builds, and tests the solution with the .NET CLI.

## Approach

Add a distinct `MatureCheese` item kind, recognized only for the exact name `Mature Cheese`. Handle it in the proposed maturation policy using the starting `SellIn`: increase quality by 1 when it is positive, otherwise by 2, then decrement `SellIn`. Use the existing `Quality` value object to clamp imported values and increases to 0–50. Leave other product rules and all Original Code untouched.

The service returns a new item rather than mutating the input, so test that values change only when the daily maturation operation is explicitly called. Do not add behavior for reading, displaying, or searching; this repository has no corresponding inventory APIs.

## Files

- `src/Core/ProposedCode/Domain/ItemKind.cs` — add the Mature Cheese kind and exact-name mapping.
- `src/Core/ProposedCode/Domain/ItemMaturingPolicy.cs` — add the isolated rule and dispatch for the new kind.
- `tests/Core.Tests/ProposedCode/Domain/ItemKindTests.cs` — verify exact-name classification and similar-name fallback.
- `tests/Core.Tests/ProposedCode/Domain/ItemMaturingPolicyTests.cs` — cover sell-by boundaries, quality limits, imported out-of-range values, and repeated updates.
- `tests/Core.Tests/ProposedCode/ItemMaturationServiceTests.cs` — verify end-to-end results, input non-mutation, and mixed product behavior.

## Risks

`ItemKind` and the maturation policy are public proposed-code types; adding a kind expands their supported set. Existing `Quality` construction already clamps values to 0–50, so the new rule should reuse it rather than introduce separate normalization. Keep changes confined to Proposed Code to preserve Original Code and existing product behavior.

## Test plan

Run `dotnet test tests/Core.Tests/GildedRoseKata.Core.Tests.csproj`.

- **FR-001, FR-007:** `ItemKindTests` and service tests verify exact matching and similar-name fallback.
- **FR-002–FR-006:** Policy and service tests verify sell-in starts of 5, 1, 0, and -1; quality boundaries 0, 1, 49, and 50; out-of-range input clamping; and the 0–50 invariant.
- **FR-008–FR-009:** Regression tests for existing product kinds verify their behavior remains unchanged; review confirms no Original Code files are changed.
- **FR-010:** Service tests verify the input item is unchanged until maturation is called; no read, display, or search APIs exist in this repository.
- **FR-011–FR-013:** Tests cover consecutive updates, separate Mature Cheese items, mixed products, and deterministic expected results.
- **FR-014:** Mature Cheese tests verify only the specified quality and sell-in rules, with no age-based unsafe or value-loss behavior.