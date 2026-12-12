---
epic: EP-0050-scenario-content
story: EP-0050-US-0005-scenario-save
ticket: EP-0050-US-0005-TK-0008-continue-images
title: Проверка доступности изображений при продолжении
stage: implemented
approval_kind: workflow
layer: engine
depends_on: [EP-0050-US-0005-TK-0007-legacy-income]
files_touched: 4
serves: [AC-03]
---

# Проверка доступности изображений при продолжении

## Why

[AC-03](../EP-0050-US-0005-scenario-save.md). Ревью fd5f86d0. Повреждённый PNG проходит проверку наличия и скрывает более старый рабочий слот.

## Decisions

Отдельное исправление после fbf4da41ca06c40203afd70b054d55d63f4f9187 по разделу 3 промта.

## Assumptions

Сохранить прежние проверки и их критерии.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Engine.LocalClient/SaveSlotRepository.cs` | См. воспроизведение | Проверить декодирование на стороне клиента до выбора слота, пропустить неудачного кандидата |
| `src/DeepSpaceSaga.Client/Program.cs` | См. воспроизведение | Проверить декодирование на стороне клиента до выбора слота, пропустить неудачного кандидата |
| `tests/DeepSpaceSaga.Engine.Tests/Ep0050Us0005Tk0004ContinueOwnerTests.cs` | См. воспроизведение | Проверить декодирование на стороне клиента до выбора слота, пропустить неудачного кандидата |
| `tests/DeepSpaceSaga.Client.Tests/Ep0050Us0003Tk0004ActiveArtTests.cs` | См. воспроизведение | Проверить декодирование на стороне клиента до выбора слота, пропустить неудачного кандидата |

## Public API after the change

Без изменений.

## Implementation steps

Проверить декодирование на стороне клиента до выбора слота, пропустить неудачного кандидата

## Out of scope

Несвязанные изменения поведения.

## Invariants

Сохранить независимые проверки исходных данных.

## Tests

VerifyContinueOwner и VerifyActiveArt. Лимит 300000 мс. TRX в validation.

## Definition of Done

Воспроизведение устранено. Повторены проверки истории.

## Self-containment check

Источники и тесты доступны в checkout.

## Реализация

Клиент проверяет кадры до выбора продолжения. LocalClient пропускает неудачного кандидата без публикации мира. Проверены изоляция графического кода и освобождение данных пробы.

Сборка Debug, dotnet format whitespace для затронутых C# и git diff --cached --check. Тесты NOT RUN до проверки US-0005 по разделу Tests. [Реестр](../../Execution.md).
