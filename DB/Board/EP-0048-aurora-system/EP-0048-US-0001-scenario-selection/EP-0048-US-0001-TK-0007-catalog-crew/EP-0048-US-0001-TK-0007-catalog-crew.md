---
epic: EP-0048-aurora-system
story: EP-0048-US-0001-scenario-selection
ticket: EP-0048-US-0001-TK-0007-catalog-crew
title: Показать численность экипажа из проверенного мира
stage: implemented
approval_kind: workflow
layer: engine
depends_on: [EP-0048-US-0001-TK-0006-unique-owner]
files_touched: 4
serves: [AC-01]
---

# Показать численность экипажа из проверенного мира

## Why

[AC-01](../EP-0048-US-0001-scenario-selection.md). Ревью выявило устаревшую подпись про одного человека. review1 выявил отсутствие манифеста носителя в тестовой копии.

## Decisions

Отдельное исправление после 752d1667c2dcbfea94ab3ed04736724204a84517 по разделу 3 промта.

## Assumptions

Сохранить прежние проверки и их критерии.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Engine.LocalClient/ScenarioRepository.cs` | См. воспроизведение | Добавить необязательное CrewCount и подать его из проекции. Воспроизвести поиск с манифестом. |
| `src/DeepSpaceSaga.Contracts/ScenarioInfo.cs` | См. воспроизведение | Добавить необязательное CrewCount и подать его из проекции. Воспроизвести поиск с манифестом. |
| `src/DeepSpaceSaga.Client/UI/Screens/ScenarioSelect/ScenarioSelectScreen.cs` | См. воспроизведение | Добавить необязательное CrewCount и подать его из проекции. Воспроизвести поиск с манифестом. |
| `tests/DeepSpaceSaga.Engine.Tests/Ep0048Us0001Tk0001CatalogTests.cs` | См. воспроизведение | Добавить необязательное CrewCount и подать его из проекции. Воспроизвести поиск с манифестом. |

## Public API after the change

Без изменений.

## Implementation steps

Добавить необязательное CrewCount и подать его из проекции. Воспроизвести поиск с манифестом.

## Out of scope

Несвязанные изменения поведения.

## Invariants

Сохранить независимые проверки исходных данных.

## Tests

VerifyCatalog, VerifyMenu, review1b. Лимит 300000 мс. TRX в validation.

## Definition of Done

Воспроизведение устранено. Повторены проверки истории.

## Self-containment check

Источники и тесты доступны в checkout.

## Реализация

Контракт ScenarioInfo расширен необязательным числом членов экипажа. Оба мира сообщают семь. Копия каталога содержит манифест носителя.

Сборка Debug, dotnet format whitespace для затронутых C# и git diff --cached --check. Тесты NOT RUN до проверки US-0001 по разделу Tests. [Реестр](../../Execution.md).
