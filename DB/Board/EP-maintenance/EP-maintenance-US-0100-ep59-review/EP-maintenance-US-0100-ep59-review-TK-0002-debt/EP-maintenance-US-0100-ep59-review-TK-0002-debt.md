---
epic: EP-maintenance
story: EP-maintenance-US-0100-ep59-review
ticket: EP-maintenance-US-0100-ep59-review-TK-0002-debt
stage: ready
layer: client
depends_on: []
files_touched: 4
serves: ["AC-02"]
---
# Учесть долг в подписи чистого дохода заказа

[История](../EP-maintenance-US-0100-ep59-review.md) · [Исходный тикет EP-0059-US-0001-TK-0004](../../../EP-0059-alpha-voyage/EP-0059-US-0001-shared-trip)

## Why

Карточка доступного заказа показывает `Job.net` = `payout - refill` (`SimulationEngine.AuroraOrders.cs`, оценка предложения), а общая оценка после принятия (`QuoteTrip`) вычитает удержание долга. При долге 25 ₮, выплате 300 ₮ и пополнении 50 ₮ игрок видит 250 ₮ до принятия и 225 ₮ после.

## Decisions

Оценка отдельного предложения остаётся независимой (так описано в документации EP-0059), Engine не меняется. Когда `Debt > 0`, клиент помечает значение как «до погашения долга» (отдельный ключ локали) либо показывает удержание рядом — выбрать один вариант, без новых чисел в Engine.

## Assumptions

Долг доступен клиенту в снимке доски (`StationJobsSnapshot.Debt`).

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Client/UI/Screens/Station/AuroraShopScreen.cs` | Строка с `Job.net` у карточки заказа | Пометка при ненулевом долге |
| `src/DeepSpaceSaga.Client/Scenarios/AuroraV2/Locale/Russian.json` | `Aurora.Job.net` = «Чистыми» | Новый ключ |
| `src/DeepSpaceSaga.Client/Scenarios/AuroraV2/Locale/English.json` | `Aurora.Job.net` = «Net» | Новый ключ |
| `tests/DeepSpaceSaga.Client.Tests/Alpha/Alpha5914.cs` | Тесты общей оценки рейса | Тест подписи при долге и без него |

## Public API after the change

Без изменений.

## Implementation steps

Красный тест: при долге карточка содержит пометку о долге, без долга — прежний текст. Затем правка экрана и локалей.

## Out of scope

Изменение формулы оценки в Engine.

## Invariants

Паритет плейсхолдеров RU/EN, вёрстка при 150 % масштабе.

## Tests

`dotnet test tests/DeepSpaceSaga.Client.Tests --filter "FullyQualifiedName~Alpha591"`.

## Definition of Done

AC-02 подтверждён тестом, diff ограничен файлами выше, результат записан в истории.

## Self-containment check

См. Code context.
