---
epic: EP-0051-scenario-debug-points
story: EP-0051-US-0005-aurora-points
ticket: EP-0051-US-0005-TK-0009-failure-coverage
title: Проверить сбой второй записи и недопустимый итог
stage: implemented
approval_kind: workflow
layer: engine
depends_on: [EP-0051-US-0005-TK-0008-slow-approach]
files_touched: 1
serves: [AC-01, AC-02]
---

# Проверить сбой второй записи и недопустимый итог

## Why

[AC-01, AC-02](../EP-0051-US-0005-aurora-points.md). Ревью выявило пробелы проверки эпика при отказе записи повтора и при изменении профиля победы.

## Decisions

Отдельное исправление после 1d26990e671aa34c3d3790ef131d393f03a135a1 по разделу 3 промта.

## Assumptions

Сохранить прежние проверки и их критерии.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `tests/DeepSpaceSaga.Engine.Tests/Ep0051Us0005Tk0004Tests.cs` | См. воспроизведение | Воспроизвести отказ второй записи для прямого перехода из боя к 7, проверить повторное открытие 6 и отклонение противоречащих рецептов A4. |

## Public API after the change

Без изменений.

## Implementation steps

Воспроизвести отказ второй записи для прямого перехода из боя к 7, проверить повторное открытие 6 и отклонение противоречащих рецептов A4.

## Out of scope

Несвязанные изменения поведения.

## Invariants

Сохранить независимые проверки исходных данных.

## Tests

AllSevenDurable и InvalidVictoryRecipe. Лимит 300000 мс. TRX в validation.

## Definition of Done

Воспроизведение устранено. Повторены проверки истории.

## Self-containment check

Источники и тесты доступны в checkout.

## Реализация

Воспроизвести отказ второй записи для прямого перехода из боя к 7, проверить повторное открытие 6 и отклонение противоречащих рецептов A4.

Сборка Debug, dotnet format whitespace для затронутых C# и git diff --cached --check. Тесты NOT RUN до проверки US-0005 по разделу Tests. [Реестр](../../Execution.md).
