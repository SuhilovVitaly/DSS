---
epic: EP-0050-scenario-content
story: EP-0050-US-0003-local-assets
ticket: EP-0050-US-0003-TK-0006-continue-slot
title: Чтение контрольной точки как сохранения
stage: implemented
approval_kind: workflow
layer: client
depends_on: [EP-0050-US-0003-TK-0005-story-views]
files_touched: 1
serves: [AC-01]
---

# Чтение контрольной точки как сохранения

## Why

[AC-01](../EP-0050-US-0003-local-assets.md). На aba60f83 три случая EP-0043 в D:/DeepSpaceSaga/artifacts/validation/ep-0050/20261212-01a2697f/us3-Client/us3-Client.trx читали слот как исходный сценарий. Формат 22 намеренно не разрешает контекст в исходном мире.

## Decisions

Отдельное исправление после aba60f838eae2ee2a84a9b16f5269f446feb9d1c по разделу 3 промта.

## Assumptions

Сохранить прежние проверки и их критерии.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `tests/DeepSpaceSaga.Client.Tests/DemoEp0043Us0002Tk0004Tests.cs` | См. воспроизведение | Указать режим чтения слота, проверить владельца и сохранить все прежние ожидания |

## Public API after the change

Без изменений.

## Implementation steps

Указать режим чтения слота, проверить владельца и сохранить все прежние ожидания

## Out of scope

Несвязанные изменения поведения.

## Invariants

Сохранить независимые проверки исходных данных.

## Tests

DemoEp0043Us0002Tk0004Tests и полный набор US-0003. Лимит 300000 мс. TRX в validation.

## Definition of Done

Воспроизведение устранено. Повторены проверки истории.

## Self-containment check

Источники и тесты доступны в checkout.

## Реализация

Три места чтения продолжения переведены на тот же режим проверки версии, что и штатный загрузчик. Дополнительно сверяется владелец. Проверены вызовы в EngineContentLoader и SaveSlotRepository, изменения там не требуются.

Сборка Debug, dotnet format whitespace для затронутых C# и git diff --cached --check. Тесты NOT RUN до проверки US-0003 по разделу Tests. [Реестр](../../Execution.md).
