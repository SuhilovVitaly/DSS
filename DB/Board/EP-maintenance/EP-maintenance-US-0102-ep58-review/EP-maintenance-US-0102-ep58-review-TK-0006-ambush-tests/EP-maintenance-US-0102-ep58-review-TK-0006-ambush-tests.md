---
epic: EP-maintenance
story: EP-maintenance-US-0102-ep58-review
ticket: EP-maintenance-US-0102-ep58-review-TK-0006-ambush-tests
stage: ready
layer: client
depends_on: ["EP-maintenance-US-0102-ep58-review-TK-0003-loss-results"]
files_touched: 2
serves: ["AC-06"]
---
# Проверить исход засады через экран

[История](../EP-maintenance-US-0102-ep58-review.md) · [EP-0058-US-0001](../../../EP-0058-alpha-first-run/EP-0058-US-0001-ambush)

## Why

`Alpha5813.OneCaptiveAfterRetry` повторяет команду прямо в Engine, `Alpha5814.BaseUnaffected` подставляет фиктивный `battleId`, `LegacyLoss` подменяет версию сценария в объекте. Двойной Enter на экране итогов, восстановленный итог и настоящий бой у базы не проверены.

## Decisions

Интеграционные тесты через `BattleResultsScreen` / `TacticalBattleFlow` / восстановление после загрузки. Если нужен тестовый шов в production-файле — остановиться и сообщить.

## Assumptions

Есть образцы сборки экрана итогов в тестах `PostbattleResults`.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `tests/DeepSpaceSaga.Client.Tests/Alpha/Alpha5813.cs` | Повтор в Engine | Двойной Enter через экран; восстановленный итог |
| `tests/DeepSpaceSaga.Client.Tests/Alpha/Alpha5814.cs` | Фиктивный battleId | Настоящий бой у базы |

## Public API after the change

Без изменений.

## Implementation steps

Тесты; проверить чувствительность временной поломкой (не коммитить).

## Out of scope

Production-код.

## Invariants

Тесты `Alpha581*`.

## Tests

`dotnet test tests/DeepSpaceSaga.Client.Tests --filter "FullyQualifiedName~Alpha581"`.

## Definition of Done

Критерий подтверждён тестом, diff ограничен файлами Code context, результат записан в истории.

## Self-containment check

См. Code context.
