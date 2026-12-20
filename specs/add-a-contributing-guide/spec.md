# Feature specification: Add a CONTRIBUTING guide
Spec file: contributing.md

UI work: no

## User scenarios
A newcomer needs to understand how to validate a change before opening a pull request.

- **Given** a newcomer has cloned the repository, **when** they review the repository documentation, **then** they can find instructions for running the tests.
- **Given** a contributor is ready to open a pull request, **when** they read the contribution guidance, **then** they know which test command to run.

### Acceptance scenarios
- **Given** the repository root, **when** the newcomer opens `CONTRIBUTING.md`, **then** they find concise instructions for running the tests.
- **Given** the README, **when** the newcomer looks for contribution guidance, **then** they find a single-sentence link to `CONTRIBUTING.md`.

## Requirements
- **FR-001** The system shall add a short `CONTRIBUTING.md` file at the repository root.
- **FR-002** `CONTRIBUTING.md` shall explain how to run the repository tests.
- **FR-003** The README shall mention `CONTRIBUTING.md` in one sentence.
- **FR-004** The README shall provide a link to `CONTRIBUTING.md`.

## Success criteria
- **SC-001** `CONTRIBUTING.md` exists at the repository root and includes test-run instructions.
- **SC-002** The README contains a one-sentence reference with a link to `CONTRIBUTING.md`.

## Acceptance criteria
- **AC-001** When a reader opens `CONTRIBUTING.md`, the system shall provide concise instructions for running the tests. This checks **FR-001** and **FR-002**.
- **AC-002** When a reader reviews the README, the system shall include one sentence linking to `CONTRIBUTING.md`. This checks **FR-003** and **FR-004**.

## Out of scope
- Changes to the application or test implementation.
- Expanding the guide beyond test-running instructions.
- Changes to repository automation or pull request configuration.
- Additional contribution topics unrelated to running tests.

## Open questions
None.