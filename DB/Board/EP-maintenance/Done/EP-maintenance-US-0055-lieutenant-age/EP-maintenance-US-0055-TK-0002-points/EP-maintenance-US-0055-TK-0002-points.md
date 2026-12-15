---
epic: EP-maintenance
story: EP-maintenance-US-0055-lieutenant-age
ticket: EP-maintenance-US-0055-TK-0002-points
title: Согласовать возраст в отладочных точках
stage: done
approval_kind: workflow
layer: engine
depends_on: [EP-maintenance-US-0055-TK-0001-profile]
files_touched: 2
serves: [AC2]
created: 2026-12-15T13:14:26.331Z
revision: 1
---

# Согласовать возраст в отладочных точках

## Why
[История](../EP-maintenance-US-0055-lieutenant-age.md), AC2. При создании нового персонажа возраст по умолчанию равен 27 годам.

## Decisions
Одно значение для редактора анкеты и отладочного перехода. Подтверждённые профили не меняются.

## Code context
| Файл | Область |
|---|---|
| `src/DeepSpaceSaga.Engine/ScenarioPointChapter.cs` | Согласовать возраст в отладочных точках |
| `tests/DeepSpaceSaga.Engine.Tests/Aurora/Ep0053Us0021Tk0002Tests.cs` | Согласовать возраст в отладочных точках |

## Public API after the change
LieutenantProfile.DefaultAge задаёт возраст новой анкеты. Формат сохранения прежний.

## Implementation steps
Согласовать возраст в отладочных точках. Проверить профиль после подтверждения.

## Out of scope
Изменение навигации.

## Invariants
Границы возраста задаёт сценарий.

## Tests
Целевые тесты EP-0053, лимит процесса 300000 мс.

## Definition of Done
AC2 подтверждён тестами.

## Self-containment check
Пути, требования и проверки указаны.

## Результат

Выполнено. [Проверки](D:/DeepSpaceSaga/artifacts/validation/lieutenant-age/1797340466330/Validation.md). Анкета и отладочные точки проверены без нативного окна.
