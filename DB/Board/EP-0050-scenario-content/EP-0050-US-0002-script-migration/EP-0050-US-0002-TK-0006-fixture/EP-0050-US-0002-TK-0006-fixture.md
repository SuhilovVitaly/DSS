---
epic: EP-0050-scenario-content
story: EP-0050-US-0002-script-migration
ticket: EP-0050-US-0002-TK-0006-fixture
title: Пути пакета и терминальная реплика контрольной сцены
stage: implemented
approval_kind: workflow
layer: engine
depends_on: [EP-0050-US-0002-TK-0005-old-story]
files_touched: 3
serves: [AC-01, AC-02]
---

# Пути пакета и терминальная реплика контрольной сцены

## Why

[AC-01, AC-02](../EP-0050-US-0002-script-migration.md). На b21ebb77 в D:/DeepSpaceSaga/artifacts/validation/ep-0050/20261212-01a2697f/us2-Engine/us2-Engine.trx четыре отказа. CallerFilePath зависит от глубины файла теста, первая реплика двухшагового диалога ещё не терминальная.

## Decisions

Отдельное исправление после b21ebb7715b0062908afbcb5ee64f42b38266be2 по разделу 3 промта.

## Assumptions

Сохранить прежние проверки и их критерии.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `tests/DeepSpaceSaga.Engine.Tests/Ep0050Us0002Tk0001OpeningHooksTests.cs` | См. воспроизведение | Использовать TestPaths.Repository и проверить промежуточную и последнюю реплики |
| `tests/DeepSpaceSaga.Engine.Tests/Ep0050Us0002Tk0002CampaignHooksTests.cs` | См. воспроизведение | Использовать TestPaths.Repository и проверить промежуточную и последнюю реплики |
| `tests/DeepSpaceSaga.Engine.Tests/Ep0050Us0002Tk0005OldStoryTests.cs` | См. воспроизведение | Использовать TestPaths.Repository и проверить промежуточную и последнюю реплики |

## Public API after the change

Без изменений.

## Implementation steps

Использовать TestPaths.Repository и проверить промежуточную и последнюю реплики

## Out of scope

Несвязанные изменения поведения.

## Invariants

Сохранить независимые проверки исходных данных.

## Tests

Ep0050Us0002, DemoEp0043, DemoEp0039 и связанные регрессии. Лимит 300000 мс. TRX в validation.

## Definition of Done

Воспроизведение устранено. Повторены проверки истории.

## Self-containment check

Источники и тесты доступны в checkout.

## Реализация

Использована единая база репозитория, добавлена проверка неизменной фазы на промежуточном шаге. Контракт последнего выбора сохранён. Проверены изменения трёх тестов.

Сборка Debug, dotnet format whitespace для затронутых C# и git diff --cached --check. Тесты NOT RUN до проверки US-0002 по разделу Tests. [Реестр](../../Execution.md).
