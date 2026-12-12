---
epic: EP-0050-scenario-content
story: EP-0050-US-0002-script-migration
ticket: EP-0050-US-0002-TK-0007-opening-cursor
title: Проверять участника и позицию сохранённой сцены
stage: implemented
approval_kind: workflow
layer: engine
depends_on: [EP-0050-US-0002-TK-0006-fixture]
files_touched: 2
serves: [AC-02]
---

# Проверять участника и позицию сохранённой сцены

## Why

[AC-02](../EP-0050-US-0002-script-migration.md). Ревью b2acf495 выявило возможность заменить позицию диалога допроса другим существующим узлом. После загрузки финальный ответ не мог примениться.

## Decisions

Отдельное исправление после b2acf4959091794d3aaee0799440bd13c9bc1102 по разделу 3 промта.

## Assumptions

Сохранить прежние проверки и их критерии.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Engine/SimulationEngine.cs` | См. воспроизведение | Сопоставить активный узел и участника с сохранённой фазой до смены мира |
| `tests/DeepSpaceSaga.Engine.Tests/Ep0050Us0002Tk0005OldStoryTests.cs` | См. воспроизведение | Сопоставить активный узел и участника с сохранённой фазой до смены мира |

## Public API after the change

Без изменений.

## Implementation steps

Сопоставить активный узел и участника с сохранённой фазой до смены мира

## Out of scope

Несвязанные изменения поведения.

## Invariants

Сохранить независимые проверки исходных данных.

## Tests

Ep0050Us0002Tk0005OldStoryTests плюс все регрессии истории. Лимит 300000 мс. TRX в validation.

## Definition of Done

Воспроизведение устранено. Повторены проверки истории.

## Self-containment check

Источники и тесты доступны в checkout.

## Реализация

Активная сцена должна соответствовать фазе, исполнителю и позиции. До применения мира отвергаются и подмена на существующий узел, и подмена пленного. Для слотов без контекста восстановление сохранено. Проверены обе ветви загрузки.

Сборка Debug, dotnet format whitespace для затронутых C# и git diff --cached --check. Тесты NOT RUN до проверки US-0002 по разделу Tests. [Реестр](../../Execution.md).
