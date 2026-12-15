---
epic: EP-maintenance
story: EP-maintenance-US-0054-comic-course
ticket: EP-maintenance-US-0054-TK-0003-station
title: Завершать видимое продолжение курса у станции
stage: done
approval_kind: workflow
layer: client
depends_on: []
files_touched: 4
serves: [AC3]
created: 2026-12-15T13:00:53.292Z
revision: 1
---

# Завершать видимое продолжение курса у станции

## Why
[История](../EP-maintenance-US-0054-comic-course.md), AC3. Капитан справа, собеседник на постоянной стороне. Масштаб персонажей сохраняется при смене говорящего и длины реплики. Линия курса до станции заканчивается на станции.

## Decisions
Сохранить действия, переходы и физику движения. Проверить представление через Skia без нативного окна.

## Code context
| Файл | Область |
|---|---|
| `src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.cs` | Завершать видимое продолжение курса у станции |
| `src/DeepSpaceSaga.Client/UI/Screens/GameSession/TrajectoryViewportGeometry.cs` | Завершать видимое продолжение курса у станции |
| `tests/DeepSpaceSaga.Client.Tests/TrajectoryViewportTests.cs` | Завершать видимое продолжение курса у станции |
| `tests/DeepSpaceSaga.Client.Tests/Aurora/Ep0053Us0008Tk0004Tests.cs` | Завершать видимое продолжение курса у станции |

## Public API after the change
Без изменений команд и формата сохранений.

## Implementation steps
Завершать видимое продолжение курса у станции. Проверить поведение при смене узла или цели.

## Out of scope
Перерисовка ресурсов и изменение полёта.

## Invariants
Текст принадлежит говорящему. Обычный прогноз свободного полёта остаётся доступен.

## Tests
Целевые проверки клиента и редактора, лимит процесса 300000 мс.

## Definition of Done
AC3 подтверждён тестами.

## Self-containment check
Пути, область и проверки указаны.

## Результат

Выполнено. [Отчёт и контрольные кадры](D:/DeepSpaceSaga/artifacts/validation/comic-course/1797339626735/Validation.md). Прошли 234 проверки клиента и 8 проверок редактора. Проверки отрисовки выполнены без нативного окна.
