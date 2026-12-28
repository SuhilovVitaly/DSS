---
epic: EP-maintenance
story: EP-maintenance-US-0102-ep58-review
ticket: EP-maintenance-US-0102-ep58-review-TK-0001-route-contract
stage: done
layer: contracts/engine/client
depends_on: []
files_touched: 8
serves: ["AC-01"]
---
# Привязать маршрут к договорам и проверять в Engine

[История](../../../EP-maintenance-US-0102-ep58-review/EP-maintenance-US-0102-ep58-review.md) · [EP-0058-US-0003](../../../../EP-0058-alpha-first-run/EP-0058-US-0003-journal)

## Why

`ValidateJournalDraft()` проверяет договор по последнему снимку клиента, а в Engine уходит обычный `FlightRequest` с координатами без ID договора. Engine сначала продвигает время и обрабатывает просрочки, затем исполняет команду; `StartArrival` (`SimulationEngine.GoTo.cs`) проверяет только координаты. Если срок истекает в том же шаге, договор становится `failed`, а маршрут к его координатам принимается (нарушение AC-03 EP-0058-US-0003-TK-0003).

## Decisions

- Добавить в `FlightRequest` необязательное поле со списком ID договоров маршрута (например `ImmutableArray<string> ContractIds`), не записываемое при значении по умолчанию — старые сохранения и команды читаются без изменений, версия Save22 не повышается.
- Engine при принятии приказа (до `BeginFlight`) отклоняет его, если хотя бы один привязанный договор не активен; новый код причины в `CommandReasonCodes`.
- Клиент передаёт ID договоров из `_journalStops` при старте маршрута из журнала.
- **Checkpoint:** если без повышения версии Save22 или изменения формата `FlightState` не обойтись — остановиться и сообщить.

## Assumptions

Маршруты без привязки (обычный полёт по карте) ведут себя как раньше.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Contracts/FlightContracts.cs` | `FlightRequest` без договоров | Необязательное поле ID договоров |
| `src/DeepSpaceSaga.Contracts/CommandResult.cs` | `CommandReasonCodes` | Новый код причины |
| `src/DeepSpaceSaga.Engine/SimulationEngine.FlightOrders.cs` | Принятие приказа | Проверка активности договоров |
| `src/DeepSpaceSaga.Engine/SimulationEngine.GoTo.cs` | `StartArrival` | Проверка при необходимости |
| `src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.FlightOrders.cs` | Отправка `FlightRequest` | Передать ID договоров |
| `src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.RouteEditor.cs` | `_journalStops` хранит `ContractId` | Отдать ID договоров для отправки |
| `tests/DeepSpaceSaga.Engine.Tests/Alpha/Alpha5833.cs` | Нет (новый) | Engine: просрочка в том же шаге → отказ; активный → принят; без привязки → как раньше |
| `tests/DeepSpaceSaga.Client.Tests/Alpha/Alpha5833.cs` | Опубликованная просрочка | Клиент передаёт ID договоров; JSON без поля читается |

## Public API after the change

`FlightRequest` получает необязательное поле; остальное без изменений.

## Implementation steps

Красные тесты Engine и клиента, затем Contracts → Engine → Client.

## Out of scope

Привязка обычных полётов по карте к договорам.

## Invariants

Детерминизм, совместимость чтения старых сохранений с активными полётами, тесты `Alpha583*`.

## Tests

`dotnet test tests/DeepSpaceSaga.Engine.Tests --filter "FullyQualifiedName~Alpha5833|FullyQualifiedName~FlightSave"`, затем `dotnet test tests/DeepSpaceSaga.Client.Tests --filter "FullyQualifiedName~Alpha583"`, затем `dotnet test tests/DeepSpaceSaga.Contracts.Tests --filter "FullyQualifiedName~Flight"`.

## Definition of Done

Критерий подтверждён тестом, diff ограничен файлами Code context, результат записан в истории.

## Self-containment check

См. Code context.

## Проверка

- До исправления Engine принимал просроченный приказ, клиент не отправлял ContractIds. После исправления проверены точная граница срока, просрочка в том же шаге и свободный полёт.
- Engine Alpha5833|FlightSave — 3/3 (все Alpha5833). Client Alpha583 — 14/14, включая чтение старого JSON, пропуск поля по умолчанию и восстановление FlightState. Contracts Flight — 0 совпадений.
- Save22 и структура FlightState сохранены. TRX в D:/DeepSpaceSaga/artifacts/validation/us0102-ep58-review/tk1-*/.
