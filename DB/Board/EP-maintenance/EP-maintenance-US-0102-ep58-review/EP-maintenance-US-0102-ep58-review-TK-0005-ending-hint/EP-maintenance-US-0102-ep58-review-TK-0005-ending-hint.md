---
epic: EP-maintenance
story: EP-maintenance-US-0102-ep58-review
ticket: EP-maintenance-US-0102-ep58-review-TK-0005-ending-hint
stage: ready
layer: client
depends_on: []
files_touched: 2
serves: ["AC-05"]
---
# Показывать действие журнала после главы

[История](../EP-maintenance-US-0102-ep58-review.md) · [EP-0058-US-0004](../../../EP-0058-alpha-first-run/EP-0058-US-0004-ending)

## Why

После `ChapterComplete` заголовок журнала занят итогом альфы, а строка текущего действия в `AuroraShopScreen.cs` выводится только при `next.Job != null`. Для `return` (`PaidThisTrip`), `choose` и `restock` `ChapterAction` возвращает `Job == null` — подсказка пропадает.

## Decisions

После главы выводить отдельную строку текущего действия, включая действия без договора; существующие ключи локали.

## Assumptions

Нужные ключи текста уже есть; если нужен новый ключ — допустимо добавить его в обе локали AuroraV2 (RU/EN) с паритетом.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Client/UI/Screens/Station/AuroraShopScreen.cs` | Подсказка только с договором | Строка действия после главы |
| `src/DeepSpaceSaga.Client/Scenarios/AuroraV2/Locale/Russian.json` | Ключи журнала | Новый ключ при необходимости |
| `src/DeepSpaceSaga.Client/Scenarios/AuroraV2/Locale/English.json` | Ключи журнала | Новый ключ при необходимости |
| `tests/DeepSpaceSaga.Client.Tests/Alpha/Alpha5842.cs` | Тесты финала | `return`/`choose`/`restock` после главы |

## Public API after the change

Без изменений.

## Implementation steps

Красный тест, затем исправление.

## Out of scope

Итоговый заголовок альфы.

## Invariants

Вёрстка при 150 %, тесты `Alpha584*`.

## Tests

`dotnet test tests/DeepSpaceSaga.Client.Tests --filter "FullyQualifiedName~Alpha584"`.

## Definition of Done

Критерий подтверждён тестом, diff ограничен файлами Code context, результат записан в истории.

## Self-containment check

См. Code context.
