---
epic: EP-maintenance
story: EP-maintenance-US-0100-ep59-review
ticket: EP-maintenance-US-0100-ep59-review-TK-0004-cancel-input
stage: done
layer: client
depends_on: []
files_touched: 1
serves: ["AC-04"]
---
# Проверить Escape и двойной клик расторжения на экране

[История](../../EP-maintenance-US-0100-ep59-review/EP-maintenance-US-0100-ep59-review.md) · [Исходные тикеты EP-0059-US-0002-TK-0004/TK-0005](../../../../EP-0059-alpha-voyage/EP-0059-US-0002-penalty)

## Why

`Alpha5924` проверяет `CancelOrderPrompt.Back()`, повторный `Confirm()` и геометрию кнопок, но не путь ввода `AuroraShopScreen` (`OnKeyDown`, обработка мыши). Поломка Escape на экране не роняет ни один тест.

## Decisions

Тест уровня экрана с контролируемым ответом сессии и счётчиком реально отправленных команд. Если для этого нужен тестовый шов в `AuroraShopScreen.cs`, остановиться и сообщить — файл не входит в allowlist.

## Assumptions

Существующие тесты экрана (`Alpha5923`, `Alpha5934`) дают образец сборки экрана с фейковой сессией.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `tests/DeepSpaceSaga.Client.Tests/Alpha/Alpha5924.cs` | Тесты prompt без экрана | Тесты Escape и двойного клика через экран |

## Public API after the change

Без изменений.

## Implementation steps

1. Открыть подтверждение расторжения, Escape → окно закрыто, журнал открыт, команд 0.
2. Двойной клик подтверждения с квитанцией между нажатиями → ровно одна команда.
3. Убедиться, что тест падает, если временно отключить обработку Escape (не коммитить).

## Out of scope

Изменение поведения экрана.

## Invariants

Существующие тесты `Alpha5924`.

## Tests

`dotnet test tests/DeepSpaceSaga.Client.Tests --filter "FullyQualifiedName~Alpha5924"`.

## Definition of Done

AC-04 подтверждён, diff ограничен файлом выше, результат записан в истории.

## Self-containment check

См. Code context.

## Проверка

- AC-04. Тест рендерит журнал в Skia, открывает подтверждение мышью и считает вызовы тестового подключения через `GameSessionHandle`. Escape оставляет журнал открытым, клик по прежней кнопке не отправляет команду. При двойном клике между нажатиями обработаны квитанция и снимок ревизии 4. Отправлена одна команда с ожидаемым штрафом.
- `dotnet test tests/DeepSpaceSaga.Client.Tests --filter "FullyQualifiedName~Alpha5924"` с временной заменой первого Escape на Enter в тесте дал 1 падение из 6 (лишняя команда). С Escape прошли 6 из 6. Исходники экрана не менялись.
- TRX в `D:/DeepSpaceSaga/artifacts/validation/us0100-ep59-review/` в каталогах `20261227-212249420-tk4-noescape` и `20261227-212323809-tk4-green`.
