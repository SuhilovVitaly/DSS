---
epic: EP-0050-scenario-content
story: EP-0050-US-0006-event-flow
ticket: EP-0050-US-0006-TK-0004-battle-event
title: Связать событие завершения боя с результатом движка
stage: implemented
approval_kind: workflow
layer: engine
depends_on: [EP-0050-US-0006-TK-0003-author-check]
files_touched: 7
serves: [AC-01, AC-03]
---

# Связать событие завершения боя с результатом движка

## Why

[AC-01, AC-03](../EP-0050-US-0006-event-flow.md). Независимое ревью выявило, что battleResolved существовало только при прямом вызове DispatchStory. Узел между тревогой и результатами не продвигался.

## Decisions

Отдельное исправление после fd5f86d0f2c7059ba32ac691143ffb027cb59603 по разделу 3 промта.

## Assumptions

Сохранить прежние проверки и их критерии.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Engine/SimulationEngine.BattleResults.cs` | См. воспроизведение | Подать идентификатор завершённого боя и проверить реальный бой, открытие результатов и повторное восстановление |
| `src/DeepSpaceSaga.Engine/SimulationEngine.DemoCampaign.cs` | См. воспроизведение | Подать идентификатор завершённого боя и проверить реальный бой, открытие результатов и повторное восстановление |
| `src/DeepSpaceSaga.Engine/SimulationEngine.OpeningInvestigation.cs` | См. воспроизведение | Подать идентификатор завершённого боя и проверить реальный бой, открытие результатов и повторное восстановление |
| `src/DeepSpaceSaga.Engine/SimulationEngine.StoryFlow.cs` | См. воспроизведение | Подать идентификатор завершённого боя и проверить реальный бой, открытие результатов и повторное восстановление |
| `src/DeepSpaceSaga.Client/Scenarios/Demo/Story/opening.json` | См. воспроизведение | Подать идентификатор завершённого боя и проверить реальный бой, открытие результатов и повторное восстановление |
| `tests/DeepSpaceSaga.Engine.Tests/Ep0050Us0006Tk0002DispatchTests.cs` | См. воспроизведение | Подать идентификатор завершённого боя и проверить реальный бой, открытие результатов и повторное восстановление |
| `tests/DeepSpaceSaga.Client.Tests/Ep0050Us0002Tk0004DemoGraphTests.cs` | См. воспроизведение | Подать идентификатор завершённого боя и проверить реальный бой, открытие результатов и повторное восстановление |

## Public API after the change

Без изменений.

## Implementation steps

Подать идентификатор завершённого боя и проверить реальный бой, открытие результатов и повторное восстановление

## Out of scope

Несвязанные изменения поведения.

## Invariants

Сохранить независимые проверки исходных данных.

## Tests

Ep0050Us0006, Ep0050Us0002, DemoEp0043. Лимит 300000 мс. TRX в validation.

## Definition of Done

Воспроизведение устранено. Повторены проверки истории.

## Self-containment check

Источники и тесты доступны в checkout.

## Реализация

Передан ID завершённого боя из FreezeBattleResults. Demo выполняет подтверждённую паузу, сохраняет курсор и квитанцию до открытия добычи. Диалог не перекрывает результаты. На этапе подтверждения результатов проверено соответствие фазе при повторной загрузке.

Сборка Debug, dotnet format whitespace для затронутых C# и git diff --cached --check. Тесты NOT RUN до проверки US-0006 по разделу Tests. [Реестр](../../Execution.md).
