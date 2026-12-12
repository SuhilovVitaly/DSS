---
epic: EP-0050-scenario-content
story: EP-0050-US-0002-script-migration
ticket: EP-0050-US-0002-TK-0009-outcome-binding
title: Согласовать проверку исхода с привязкой пакета
stage: implemented
approval_kind: workflow
layer: engine
depends_on: [EP-0050-US-0002-TK-0008-reserved-scenes]
files_touched: 3
serves: [AC-01, AC-02]
---

# Согласовать проверку исхода с привязкой пакета

## Why

[AC-01, AC-02](../EP-0050-US-0002-script-migration.md). Ревью fd5f86d0. После согласованного переименования victory и campaign.outcome.victory прежний каталог повторно требовал фиксированное имя реплики.

## Decisions

Отдельное исправление после 38b3493ee14d8b03f20f8453c15c516d20d4b95a по разделу 3 промта.

## Assumptions

Сохранить прежние проверки и их критерии.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Engine/Content/DemoCampaignDefinitions.cs` | См. воспроизведение | Сверять идентичность развязки и имена узлов по текущему графу |
| `src/DeepSpaceSaga.Engine/Content/DemoEncounterDefinitions.cs` | См. воспроизведение | Сверять идентичность развязки и имена узлов по текущему графу |
| `tests/DeepSpaceSaga.Engine.Tests/Ep0050Us0002Tk0002CampaignHooksTests.cs` | См. воспроизведение | Сверять идентичность развязки и имена узлов по текущему графу |

## Public API after the change

Без изменений.

## Implementation steps

Сверять идентичность развязки и имена узлов по текущему графу

## Out of scope

Несвязанные изменения поведения.

## Invariants

Сохранить независимые проверки исходных данных.

## Tests

VerifyCampaignHooks, DemoEp0039 и VerifyWorldHooks. Лимит 300000 мс. TRX в validation.

## Definition of Done

Воспроизведение устранено. Повторены проверки истории.

## Self-containment check

Источники и тесты доступны в checkout.

## Реализация

Для пакета проверяются определение и названия исходов из campaign. Для прежнего каталога без графа сохранена проверка обязательных узлов. Добавлены согласованное переименование и отрицательный случай.

Сборка Debug, dotnet format whitespace для затронутых C# и git diff --cached --check. Тесты NOT RUN до проверки US-0002 по разделу Tests. [Реестр](../../Execution.md).
