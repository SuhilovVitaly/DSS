---
epic: EP-0049-aurora-sabotage
story: EP-0049-US-0004-captain-survives
ticket: EP-0049-US-0004-TK-0005-map-order
title: Устранить привязку приказов к прежнему двигателю
stage: implemented
approval_kind: workflow
layer: client
depends_on: [EP-0049-US-0004-TK-0004-camera-reset]
files_touched: 2
serves: [AC-02]
---

# Устранить привязку приказов к прежнему двигателю

## Why

[AC-02](../EP-0049-US-0004-captain-survives.md). Ctrl+щелчок отправлял фиксированный ID двигателя носителя. При отказе записи можно было вызвать запрещённую команду из карты.

## Decisions

Отдельное исправление после 1aaa1bca0d4d4c66f1ddee0a31cd42fecf9bfd5d по разделу 3 промта.

## Assumptions

Сохранить прежние проверки и их критерии.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.cs` | См. воспроизведение | Брать модуль из актуального снимка и закрывать ввод карты в Pending и Failed, оставляя Esc. |
| `tests/DeepSpaceSaga.Client.Tests/Aurora/Ep0049Us0004Tk0004Tests.cs` | См. воспроизведение | Брать модуль из актуального снимка и закрывать ввод карты в Pending и Failed, оставляя Esc. |

## Public API after the change

Без изменений.

## Implementation steps

Брать модуль из актуального снимка и закрывать ввод карты в Pending и Failed, оставляя Esc.

## Out of scope

Несвязанные изменения поведения.

## Invariants

Сохранить независимые проверки исходных данных.

## Tests

Ep0049Us0004Tk0004Tests.FirstOrder. Лимит 300000 мс. TRX в validation.

## Definition of Done

Воспроизведение устранено. Повторены проверки истории.

## Self-containment check

Источники и тесты доступны в checkout.

## Реализация

Для Ctrl+щелчка и приказов выбран реальный двигатель. Пока запись не завершена, карта принимает Esc для восстановления.

Сборка Debug, dotnet format whitespace для затронутых C# и git diff --cached --check. Тесты NOT RUN до проверки US-0004 по разделу Tests. [Реестр](../../Execution.md).
