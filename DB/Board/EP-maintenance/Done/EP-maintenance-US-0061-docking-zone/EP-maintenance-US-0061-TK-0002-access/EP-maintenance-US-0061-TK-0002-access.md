---
epic: EP-maintenance
story: EP-maintenance-US-0061-docking-zone
ticket: EP-maintenance-US-0061-TK-0002-access
title: Сообщать радиус только для открытых станций
stage: done
approval_kind: workflow
layer: engine
depends_on: [EP-maintenance-US-0061-TK-0001-range]
files_touched: 4
serves: [AC2]
created: 2026-12-17T07:49:00Z
revision: 1
---

# Сообщать радиус только для открытых станций

## Why
[История](../EP-maintenance-US-0061-docking-zone.md), AC2. Показать игроку зону стыковки при подлёте.

## Decisions
Радиус у Авроры 200 км. Зелёный цвет плавно исчезает к границе.

## Assumptions
При отсутствии сведений о доступе заливка скрыта. Дистанция корабля до станции не ограничивает видимость зоны.

## Code context
| Файл | Область |
|---|---|
| `src/DeepSpaceSaga.Engine/SimulationEngine.cs` | Сообщать радиус только для открытых станций |
| `tests/DeepSpaceSaga.Engine.Tests/Aurora/AuroraDockTests.cs` | Проверка AC2 |
| `tests/DeepSpaceSaga.Engine.Tests/DialogueTests.cs` | Проверка AC2 |
| `tests/DeepSpaceSaga.Engine.Tests/AuthoritativeHostileAccessTests.cs` | Проверка AC2 |

## Public API after the change
Использовать ObjectMotionSnapshot.DockingRangeKm. Остальные контракты сохраняются.

## Implementation steps
SimulationEngine.cs, проекция isKnownStation и проверки TryStartNavigationCommand. Передавать DockingRangeKm из navigation.dock для известной действующей станции с доступом и допустимым пунктом рейса. Исключить базы ИИ и запреты диалога.

## Out of scope
Изменение правил Dock, физики и сохранений.

## Invariants
Состояние станции определяет движок. Выделение объектов не влияет на доступ.

## Tests
`dotnet test tests/DeepSpaceSaga.Engine.Tests -c Release --artifacts-path D:/DeepSpaceSaga/artifacts/validation/docking-zone/20261217-0749-8fa2/build -m:1 -nr:false -p:NuGetAudit=false --results-directory D:/DeepSpaceSaga/artifacts/validation/docking-zone/20261217-0749-8fa2/EngineFinal --filter "FullyQualifiedName~AuroraDockTests|FullyQualifiedName~DialogueTests|FullyQualifiedName~AuthoritativeHostileAccessTests|FullyQualifiedName~DockCommandTests" --logger "trx;LogFileName=tests.trx"`. Лимит дерева процессов 300000 мс.

## Definition of Done
AC2 покрыт указанными тестами. Сборка и git diff --check проходят.

## Self-containment check
Пути, контракт и проверки приведены выше.

## Результат
[31/32](D:/DeepSpaceSaga/artifacts/validation/docking-zone/20261217-0749-8fa2/EngineFinal/tests.trx). Подтверждены 200 км для Авроры, другой радиус из определения команды, скрытие при запрете доступа и на базах ИИ. В RawDockAndDialogueCannotBypassAiGate отказ в диалоге имеет код dialogue_start_not_allowed вместо station_access_denied. [Контрольный запуск](D:/DeepSpaceSaga/artifacts/validation/docking-zone/20261217-0749-8fa2/Baseline/tests.trx) с исходными файлами движка и его тестов дал тот же результат.
