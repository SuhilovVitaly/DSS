---
epic: EP-maintenance
story: EP-maintenance-US-0054-comic-course
ticket: EP-maintenance-US-0054-TK-0002-preview
title: Согласовать предпросмотр и подписи редактора
stage: done
approval_kind: workflow
layer: client
depends_on: []
files_touched: 3
serves: [AC2]
created: 2026-12-15T13:00:53.292Z
revision: 1
---

# Согласовать предпросмотр и подписи редактора

## Why
[История](../EP-maintenance-US-0054-comic-course.md), AC2. Капитан справа, собеседник на постоянной стороне. Масштаб персонажей сохраняется при смене говорящего и длины реплики. Линия курса до станции заканчивается на станции.

## Decisions
Сохранить действия, переходы и физику движения. Проверить представление через Skia без нативного окна.

## Code context
| Файл | Область |
|---|---|
| `tools/DeepSpaceSaga.DialogueEditor/ScenePreview.cs` | Согласовать предпросмотр и подписи редактора |
| `tools/DeepSpaceSaga.DialogueEditor/Inspector.html` | Согласовать предпросмотр и подписи редактора |
| `tools/DeepSpaceSaga.DialogueEditor.Tests/Aurora/ComicEditorTests.cs` | Согласовать предпросмотр и подписи редактора |

## Public API after the change
Без изменений команд и формата сохранений.

## Implementation steps
Согласовать предпросмотр и подписи редактора. Проверить поведение при смене узла или цели.

## Out of scope
Перерисовка ресурсов и изменение полёта.

## Invariants
Текст принадлежит говорящему. Обычный прогноз свободного полёта остаётся доступен.

## Tests
Целевые проверки клиента и редактора, лимит процесса 300000 мс.

## Definition of Done
AC2 подтверждён тестами.

## Self-containment check
Пути, область и проверки указаны.

## Результат

Выполнено. [Отчёт и контрольные кадры](D:/DeepSpaceSaga/artifacts/validation/comic-course/1797339626735/Validation.md). Прошли 234 проверки клиента и 8 проверок редактора. Проверки отрисовки выполнены без нативного окна.
