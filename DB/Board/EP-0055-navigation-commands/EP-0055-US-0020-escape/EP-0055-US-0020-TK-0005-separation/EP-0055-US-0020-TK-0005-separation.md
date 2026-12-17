---
epic: EP-0055-navigation-commands
story: EP-0055-US-0020-escape
ticket: EP-0055-US-0020-TK-0005-separation
title: "Проверить фактический разрыв с преследователем"
stage: implemented
layer: motion
test_project: DeepSpaceSaga.Motion.Tests
depends_on: [EP-0055-US-0020-TK-0001-plan]
files_touched: 1
serves: [AC-1]
approval: workflow
---

# Проверить фактический разрыв с преследователем

## Why

Исправление по результатам [истории](../EP-0055-US-0020-escape.md) и [тикета](../../EP-0055-US-0020-escape/EP-0055-US-0020-TK-0001-plan/EP-0055-US-0020-TK-0001-plan.md). На 42e34e1fac3b5af7d9e46dd0323b0a040ce1e7bb SlowerFollower ожидал движение только вверх, хотя через 60 с цель пересекает точку старта и боковой уход даёт больший разрыв. Motion 2 PASS, 1 FAIL, 0 skipped, D:/DeepSpaceSaga/artifacts/validation/ep-0055/20261217-impl-3a0fdc754/05d16bc306/DeepSpaceSaga.Motion.Tests0.trx. Остальные проекты остановлены до исправления.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `tests/DeepSpaceSaga.Motion.Tests/Ep0055Us0020Tk0001Tests.cs` | Расширение при исполнении | Проверить фактический разрыв с преследователем |

## Implementation steps

1. Проверить фактический разрыв с преследователем.
2. Повторить набор истории после публикации, сверить с AC-1.

## Definition of Done

Сборка и форматирование без ошибок. Регрессия проверяется исходными именованными тестами EP-0055-US-0020-TK-0001-plan и полной выборкой истории. Осмотр в игре остаётся оператору.

## Исполнение

Сравнение с прямым разгоном за 60 с, проверка минимальной дистанции и достижимой скорости.

Release DeepSpaceSaga.Motion.Tests, dotnet format whitespace --folder --include (изменённые C#), git diff --check — PASS. Тесты NOT RUN до общего прогона US-0020. Игра — оператор.

Регрессия в наборе истории на 69ae068f867974d309bc6de892eb66d60349d0bc — PASS. См. [реестр](../../Tickets.md).
