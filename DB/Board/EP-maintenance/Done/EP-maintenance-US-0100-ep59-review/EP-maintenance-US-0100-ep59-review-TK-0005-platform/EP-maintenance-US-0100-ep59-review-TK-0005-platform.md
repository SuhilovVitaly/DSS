---
epic: EP-maintenance
story: EP-maintenance-US-0100-ep59-review
ticket: EP-maintenance-US-0100-ep59-review-TK-0005-platform
stage: done
layer: client
depends_on: []
files_touched: 1
serves: ["AC-05"]
---
# Воспроизвести смену платформы до перерисовки

[История](../../EP-maintenance-US-0100-ep59-review/EP-maintenance-US-0100-ep59-review.md) · [Исходный тикет EP-0059-US-0003-TK-0005](../../../../EP-0059-alpha-voyage/EP-0059-US-0003-kit)

## Why

`Alpha5934.DifferentPlatformRequiresNewQuote` проверяет только `ChapterStoreView.Matches`. Исправление устаревших обработчиков (`_buttons.Clear()` в обработчике мыши `AuroraShopScreen`) этим тестом не защищено.

## Decisions

Тест уровня экрана: последовательность реальных событий без кадра между ними. Если нужен тестовый шов в `AuroraShopScreen.cs`, остановиться и сообщить.

## Assumptions

Экран можно собрать в тесте так же, как в соседних тестах `Alpha5934`.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `tests/DeepSpaceSaga.Client.Tests/Alpha/Alpha5934.cs` | Тест через `Matches` | Тест через события экрана |

## Public API after the change

Без изменений.

## Implementation steps

1. Модуль установлен на первой платформе.
2. Выбрать вторую платформу, до перерисовки нажать «замена», затем подтвердить.
3. Команда для первой платформы не создана.
4. Убедиться, что тест падает без `_buttons.Clear()` (временно, не коммитить).

## Out of scope

Изменение поведения экрана.

## Invariants

Существующие тесты `Alpha5934`.

## Tests

`dotnet test tests/DeepSpaceSaga.Client.Tests --filter "FullyQualifiedName~Alpha5934"`.

## Definition of Done

AC-05 подтверждён, diff ограничен файлом выше, результат записан в истории.

## Self-containment check

См. Code context.

## Проверка

- AC-05. На экране магазина до перерисовки после выбора второй платформы один или два клика по прежней кнопке замены не создают устаревшего предложения и не отправляют команду. После перерисовки и подтверждения уходит только установка на вторую платформу. Без смены платформы тот же путь подтверждает замену на первой.
- `dotnet test tests/DeepSpaceSaga.Client.Tests --filter "FullyQualifiedName~Alpha5934"` с временным восстановлением очищенных обработчиков из теста воспроизвёл отсутствие эффекта `_buttons.Clear()` без изменения экрана. Упали 2 из 8 проверок (`Store.stale` и отправка `Replace` для `platform-1`). После удаления имитации прошли 8 из 8.
- TRX в `D:/DeepSpaceSaga/artifacts/validation/us0100-ep59-review/` в каталогах `20261227-212423532-tk5-stale` и `20261227-212455789-tk5-green`.
