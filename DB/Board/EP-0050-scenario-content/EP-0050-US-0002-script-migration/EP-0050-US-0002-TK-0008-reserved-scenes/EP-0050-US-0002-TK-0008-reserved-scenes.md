---
epic: EP-0050-scenario-content
story: EP-0050-US-0002-script-migration
ticket: EP-0050-US-0002-TK-0008-reserved-scenes
title: Изолировать служебные роли от произвольных вызовов
stage: implemented
approval_kind: workflow
layer: engine
depends_on: [EP-0050-US-0002-TK-0007-opening-cursor]
files_touched: 3
serves: [AC-03]
---

# Изолировать служебные роли от произвольных вызовов

## Why

[AC-03](../EP-0050-US-0002-script-migration.md). Ревью fd5f86d0. Обычное действие dialogue открывало доклад без сводки или диспетчера без станции, после чего сохранение не восстанавливалось.

## Decisions

Отдельное исправление после f447aa5d46fd4e944822364ca87c40be43ed7ccd по разделу 3 промта.

## Assumptions

Сохранить прежние проверки и их критерии.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Engine/Content/StoryGraph.cs` | См. воспроизведение | Отказать при попытке использовать служебный ID вне владельца события |
| `src/DeepSpaceSaga.Engine/Content/CampaignHooks.cs` | См. воспроизведение | Отказать при попытке использовать служебный ID вне владельца события |
| `tests/DeepSpaceSaga.Engine.Tests/Ep0050Us0002Tk0003WorldHooksTests.cs` | См. воспроизведение | Отказать при попытке использовать служебный ID вне владельца события |

## Public API after the change

Без изменений.

## Implementation steps

Отказать при попытке использовать служебный ID вне владельца события

## Out of scope

Несвязанные изменения поведения.

## Invariants

Сохранить независимые проверки исходных данных.

## Tests

VerifyWorldHooks, стыковка и сенсоры. Лимит 300000 мс. TRX в validation.

## Definition of Done

Воспроизведение устранено. Повторены проверки истории.

## Self-containment check

Источники и тесты доступны в checkout.

## Реализация

Проверены все действия, способные открыть диалог, брифинг, радио и финал. Служебные роли не могут открываться общим стартовым действием. Проверка срабатывает при чтении графа до смены мира.

Сборка Debug, dotnet format whitespace для затронутых C# и git diff --cached --check. Тесты NOT RUN до проверки US-0002 по разделу Tests. [Реестр](../../Execution.md).
