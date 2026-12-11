---
description: Show where the current epic work stands in this checkout (epic, story, ticket, last commit, next)
allowed-tools: Read, Glob, Bash(git log:*), Bash(git status:*), Bash(git branch:*), Bash(git rev-parse:*)
---

Report where the epic work in this checkout currently stands. Work only in the current
repository (the session's DSS checkout); never read another checkout.

1. Run `git rev-parse --show-toplevel`, `git branch --show-current`, `git status -sb` and
   `git log -5 --format='%h %ad %s' --date=format:'%Y-%m-%d %H:%M'`.
2. Read `D:/DeepSpaceSaga/artifacts/validation/status/<checkout-folder>.json`, where
   `<checkout-folder>` is the leaf folder name of the repository root. Use it only if its
   `branch` equals the current branch and its `updated` is not older than the last commit;
   otherwise call it stale.
3. Derive the epic from the branch name (`ep-NNNN`) or from the latest commit subject with
   `EP-NNNN-US-NNNN-TK-NNNN`; find the epic folder in `DB/Board/` and count its tickets
   (done vs remaining) to name the next ticket.
4. Output a compact block:
   - Epic / story / current ticket (and N of M)
   - Last pushed commit (live git value; say if the status file is stale or missing)
   - Work in flight (uncommitted changes, ahead/behind)
   - Next ticket(s)
   - Open gates / known reds from the status file
5. Do not modify any file. If no epic can be derived (e.g. a feature branch), say so and
   show only the branch, last commits and uncommitted changes.
