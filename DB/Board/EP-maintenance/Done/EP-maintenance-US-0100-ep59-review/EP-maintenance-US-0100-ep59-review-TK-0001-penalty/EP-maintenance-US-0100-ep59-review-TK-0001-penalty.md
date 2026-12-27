---
epic: EP-maintenance
story: EP-maintenance-US-0100-ep59-review
ticket: EP-maintenance-US-0100-ep59-review-TK-0001-penalty
stage: done
layer: engine
depends_on: []
files_touched: 2
serves: ["AC-01"]
---
# Искать штраф по точному OfferId

[История](../../EP-maintenance-US-0100-ep59-review/EP-maintenance-US-0100-ep59-review.md) · [Исходный тикет EP-0059-US-0002-TK-0002](../../../../EP-0059-alpha-voyage/EP-0059-US-0002-penalty)

## Why

`CancellationFor` ищет штраф через `Offers.Single(t => job.OfferId.EndsWith("/" + t.Id))`. `AuroraJobsCatalog` допускает `/` в ID, поэтому при ID `cargo-pier` и `special/cargo-pier` подходят оба предложения и `Single()` бросает `InvalidOperationException`. С EP-0059 метод вызывается для каждого активного договора при построении снимка доски, так что падает снимок мира, включая загрузку такого сохранения.

## Decisions

Сопоставлять полный `OfferId` с `$"{bucket}/{o.Id}"`, где `bucket = job.AcceptedAtGameTimeMs / catalog.PeriodMs` — как в проверке сохранений `SimulationEngine.AuroraOrders.cs` (`SingleOrDefault(o => job.OfferId == $"{bucket}/{o.Id}")`). Допустим общий приватный помощник для обоих мест.

## Assumptions

Валидация сохранения уже гарантирует, что у загруженного договора ровно одно точное совпадение.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Engine/SimulationEngine.AuroraDelivery.cs` | `CancellationFor` ищет по суффиксу | Точное сопоставление OfferId |
| `src/DeepSpaceSaga.Engine/SimulationEngine.AuroraOrders.cs` | Точное сопоставление в валидации сохранения | Вынести общий помощник (по желанию) |
| `tests/DeepSpaceSaga.Engine.Tests/Alpha/Alpha5922.cs` | Тесты прогноза расторжения | Регрессионный тест с ID-суффиксами |

## Public API after the change

Без изменений.

## Implementation steps

Сначала красный тест: каталог с `cargo-pier` и `special/cargo-pier`, принять второе, построить снимок доски и расторгнуть — без исключения и с правильным штрафом. Затем исправить поиск.

## Out of scope

Запрет `/` в ID каталога.

## Invariants

Детерминизм, формат Save22, суммы штрафов штатного каталога.

## Tests

`dotnet test tests/DeepSpaceSaga.Engine.Tests --filter "FullyQualifiedName~Alpha592"`.

## Definition of Done

AC-01 подтверждён тестом, diff ограничен файлами выше, результат записан в истории.

## Self-containment check

См. Code context.

## Проверка

- AC-01. В каталоге с `cargo-pier` и `special/cargo-pier` принят второй заказ. Снимок показывает штраф 37 ₮, после расторжения из 50 ₮ осталось 13 ₮, долг нулевой.
- `dotnet test tests/DeepSpaceSaga.Engine.Tests --filter "FullyQualifiedName~Alpha592"` до исправления дал 1 падение из 4 в `CancellationFor` (несколько совпадений). После исправления прошли 4 из 4.
- TRX в `D:/DeepSpaceSaga/artifacts/validation/us0100-ep59-review/` в каталогах `20261227-211710559-tk1-red` и `20261227-211751902-tk1-green`.
