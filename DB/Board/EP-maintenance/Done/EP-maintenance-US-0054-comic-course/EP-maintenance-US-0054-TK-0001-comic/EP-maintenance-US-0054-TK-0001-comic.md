---
epic: EP-maintenance
story: EP-maintenance-US-0054-comic-course
ticket: EP-maintenance-US-0054-TK-0001-comic
title: Фиксировать стороны и масштаб портретов в кадрах
stage: done
approval_kind: workflow
layer: client
depends_on: []
files_touched: 4
serves: [AC1]
created: 2026-12-15T13:00:53.292Z
revision: 1
---

# Фиксировать стороны и масштаб портретов в кадрах

## Why
[История](../EP-maintenance-US-0054-comic-course.md), AC1. Капитан справа, собеседник на постоянной стороне. Масштаб персонажей сохраняется при смене говорящего и длины реплики. Линия курса до станции заканчивается на станции.

## Decisions
Сохранить действия, переходы и физику движения. Проверить представление через Skia без нативного окна.

## Code context
| Файл | Область |
|---|---|
| `src/DeepSpaceSaga.Client/UI/Screens/Dialogue/ComicPanel.cs` | Фиксировать стороны и масштаб портретов в кадрах |
| `src/DeepSpaceSaga.Client/UI/Screens/Dialogue/DialogueScreen.cs` | Фиксировать стороны и масштаб портретов в кадрах |
| `tests/DeepSpaceSaga.Client.Tests/Aurora/ComicDialogueTests.cs` | Фиксировать стороны и масштаб портретов в кадрах |
| `DB/Documentation/02-FirstRelease/Screens/Dialog.md` | Фиксировать стороны и масштаб портретов в кадрах |

## Public API after the change
Без изменений команд и формата сохранений.

## Implementation steps
Фиксировать стороны и масштаб портретов в кадрах. Проверить поведение при смене узла или цели.

## Out of scope
Перерисовка ресурсов и изменение полёта.

## Invariants
Текст принадлежит говорящему. Обычный прогноз свободного полёта остаётся доступен.

## Tests
Целевые проверки клиента и редактора, лимит процесса 300000 мс.

## Definition of Done
AC1 подтверждён тестами.

## Self-containment check
Пути, область и проверки указаны.

## Результат

Выполнено. [Отчёт и контрольные кадры](D:/DeepSpaceSaga/artifacts/validation/comic-course/1797339626735/Validation.md). Прошли 234 проверки клиента и 8 проверок редактора. Проверки отрисовки выполнены без нативного окна.
