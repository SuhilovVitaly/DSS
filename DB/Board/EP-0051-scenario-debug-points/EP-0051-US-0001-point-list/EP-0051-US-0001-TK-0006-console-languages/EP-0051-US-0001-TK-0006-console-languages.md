---
epic: EP-0051-scenario-debug-points
story: EP-0051-US-0001-point-list
ticket: EP-0051-US-0001-TK-0006-console-languages
title: Использовать имена языков клиента
stage: implemented
approval_kind: workflow
layer: client
depends_on: [EP-0051-US-0001-TK-0005-confirmed-choice]
files_touched: 1
serves: [AC-02]
---

# Использовать имена языков клиента

## Why

[AC-02](../EP-0051-US-0001-point-list.md). us1-Client не нашёл тестовую локаль ru.

## Decisions

Отдельное исправление после c39fb3bd23fa3f362c1921c7b4d0b3a4e28c73e6 по разделу 3 промта.

## Assumptions

Сохранить прежние проверки и их критерии.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `tests/DeepSpaceSaga.Client.Tests/Ep0051Us0001Tk0004Tests.cs` | См. воспроизведение | Проверить подписи на Russian и English через штатный загрузчик. |

## Public API after the change

Без изменений.

## Implementation steps

Проверить подписи на Russian и English через штатный загрузчик.

## Out of scope

Несвязанные изменения поведения.

## Invariants

Сохранить независимые проверки исходных данных.

## Tests

ListInConsole. Лимит 300000 мс. TRX в validation.

## Definition of Done

Воспроизведение устранено. Повторены проверки истории.

## Self-containment check

Источники и тесты доступны в checkout.

## Реализация

Проверить подписи на Russian и English через штатный загрузчик.

Сборка Debug, dotnet format whitespace для затронутых C# и git diff --cached --check. Тесты NOT RUN до проверки US-0001 по разделу Tests. [Реестр](../../Execution.md).
