---
epic: EP-maintenance
story: EP-maintenance-US-0101-ep60-review
ticket: EP-maintenance-US-0101-ep60-review-TK-0002-first-visit
stage: ready
layer: engine
depends_on: []
files_touched: 3
serves: ["AC-02"]
---
# Привязать проверку первой стоянки ко времени

[История](../EP-maintenance-US-0101-ep60-review.md) · [EP-0060-US-0001](../../../EP-0060-alpha-recovery/EP-0060-US-0001-harbour)

## Why

`SimulationEngine.CanReturnToFreeport(requireFirstVisit: true)` проверяет только отсутствие `Ledger`, исходный шаттл и стоянку на `SPC-0002`; `VerifyFreeport` добавляет `runId` и `RescueIdentity`. Сохранение после продвижения времени без заказов и покупок проходит как файл первой стоянки.

## Decisions

Сверять кандидата с фактической границей первой стоянки, которую уже знает мир (время/последовательность фиксации первой стоянки, пауза). Если такой границы в сохранении нет и её нужно добавить в формат — **остановиться и сообщить** (изменение Save22 — отдельное решение).

## Assumptions

Сценарий требует ручной подмены файла профиля; штатная игра файл не перезаписывает.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Engine/SimulationEngine.AuroraOpening.cs` | Проверка без времени | Добавить временную границу |
| `src/DeepSpaceSaga.Engine.LocalClient/LocalGameSessionConnection.Freeport.cs` | `VerifyFreeport` | Сверка с границей текущего мира при необходимости |
| `tests/DeepSpaceSaga.Client.Tests/Alpha/Alpha6012.cs` | `LaterSaveCannotForgeOrigin` — подмена после заказа | Отрицательный тест: время продвинуто без операций |

## Public API after the change

Без изменений.

## Implementation steps

Красный тест рядом с `LaterSaveCannotForgeOrigin`, затем проверка.

## Out of scope

Формат сохранения.

## Invariants

Штатный возврат к первой стоянке (`Alpha6012`, `Alpha6014`) продолжает работать.

## Tests

`dotnet test tests/DeepSpaceSaga.Client.Tests --filter "FullyQualifiedName~Alpha6012|FullyQualifiedName~Alpha6014"`.

## Definition of Done

Критерий подтверждён тестом, diff ограничен файлами Code context, результат записан в истории.

## Self-containment check

См. Code context.
