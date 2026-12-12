---
epic: EP-0051-scenario-debug-points
story: EP-0051-US-0006-point-validation
ticket: EP-0051-US-0006-TK-0003-action-boundaries
title: Отклонять невыполнимые рецепты до открытия мира
stage: implemented
approval_kind: workflow
layer: engine
depends_on: [EP-0051-US-0006-TK-0002-load-points]
files_touched: 2
serves: [AC-02]
---

# Отклонять невыполнимые рецепты до открытия мира

## Why

[AC-02](../EP-0051-US-0006-point-validation.md). При самопроверке выявлено, что операция capture принималась без засады, а неподдерживаемые значения победы отказывали лишь при переходе.

## Decisions

Отдельное исправление после dced0344934b0d408c7af1e839b3671373088131 по разделу 3 промта.

## Assumptions

Сохранить прежние проверки и их критерии.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Engine/Content/ScenarioPointReader.cs` | См. воспроизведение | Проверить профиль победы и принадлежность операций графу. Прибытие следует за входом на том же узле с отдельными подписями. |
| `tests/DeepSpaceSaga.Engine.Tests/Ep0051Us0006Tk0001Tests.cs` | См. воспроизведение | Проверить профиль победы и принадлежность операций графу. Прибытие следует за входом на том же узле с отдельными подписями. |

## Public API after the change

Без изменений.

## Implementation steps

Проверить профиль победы и принадлежность операций графу. Прибытие следует за входом на том же узле с отдельными подписями.

## Out of scope

Несвязанные изменения поведения.

## Invariants

Сохранить независимые проверки исходных данных.

## Tests

RejectIncompatibleActionsBeforeStarting и ValidAndMalformedCatalog. Лимит 300000 мс. TRX в validation.

## Definition of Done

Воспроизведение устранено. Повторены проверки истории.

## Self-containment check

Источники и тесты доступны в checkout.

## Реализация

Проверить профиль победы и принадлежность операций графу. Прибытие следует за входом на том же узле с отдельными подписями.

Сборка Debug, dotnet format whitespace для затронутых C# и git diff --cached --check. Тесты NOT RUN до проверки US-0006 по разделу Tests. [Реестр](../../Execution.md).
