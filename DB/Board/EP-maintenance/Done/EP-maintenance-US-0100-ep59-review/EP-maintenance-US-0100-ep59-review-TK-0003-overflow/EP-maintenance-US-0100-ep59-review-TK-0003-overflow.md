---
epic: EP-maintenance
story: EP-maintenance-US-0100-ep59-review
ticket: EP-maintenance-US-0100-ep59-review-TK-0003-overflow
stage: done
layer: engine
depends_on: []
files_touched: 2
serves: ["AC-03"]
---
# Возвращать null при переполнении оценки маяка

[История](../../EP-maintenance-US-0100-ep59-review/EP-maintenance-US-0100-ep59-review.md) · [Исходный тикет EP-0059-US-0005-TK-0002](../../../../EP-0059-alpha-voyage/EP-0059-US-0005-return-range)

## Why

`SimulationEngine.EstimateBeaconRange` проверяет `double.IsFinite`, затем делает `(decimal)toCenter` и `first + (decimal)toPort`. При значениях больше диапазона `decimal` (≈7.9e28) или при переполнении суммы бросается `OverflowException`, хотя TK-0002 требует `null`, когда расчёт недоступен.

## Decisions

Перед приведением проверять диапазон `decimal` (или ловить `OverflowException` только вокруг приведения и сложения) и возвращать `null`.

## Assumptions

В штатной геометрии значения далеко от предела; поведение для них не меняется.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Engine/SimulationEngine.BeaconRange.cs` | Приведение без защиты | Возврат `null` при переполнении |
| `tests/DeepSpaceSaga.Engine.Tests/Alpha/Alpha5952.cs` | Тесты оценки маяка | Граничные тесты `1e30` и переполнения суммы |

## Public API after the change

Без изменений.

## Implementation steps

Красный тест `EstimateBeaconRange(1e30, 1064, 20, 56m, false)` и случай переполнения суммы → `null`. Затем правка.

## Out of scope

Другие оценки топлива.

## Invariants

Значения штатных тестов `Alpha5952`.

## Tests

`dotnet test tests/DeepSpaceSaga.Engine.Tests --filter "FullyQualifiedName~Alpha5952"`.

## Definition of Done

AC-03 подтверждён тестом, diff ограничен файлами выше, результат записан в истории.

## Self-containment check

См. Code context.

## Проверка

- AC-03. Приведение каждого плеча со значением `1e30` и сложение `4e28 + 4e28` теперь дают недоступную оценку. Обработка `OverflowException` ограничена приведением и суммой.
- `dotnet test tests/DeepSpaceSaga.Engine.Tests --filter "FullyQualifiedName~Alpha5952"` до исправления дал 3 падения из 7 с переполнением. После прошли 7 из 7, включая движение и повторную загрузку.
- TRX в `D:/DeepSpaceSaga/artifacts/validation/us0100-ep59-review/` в каталогах `20261227-212126220-tk3-red` и `20261227-212150725-tk3-green`.
