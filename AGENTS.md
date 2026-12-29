# AGENTS.md

## DSS Board is the only task source

For Deep Space Saga, `D:/DeepSpaceSaga/DSS/DB/Board/` is the only authoritative
location for epics, user stories and tickets. Read, create and update these
artifacts only there, following the canonical Epic -> User Story -> Ticket
layout. Resolve IDs and dependencies against Board before planning,
implementation or review. Copies in chat, archives, other directories or old
reports are reference material and must not replace the current Board files.
If a supplied artifact is outside Board, locate its canonical Board version;
if none exists, record the gap and create a Board artifact only within the
user-authorized planning scope. Do not implement from an external copy.

The canonical agent guide has moved to:

- [DB/Documentation/00-Process/AGENTS.md](DB/Documentation/00-Process/AGENTS.md)

Agents should read that file before changing this repository.

Prefer in-memory tests and validation whenever possible. Follow the
[validation rules](DB/Documentation/00-Process/AGENTS.md#validation-artifacts)
for required files and evidence.
