---
epic: EP-maintenance
story: EP-maintenance-US-0061-docking-zone
ticket: EP-maintenance-US-0061-TK-0003-gradient
title: Показать зелёную зону на карте
stage: done
approval_kind: workflow
layer: client
depends_on: [EP-maintenance-US-0061-TK-0002-access]
files_touched: 3
serves: [AC3]
created: 2026-12-17T07:49:00Z
revision: 1
---

# Показать зелёную зону на карте

## Why
[История](../EP-maintenance-US-0061-docking-zone.md), AC3. Показать игроку зону стыковки при подлёте.

## Decisions
Радиус у Авроры 200 км. Зелёный цвет плавно исчезает к границе.

## Assumptions
При отсутствии сведений о доступе заливка скрыта. Дистанция корабля до станции не ограничивает видимость зоны.

## Code context
| Файл | Область |
|---|---|
| `src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.cs` | Показать зелёную зону на карте |
| `src/DeepSpaceSaga.Client/UI/Screens/GameSession/TacticalMapDepthRenderer.cs` | Показать зелёную зону на карте |
| `tests/DeepSpaceSaga.Client.Tests/DockingZoneTests.cs` | Проверка AC3 |

## Public API after the change
Использовать ObjectMotionSnapshot.DockingRangeKm. Остальные контракты сохраняются.

## Implementation steps
GameSessionScreen.Render и TacticalMapDepthRenderer.DrawStationToken. Под траекториями и маркерами нарисовать круг с радиальным градиентом. Пересчитывать радиус из км в пиксели камеры. Проверить край, масштаб, независимость от выделения и скрытие при стыковке.

## Out of scope
Изменение правил Dock, физики и сохранений.

## Invariants
Состояние станции определяет движок. Выделение объектов не влияет на доступ.

## Tests
`dotnet test tests/DeepSpaceSaga.Client.Tests -c Release --artifacts-path D:/DeepSpaceSaga/artifacts/validation/docking-zone/20261217-0749-8fa2/build -m:1 -nr:false -p:NuGetAudit=false --results-directory D:/DeepSpaceSaga/artifacts/validation/docking-zone/20261217-0749-8fa2/ClientFinal --filter "FullyQualifiedName~DockingZoneTests|FullyQualifiedName~TrajectoryViewportTests|FullyQualifiedName~AuroraDockHintTests|FullyQualifiedName~Ep0053Us0008Tk0004Tests|FullyQualifiedName~TacticalMapSnapshotTests" --logger "trx;LogFileName=tests.trx"`. Лимит дерева процессов 300000 мс.

## Definition of Done
AC3 покрыт указанными тестами. Сборка и git diff --check проходят.

## Self-containment check
Пути, контракт и проверки приведены выше.

## Результат
[60/60](D:/DeepSpaceSaga/artifacts/validation/docking-zone/20261217-0749-8fa2/ClientFinal/tests.trx). На [кадре Skia](D:/DeepSpaceSaga/artifacts/validation/docking-zone/20261217-0749-8fa2/zone.png) видна зона при выбранном Rescue. Проверены прозрачность к краю, привязка курса, масштаб, частичная видимость и скрытие после стыковки. Нативное окно не запускалось.
