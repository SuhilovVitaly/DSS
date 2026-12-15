---
epic: EP-maintenance
story: EP-maintenance-US-0055-lieutenant-age
ticket: EP-maintenance-US-0055-TK-0001-profile
title: Заполнить возраст лейтенанта с возможностью замены
stage: done
approval_kind: workflow
layer: client
depends_on: []
files_touched: 4
serves: [AC1]
created: 2026-12-15T13:14:26.330Z
revision: 1
---

# Заполнить возраст лейтенанта с возможностью замены

## Why
[История](../EP-maintenance-US-0055-lieutenant-age.md), AC1. При создании нового персонажа возраст по умолчанию равен 27 годам.

## Decisions
Одно значение для редактора анкеты и отладочного перехода. Подтверждённые профили не меняются.

## Code context
| Файл | Область |
|---|---|
| `src/DeepSpaceSaga.Contracts/LieutenantProfile.cs` | Заполнить возраст лейтенанта с возможностью замены |
| `src/DeepSpaceSaga.Client/UI/Screens/Dialogue/LieutenantForm.cs` | Заполнить возраст лейтенанта с возможностью замены |
| `tests/DeepSpaceSaga.Client.Tests/Aurora/Ep0053Us0007Tk0004Tests.cs` | Заполнить возраст лейтенанта с возможностью замены |
| `DB/Documentation/02-FirstRelease/Screens/Dialog.md` | Заполнить возраст лейтенанта с возможностью замены |

## Public API after the change
LieutenantProfile.DefaultAge задаёт возраст новой анкеты. Формат сохранения прежний.

## Implementation steps
Заполнить возраст лейтенанта с возможностью замены. Проверить профиль после подтверждения.

## Out of scope
Изменение навигации.

## Invariants
Границы возраста задаёт сценарий.

## Tests
Целевые тесты EP-0053, лимит процесса 300000 мс.

## Definition of Done
AC1 подтверждён тестами.

## Self-containment check
Пути, требования и проверки указаны.

## Результат

Выполнено. [Проверки](D:/DeepSpaceSaga/artifacts/validation/lieutenant-age/1797340466330/Validation.md). Анкета и отладочные точки проверены без нативного окна.
