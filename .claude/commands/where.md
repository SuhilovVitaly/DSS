---
description: Show the current DSS checkout, epic progress and verified remote state
allowed-tools: Read, Glob, Grep, Bash(git log *), Bash(git status *), Bash(git branch --show-current), Bash(git rev-parse *)
---

Work read-only in the selected DSS root. Verify the branch, HEAD, upstream, status and recent commit subjects. Never inspect another checkout.
Identify the epic by branch or the latest full ticket ID. Resolve cards, Done and dependencies in this checkout's DB/Board. Do not infer completion from counts alone.
Use D:/DeepSpaceSaga/artifacts/validation/status/<checkout-folder>.json only if its branch and head match Git and its timestamp is current.
Report the checkout, epic, story, current and next ticket, local changes and gates. Distinguish local HEAD and cached upstream from a verified remote SHA. If the remote cannot be checked, say so. If the epic is unclear, report Git state only.
