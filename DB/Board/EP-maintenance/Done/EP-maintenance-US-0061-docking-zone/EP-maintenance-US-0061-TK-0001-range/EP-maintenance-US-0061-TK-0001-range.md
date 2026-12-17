---
epic: EP-maintenance
story: EP-maintenance-US-0061-docking-zone
ticket: EP-maintenance-US-0061-TK-0001-range
title: Передавать доступный радиус стыковки
stage: done
approval_kind: workflow
layer: contracts
depends_on: []
files_touched: 2
serves: [AC1]
created: 2026-12-17T07:49:00Z
revision: 1
---

# Передавать доступный радиус стыковки

## Why
[История](../EP-maintenance-US-0061-docking-zone.md), AC1. Показать игроку зону стыковки при подлёте.

## Decisions
Радиус у Авроры 200 км. Зелёный цвет плавно исчезает к границе.

## Assumptions
При отсутствии сведений о доступе заливка скрыта. Дистанция корабля до станции не ограничивает видимость зоны.

## Code context
| Файл | Область |
|---|---|
| `src/DeepSpaceSaga.Contracts/ObjectMotionSnapshot.cs` | Передавать доступный радиус стыковки |
| `tests/DeepSpaceSaga.Contracts.Tests/DockingRangeTests.cs` | Проверка AC1 |

## Public API after the change
Добавить ObjectMotionSnapshot.DockingRangeKm без изменения конструктора.

## Implementation steps
ObjectMotionSnapshot.cs, свойство DockOperatorPortraitImage. Добавить необязательное double? DockingRangeKm в километрах с именем dockingRangeKm. При null поле отсутствует в JSON.

## Out of scope
Изменение правил Dock, физики и сохранений.

## Invariants
Состояние станции определяет движок. Выделение объектов не влияет на доступ.

## Tests
`dotnet test tests/DeepSpaceSaga.Contracts.Tests -c Release --artifacts-path D:/DeepSpaceSaga/artifacts/validation/docking-zone/20261217-0749-8fa2/build -m:1 -nr:false -p:NuGetAudit=false --results-directory D:/DeepSpaceSaga/artifacts/validation/docking-zone/20261217-0749-8fa2/Contracts --filter "FullyQualifiedName~DockingRangeTests" --logger "trx;LogFileName=tests.trx"`. Лимит дерева процессов 300000 мс.

## Definition of Done
AC1 покрыт указанными тестами. Сборка и git diff --check проходят.

## Self-containment check
Пути, контракт и проверки приведены выше.

## Результат
[1/1](D:/DeepSpaceSaga/artifacts/validation/docking-zone/20261217-0749-8fa2/Contracts/tests.trx). Снимок без поля читается. Радиус известной станции сохраняется в JSON.
