# Implementation plan: Add Mature Cheese product (KAN-8)

## Technical context
- Language and runtime: C# (`LangVersion` latest, nullable enabled, implicit usings). The target framework is `net8.0` (`Directory.Build.props`). CI uses the .NET 9 SDK (`.github/workflows/dotnet.yml`).
- Tests use xUnit 2.9.3 with FluentAssertions 8.x, in `tests/Core.Tests`. The project is `GildedRoseKata.Core.Tests.csproj`. Tests are `[Theory]`/`[InlineData]` and follow the naming `Mature_When<Condition>_<Expectation>`.
- Analyzers are Roslynator and Sonar. Every file has the standard copyright header. Files use file-scoped namespaces (`GildedRoseKata.ProposedCode`).
- Scope is `src/Core/ProposedCode` only. `src/Core/OriginalCode` (`Item`, `UpdateQualityService`) is not touched (FR-012). `Item` is only used as input and output of `ItemMaturationService`.
- Existing design, which the change follows:
  - `ItemKind` is a closed record hierarchy. `ItemKind.FromName` does the exact-name mapping.
  - `ItemMaturingPolicy.Mature(kind, state)` switches on kind. Each kind has a private `Mature<Kind>` method.
  - `Quality` is a value type that clamps to 0–50 in its constructor. `Quality.FromItemKind` builds the initial value, so invalid input is already clamped (FR-008).
  - `SellIn.NextDay()` and `SellIn.IsExpired` (`Value < 0`) are available.
  - `ItemMaturationService.Mature` resolves the kind, builds an `ItemState`, applies the policy and returns a new `Item`. It does not mutate its input.

## Approach
1. Add a new `ItemKind.MatureCheese` sealed record next to the existing kinds.
2. In `ItemKind.FromName`, add the single case `"Mature Cheese" => new MatureCheese()`. The switch is a case-sensitive exact string match. No alias is added. `mature cheese` and `Mature Cheese Wheel` fall through to `Standard` (FR-001).
3. In `ItemMaturingPolicy.Mature`, add the arm `ItemKind.MatureCheese => this.MatureMatureCheese(state)`. The new private method is a separate, isolated rule (FR-013). It follows the `MatureAgedBrie` pattern:
   - Compute `newSellIn = state.SellIn.NextDay()` (FR-002).
   - Start with `newQuality = state.Quality.Increase()`, which gives +1 clamped at 50.
   - If `newSellIn.IsExpired`, apply `Increase()` again. The pre-decrement `sellIn <= 0` is the same as the post-decrement `< 0`, so the check uses the pre-decrement value (FR-003, FR-004, FR-005).
   - Chaining two clamped increments caps at 50 (FR-006, FR-007).
   - Return `new(newQuality, newSellIn)`.
4. Out-of-range input (FR-008) needs no new code:
   - `ItemState.Create` → `Quality.FromItemKind` → `new Quality(value)` already clamps to 0–50 before the rule applies.
   - `Increase` never decreases, so the result stays in 0–50.
5. FR-010 and FR-011 need no code. `ItemMaturationService.Mature` is pure and non-mutating, and only the daily update (`Mature`) changes values. Tests will assert this.
6. `IMaturingPolicy`, `ItemMaturationService`, `Quality`, `SellIn` and `ItemState` are unchanged.

## Files
- `src/Core/ProposedCode/Domain/ItemKind.cs` (change): add `MatureCheese` record and the `"Mature Cheese"` mapping.
- `src/Core/ProposedCode/Domain/ItemMaturingPolicy.cs` (change): add the switch arm and `MatureMatureCheese` method.
- `tests/Core.Tests/ProposedCode/Domain/ItemKindTests.cs` (change): add the `Mature Cheese` → `MatureCheese` case. Add a theory for near-miss names → `Standard`: `mature cheese`, `MATURE CHEESE`, `Mature Cheese Wheel`, ` Mature Cheese`, `MatureCheese`.
- `tests/Core.Tests/ProposedCode/Domain/ItemMaturingPolicyTests.cs` (change): add `Mature_WhenKindIsMatureCheese_FollowsExpectedRules` and tests for out-of-range state and multi-day loops.
- `tests/Core.Tests/ProposedCode/ItemMaturationServiceTests.cs` (change):
  - Add Mature Cheese rows and similar-name rows to the existing theory.
  - Add a mixed-inventory regression test.
  - Add a non-mutation test.
  - Add a determinism test.
  - Existing expectations stay as they are.

No other files are added or changed. The `OriginalCode` folder, the csproj files and CI are untouched.

## Risks
- **Shared code:** `ItemKind.FromName` and `ItemMaturingPolicy.Mature` are used by all products. The change adds one case and one arm only. The `_ =>` default arms stay last, so existing mappings and rules are unchanged. Existing tests act as the regression guard.
- **Switch order:** The `MatureCheese` pattern is a distinct type, so it cannot shadow other arms.
- **Public interface:** `IMaturingPolicy` and the `ItemMaturationService` signatures are unchanged. Adding a nested record to `ItemKind` is additive. Analyzers may flag the method name `MatureMatureCheese`. If so, rename it to `MatureMatureCheeseItem`, or a similar name that follows the existing `Mature<Kind>` pattern.
- **Out-of-range data:** This relies on the existing clamp in `Quality`. Tests cover it so a future change to the clamp would be noticed.
- **Original code:** `OriginalCode` must show no diff (SC-005). Check with `git diff --stat -- src/Core/OriginalCode`.
- **No migrations or persistence** are involved.

## Test plan
Run everything with `dotnet test` from the repo root. A single class can be run with `dotnet test --filter FullyQualifiedName~ItemMaturingPolicyTests`.

| Requirement | Test (file) |
|---|---|
| FR-001 / AC-001 | `ItemKindTests`: exact name → `MatureCheese`; near-miss names → `Standard`. `ItemMaturationServiceTests`: `mature cheese` and `Mature Cheese Wheel` (e.g. 10/5 → 9/4) follow the standard rules. |
| FR-002, FR-003 / AC-002 | `ItemMaturingPolicyTests` theory rows 10/5→11/4 and 10/1→11/0. The same rows run through the service. |
| FR-004 / AC-003 | Rows 10/0→12/-1 and 10/-1→12/-2. |
| FR-005 / AC-004 | The sellIn 1 → +1 and sellIn 0 → +2 rows. |
| FR-006 / AC-005 | Rows 49/5→50/4, 49/0→50/-1, 48/0→50/-1. Also the boundary qualities 0, 1, 49 and 50 at sellIn >0, =0 and <0 (SC-002). |
| FR-007 / AC-006 | Rows 50/5→50/4, 50/0→50/-1, 50/-3→50/-4. |
| FR-008 / AC-007 | Service tests: quality -5 gives a result ≥0 (-5 clamps to 0, then +1/+2). Quality 70 gives 50. Also check `0..50` range for sellIn above, equal to and below 0. |
| FR-009 / AC-008 / SC-003 | The existing theories stay unchanged and pass. A new mixed-inventory test runs Mature Cheese, Aged Brie, Backstage, Sulfuras, Conjured and standard items. It asserts the non-cheese results equal the known pre-change values. It also asserts Mature Cheese changed. |
| FR-010 / AC-009 | Service test: the input `Item` instance keeps its `SellIn` and `Quality` after `Mature`. Constructing an `ItemState` or `ItemKind` does not change the values. |
| FR-011 / AC-010 | Tests that update identical inputs twice and compare the results. A multi-item, multi-day loop checks that each item evolves independently and matches a single-item run. |
| SC-006 | Loop of about 200 updates from several start values (including invalid ones). Assert quality stays within 0–50 every day. |
| FR-012 / AC-011 / SC-005 | `git diff --stat -- src/Core/OriginalCode` is empty at review. |
| FR-013 / AC-012 | The new tests above are in the Core.Tests project and run in `dotnet test`. The Mature Cheese rule is one isolated private method and one `ItemKind`. |