# Feature specification: Conjured items
UI work: no
conjured-items.md

## User scenarios

**Recognize Conjured items.** An inventory manager wants items whose names start with “Conjured” to lose quality faster, so their quality reflects their special status.

- **Given** an item whose name starts with “Conjured” and whose sell-by date has not passed, **when** the inventory is updated, **then** its quality decreases twice as fast as a normal item’s.

**Handle expired Conjured items.** An inventory manager wants Conjured items to lose quality faster after their sell-by date, so expired stock is reflected accurately.

- **Given** a Conjured item whose sell-by date has passed, **when** the inventory is updated, **then** its quality decreases four times as fast as a normal item’s.

**Keep quality nonnegative.** An inventory manager wants item quality to remain valid as it decreases.

- **Given** an item with quality that would fall below zero during an inventory update, **when** the inventory is updated, **then** its quality is zero, not negative.

**Preserve other item behavior.** An inventory manager wants existing inventory behavior to remain reliable while Conjured items are added.

- **Given** an item whose name does not start with “Conjured”, **when** the inventory is updated, **then** its behavior is unchanged.

## Requirements

- **FR-001:** The system shall decrease the quality of any item whose name starts with “Conjured” twice as fast as a normal item before its sell-by date.
- **FR-002:** The system shall decrease the quality of a Conjured item four times as fast as a normal item after its sell-by date.
- **FR-003:** The system shall never allow an item’s quality to fall below zero.
- **FR-004:** The system shall leave the existing behavior of every item whose name does not start with “Conjured” unchanged.
- **FR-005:** The project shall include tests for each requirement.

## Success criteria

- **SC-001:** An item named “Conjured Mana Cake” and another item with a different name starting with “Conjured” both lose quality twice as fast as a normal item before their sell-by dates.
- **SC-002:** An expired Conjured item loses quality four times as fast as a normal item.
- **SC-003:** Tests confirm that quality does not become negative.
- **SC-004:** Tests confirm that existing behavior for every non-Conjured item is unchanged.
- **SC-005:** Automated tests cover FR-001 through FR-004.

## Acceptance criteria

- **AC-001 (FR-001):** When an inventory update processes an item whose name starts with “Conjured” before its sell-by date, the system shall decrease its quality twice as fast as a normal item.
- **AC-002 (FR-002):** When an inventory update processes a Conjured item after its sell-by date, the system shall decrease its quality four times as fast as a normal item.
- **AC-003 (FR-003):** When an inventory update would reduce an item’s quality below zero, the system shall set its quality to zero.
- **AC-004 (FR-004):** When an inventory update processes an item whose name does not start with “Conjured”, the system shall preserve that item’s existing behavior.
- **AC-005 (FR-005):** When the project’s automated tests run, the system shall have tests that verify FR-001, FR-002, FR-003, and FR-004.

## Out of scope

- User interface changes.