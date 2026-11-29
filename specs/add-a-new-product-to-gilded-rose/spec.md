# Feature specification: Add Mature Cheese to Gilded Rose
UI work: no
gilded_rose_new_product_business_rules.md

## User scenarios

### Scenario 1: Mature Cheese before its sell-by date
As the inventory update process, I update Mature Cheese each day so its quality improves while it is within its sell-by period.
- **Given** a Mature Cheese item with `sellIn = 5` and `quality = 10`, **when** the inventory is updated, **then** it has `sellIn = 4` and `quality = 11`.

### Scenario 2: Mature Cheese on or past its sell-by date
As the inventory update process, I improve Mature Cheese quality faster once its sell-by date has arrived.
- **Given** a Mature Cheese item with `sellIn = 0` and `quality = 10`, **when** the inventory is updated, **then** it has `sellIn = -1` and `quality = 12`.

### Scenario 3: Quality boundaries and imported data
As the inventory update process, I keep Mature Cheese quality within its valid range, including when existing inventory data is out of range.
- **Given** a Mature Cheese item at a quality boundary or with out-of-range quality data, **when** the inventory is updated, **then** its quality is within 0–50.

### Scenario 4: Existing inventory and other operations
As an inventory user, I rely on existing product rules and on reading or searching inventory not changing item values.
- **Given** an inventory containing Mature Cheese and other product types, **when** it is updated or items are read, displayed, or searched, **then** only the daily update changes Mature Cheese values and existing product behavior remains unchanged.

## Requirements

FR-001 The system shall recognize `Mature Cheese` as the exact product name for the new behavior. [NEEDS CLARIFICATION: Is the official product name `Mature Cheese`, or should it be another exact name?]

FR-002 The system shall increase Mature Cheese quality by 1 when its `sellIn` value at the start of the update is greater than 0. [NEEDS CLARIFICATION: Should quality increase by 1 before sell-by and 2 afterwards?]

FR-003 The system shall increase Mature Cheese quality by 2 when its `sellIn` value at the start of the update is 0 or less. [NEEDS CLARIFICATION: Should quality increase by 1 before sell-by and 2 afterwards?]

FR-004 The system shall decrease Mature Cheese `sellIn` by 1 during each daily inventory update, after evaluating the sell-by condition using its starting value.

FR-005 The system shall cap Mature Cheese quality at 50 after each update. [NEEDS CLARIFICATION: Is 50 the correct maximum quality?]

FR-006 The system shall keep Mature Cheese quality within 0–50, applying the existing proposed-code policy for out-of-range quality data.

FR-007 The system shall apply the Mature Cheese behavior only to the exact product name, leaving similar but non-matching names to their existing product rules.

FR-008 The system shall add this behavior only to Proposed Code and shall not change Original Code.

FR-009 The system shall preserve existing behavior for Aged Brie, Backstage passes, Sulfuras, Conjured items, and other existing product types.

FR-010 The system shall limit changes to Mature Cheese quality and `sellIn` to the daily inventory update; creating, reading, displaying, or searching for an item shall not change either value.

FR-011 The system shall apply the Mature Cheese rules independently to each matching item in inventories containing multiple Mature Cheese items or mixed product types.

FR-012 The system shall produce the same result for the same starting item and daily update operation.

FR-013 The system shall keep the new rules isolated from existing product rules and verifiable through automated unit tests.

FR-014 The system shall not add age-based unsafe or value-loss behavior beyond the stated rules unless that behavior is confirmed. [NEEDS CLARIFICATION: Should Mature Cheese have special behavior such as becoming unsafe or losing value after a maximum age?]

## Success criteria

SC-001 A daily update produces the specified results for starting `sellIn` values of 5, 1, 0, and -1 with quality 10: respectively `(4, 11)`, `(0, 11)`, `(-1, 12)`, and `(-2, 12)`.

SC-002 Tests at qualities 0, 1, 49, and 50 and with out-of-range imported values confirm that updated Mature Cheese quality is always within 0–50.

SC-003 Tests covering consecutive updates, multiple Mature Cheese items, mixed inventories, and similar but non-exact product names confirm the stated behavior.

SC-004 Regression tests confirm existing product behavior is unchanged and Original Code is untouched.

SC-005 Tests confirm that creating, reading, displaying, or searching for Mature Cheese does not change its quality or `sellIn`.

## Acceptance criteria

AC-001 When an item named exactly `Mature Cheese` is updated, the system shall apply the new product behavior. Checks FR-001.

AC-002 When Mature Cheese has `sellIn = 5` and `quality = 10` at update start, the system shall produce `sellIn = 4` and `quality = 11`. Checks FR-002.

AC-003 When Mature Cheese has `sellIn = 0` and `quality = 10` at update start, the system shall produce `sellIn = -1` and `quality = 12`; when it starts at `sellIn = -1` and `quality = 10`, it shall produce `sellIn = -2` and `quality = 12`. Checks FR-003.

AC-004 When a Mature Cheese item is updated, the system shall decrease `sellIn` by 1, using its value before the update to determine the quality increase. Checks FR-004.

AC-005 When a quality increase would exceed 50, the system shall store 50; an item starting at `quality = 49` shall end at 50 for both `sellIn = 5` and `sellIn = 0`, and an item starting at 50 shall remain at 50. Checks FR-005.

AC-006 When Mature Cheese is updated with a valid or out-of-range quality value, the system shall follow the existing proposed-code data policy and leave quality within 0–50. Checks FR-006.

AC-007 When an item has a name similar to but not exactly `Mature Cheese`, the system shall not apply the new behavior to it. Checks FR-007.

AC-008 When this feature is implemented, the system shall leave Original Code unchanged. Checks FR-008.

AC-009 When an existing product is updated, the system shall preserve its previous behavior, including for Aged Brie, Backstage passes, Sulfuras, and Conjured items. Checks FR-009.

AC-010 When a Mature Cheese item is created, read, displayed, or searched, the system shall leave its quality and `sellIn` unchanged; changes shall occur only during the daily inventory update. Checks FR-010.

AC-011 When an inventory update includes multiple Mature Cheese items or a mix of Mature Cheese and existing products, the system shall apply each product’s rules independently. Checks FR-011.

AC-012 When the same starting item receives the same update operation, the system shall produce the same result. Checks FR-012.

AC-013 When the new behavior is verified, the system shall have automated unit tests covering its rules without requiring changes to existing product behavior. Checks FR-013.

AC-014 When Mature Cheese is updated, the system shall not apply age-based unsafe or value-loss behavior unless that behavior is confirmed. Checks FR-014.

## Out of scope

- Changes to Original Code.
- User interface work.
- Unrelated refactoring or changes to existing product behavior.
- Additional aging behavior beyond the stated rules unless confirmed.

## Open questions

- [NEEDS CLARIFICATION: Is the official product name `Mature Cheese`, or should it be another exact name?]
- [NEEDS CLARIFICATION: Should quality increase by 1 before sell-by and 2 afterwards?]
- [NEEDS CLARIFICATION: Is 50 the correct maximum quality?]
- [NEEDS CLARIFICATION: Should Mature Cheese have special behavior such as becoming unsafe or losing value after a maximum age?]