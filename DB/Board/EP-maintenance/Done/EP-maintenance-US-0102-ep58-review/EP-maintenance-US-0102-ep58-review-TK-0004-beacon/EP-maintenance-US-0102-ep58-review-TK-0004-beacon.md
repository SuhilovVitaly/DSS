---
epic: EP-maintenance
story: EP-maintenance-US-0102-ep58-review
ticket: EP-maintenance-US-0102-ep58-review-TK-0004-beacon
stage: done
layer: client
depends_on: ["EP-maintenance-US-0102-ep58-review-TK-0002-edit-route"]
files_touched: 2
serves: ["AC-04"]
---
# Разрешить известный маяк без сканера в маршруте

[История](../../../EP-maintenance-US-0102-ep58-review/EP-maintenance-US-0102-ep58-review.md) · [EP-0058-US-0003](../../../../EP-0058-alpha-first-run/EP-0058-US-0003-journal)

## Why

Карта позволяет выбрать известный маяк без сканера, Engine (`SimulationEngine.AuroraDelivery.cs`) разрешает к нему навигацию, но `CurrentCourse()` в `src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.RouteEditor.cs` считает маяк допустимым только при `WreckScan { ModuleId: not null, Blocker: "distance" }`. Добавление маяка 17b на шаттле без сканера сбрасывает весь черновик и требует вернуться в журнал.

## Decisions

Разделить доступность точки маршрута (маяк известен) и доступность сканирования (нужен сканер). `CurrentCourse` для маяка проверяет только первое.

## Assumptions

Правило «известен» уже есть в снимке; если его нет на клиенте — остановиться и сообщить.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.RouteEditor.cs` | `CurrentCourse` требует сканер | Маяк допустим без сканера |
| `tests/DeepSpaceSaga.Client.Tests/Alpha/Alpha5835.cs` | Тесты маршрута | Маяк без сканера не сбрасывает черновик |

## Public API after the change

Без изменений.

## Implementation steps

Красный тест, затем исправление.

## Out of scope

Правила сканирования.

## Invariants

Тесты `Alpha583*`, `Alpha595*`.

## Tests

`dotnet test tests/DeepSpaceSaga.Client.Tests --filter "FullyQualifiedName~Alpha583|FullyQualifiedName~Alpha595"`.

## Definition of Done

Критерий подтверждён тестом, diff ограничен файлами Code context, результат записан в истории.

## Self-containment check

См. Code context.

## Проверка

- До исправления добавление 17b сбрасывало черновик. После исправления сохраняются маяк и договор, неизвестная точка отклоняется, сканирование без модуля недоступно.
- Client Alpha583|Alpha595 — 25/25. TRX в D:/DeepSpaceSaga/artifacts/validation/us0102-ep58-review/tk4-green-Client-20261228-083251062/.
