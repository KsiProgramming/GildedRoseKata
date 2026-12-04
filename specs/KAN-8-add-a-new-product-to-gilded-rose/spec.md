# Feature specification: Add a New Product to Gilded Rose (Mature Cheese)

Issue: KAN-8

UI work: no

## User scenarios

Scope: only the proposed code (`src/Core/ProposedCode`) changes. The original code (`src/Core/OriginalCode`) stays as it is.

### Scenario 1: Mature Cheese improves before its sell-by date
A shopkeeper has Mature Cheese in stock and runs the daily update. The cheese gains value each day while it is still before its sell-by date.

- Given a Mature Cheese item with `sellIn = 5` and `quality = 10`, when the daily update runs, then it has `sellIn = 4` and `quality = 11`.
- Given a Mature Cheese item with `sellIn = 1` and `quality = 10`, when the daily update runs, then it has `sellIn = 0` and `quality = 11`.

### Scenario 2: Mature Cheese improves faster once the sell-by date is reached or passed
- Given a Mature Cheese item with `sellIn = 0` and `quality = 10`, when the daily update runs, then it has `sellIn = -1` and `quality = 12`.
- Given a Mature Cheese item with `sellIn = -1` and `quality = 10`, when the daily update runs, then it has `sellIn = -2` and `quality = 12`.

### Scenario 3: Quality never exceeds 50
- Given a Mature Cheese item with `sellIn = 5` and `quality = 49`, when the daily update runs, then its quality is 50.
- Given a Mature Cheese item with `sellIn = 0` and `quality = 49`, when the daily update runs, then its quality is 50, not 51.
- Given a Mature Cheese item with `sellIn = 5` and `quality = 50`, when the daily update runs, then its quality stays 50 and `sellIn` is 4.

### Scenario 4: Quality never goes below 0
- Given a Mature Cheese item loaded with an invalid negative quality, when the daily update runs, then its quality is not below 0.
- Given a Mature Cheese item loaded with a quality above 50, when the daily update runs, then its quality is not above 50.

### Scenario 5: Other products are unaffected
- Given an inventory with Mature Cheese, Aged Brie, Backstage passes, Sulfuras, Conjured items and standard items, when the daily update runs, then each non-Mature-Cheese item ends with the same `sellIn` and `quality` as before this change.
- Given an item whose name is similar to but not exactly `Mature Cheese` (for example `mature cheese` or `Mature Cheese Wheel`), when the daily update runs, then it follows the standard item rules.

### Scenario 6: Only the daily update changes an item
- Given a Mature Cheese item, when it is created, read or inspected, then its `sellIn` and `quality` do not change.
- Given several Mature Cheese items in one inventory, when the daily update runs several days in a row, then each item evolves independently and the same starting values always give the same results.

## Requirements

- FR-001: The system shall treat an item named exactly `Mature Cheese` as a Mature Cheese product, and apply the Mature Cheese rules only to that exact name.
- FR-002: At each daily update, the system shall decrease the `sellIn` of a Mature Cheese item by 1.
- FR-003: When `sellIn` is greater than 0 at the start of the update, the system shall increase the quality of a Mature Cheese item by 1.
- FR-004: When `sellIn` is 0 or less at the start of the update, the system shall increase the quality of a Mature Cheese item by 2.
- FR-005: The system shall evaluate the sell-by condition using the `sellIn` value before it is decremented.
- FR-006: The system shall never store a Mature Cheese quality above 50. If an increase would take it above 50, the system shall store 50.
- FR-007: A Mature Cheese item already at quality 50 shall stay at quality 50 after an update.
- FR-008: The system shall never store a Mature Cheese quality below 0, including when the item is loaded with invalid legacy data. Out-of-range input quality is brought into the range 0–50 by the application's existing data-validation policy before the update rule applies.
- FR-009: The system shall keep the existing behaviour of Aged Brie, Backstage passes, Sulfuras, Conjured and standard items unchanged.
- FR-010: Creating, reading, displaying or searching for a Mature Cheese item shall not change its `sellIn` or `quality`. Values change only in the daily update.
- FR-011: The same starting Mature Cheese item and update operation shall always give the same result, including across several consecutive updates and across several Mature Cheese items in one inventory.
- FR-012: The change shall be made only in the proposed code and shall not modify the original code.
- FR-013: The Mature Cheese rule shall be isolated from the other products' rules and covered by automated unit tests, including regression tests for the existing products.

## Success criteria

- SC-001: Each example in the issue's scenario table (5/10→4/11, 1/10→0/11, 0/10→-1/12, -1/10→-2/12, 5/50→4/50, 0/49→-1/50) passes as an automated test.
- SC-002: Tests at quality 0, 1, 49 and 50, and at `sellIn` above, equal to and below 0, pass.
- SC-003: The existing test suite for the other products passes without changes to its expectations.
- SC-004: A test with a mixed inventory shows that Mature Cheese changes without altering the results of the other items.
- SC-005: No file under `src/Core/OriginalCode` is modified.
- SC-006: After many consecutive updates, a Mature Cheese item's quality is always within 0–50.

## Acceptance criteria

- AC-001: When a Mature Cheese item named exactly `Mature Cheese` is updated, the system shall apply the Mature Cheese rules. When an item with a similar but different name is updated, the system shall apply the standard item rules (FR-001).
- AC-002: When a Mature Cheese item with `sellIn = 5` and `quality = 10` is updated, the system shall return `sellIn = 4` and `quality = 11`. When one with `sellIn = 1` and `quality = 10` is updated, the system shall return `sellIn = 0` and `quality = 11` (FR-002, FR-003).
- AC-003: When a Mature Cheese item with `sellIn = 0` and `quality = 10` is updated, the system shall return `sellIn = -1` and `quality = 12`. When one with `sellIn = -1` and `quality = 10` is updated, the system shall return `sellIn = -2` and `quality = 12` (FR-004).
- AC-004: When a Mature Cheese item with `sellIn = 1` is updated, the system shall give +1 quality, because the check uses the pre-decrement `sellIn` of 1. When one with `sellIn = 0` is updated, the system shall give +2 quality (FR-005).
- AC-005: When a Mature Cheese item with `sellIn = 5` and `quality = 49` is updated, the system shall return quality 50. When one with `sellIn = 0` and `quality = 49` is updated, the system shall return quality 50, not 51 (FR-006).
- AC-006: When a Mature Cheese item with `quality = 50` is updated, the system shall return quality 50 (FR-007).
- AC-007: When a Mature Cheese item loaded with a negative quality is updated, the system shall return a quality of at least 0. When one loaded with a quality above 50 is updated, the system shall return a quality of at most 50 (FR-008).
- AC-008: When an inventory of Aged Brie, Backstage passes, Sulfuras, Conjured and standard items is updated after this change, the system shall return the same `sellIn` and `quality` for each as before the change (FR-009).
- AC-009: When a Mature Cheese item is created, read or inspected without an update, the system shall leave its `sellIn` and `quality` unchanged (FR-010).
- AC-010: When the same Mature Cheese input is updated repeatedly, or several Mature Cheese items are updated over several consecutive days, the system shall give identical results for identical inputs and evolve each item independently (FR-011).
- AC-011: When the change is reviewed, the system shall show no modification under `src/Core/OriginalCode` (FR-012).
- AC-012: When the test suite runs, the system shall include automated unit tests for the Mature Cheese rules and for regression of the existing products, and all of them shall pass (FR-013).

## Out of scope

- Any change to `src/Core/OriginalCode`.
- Changes to the rules of Aged Brie, Backstage passes, Sulfuras, Conjured or standard items, and unrelated refactoring.
- Special Mature Cheese behaviour such as becoming unsafe or losing value after a maximum age.
- A new import or validation policy for invalid data. The existing clamping of quality to 0–50 applies.
- Any user interface, persistence layer or display of items.
- Alias names for Mature Cheese. Only the exact name `Mature Cheese` is recognised.