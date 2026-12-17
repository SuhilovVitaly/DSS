---
epic: EP-maintenance
story: EP-maintenance-US-0054-comic-course
ticket: EP-maintenance-US-0054-TK-0004-boundary
title: Исключить прямую зависимость клиента от сборки движка
stage: done
approval_kind: workflow
layer: client
depends_on: []
files_touched: 4
serves: [AC4]
created: 2026-12-15T13:00:53.292Z
revision: 1
---

# Исключить прямую зависимость клиента от сборки движка

## Why
[История](../EP-maintenance-US-0054-comic-course.md), AC4. Капитан справа, собеседник на постоянной стороне. Масштаб персонажей сохраняется при смене говорящего и длины реплики. Линия курса до станции заканчивается на станции.

## Decisions
Три проверки Future_trajectory_projector_does_not_reference_engine проверяют всю сборку. Переадресовать выбор сценария и разбор ошибки точки через Engine.LocalClient с прежними значениями.

## Code context
| Файл | Область |
|---|---|
| `src/DeepSpaceSaga.Client/Program.cs` | Граница клиентского адаптера |
| `src/DeepSpaceSaga.Client/UI/SkiaWindow.cs` | Граница клиентского адаптера |
| `src/DeepSpaceSaga.Engine.LocalClient/ScenarioRepository.cs` | Граница клиентского адаптера |
| `src/DeepSpaceSaga.Engine.LocalClient/LocalGameSessionConnection.ScenarioPoints.cs` | Граница клиентского адаптера |

## Public API after the change
В адаптере доступны ResolvePlayableScenario и ScenarioPointFailure. Формат сохранений и команды прежние.

## Implementation steps
Исключить прямую зависимость клиента от сборки движка. Проверить поведение при смене узла или цели.

## Out of scope
Перерисовка ресурсов и изменение полёта.

## Invariants
Текст принадлежит говорящему. Обычный прогноз свободного полёта остаётся доступен.

## Tests
Целевые проверки клиента и редактора, лимит процесса 300000 мс.

## Definition of Done
AC4 подтверждён тестами.

## Self-containment check
Пути, область и проверки указаны.

## Результат

Выполнено. [Отчёт и контрольные кадры](D:/DeepSpaceSaga/artifacts/validation/comic-course/1797339626735/Validation.md). Прошли 234 проверки клиента и 8 проверок редактора. Проверки отрисовки выполнены без нативного окна.
