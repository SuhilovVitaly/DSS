---
epic: EP-0055-navigation-commands
story: EP-0055-US-0019-rendezvous
ticket: EP-0055-US-0019-TK-0005-beacon-zone
title: "Различить маяк 17б и точку инспекции"
stage: implemented
layer: engine
test_project: DeepSpaceSaga.Engine.Tests
depends_on: [EP-0055-US-0019-TK-0002-execute]
files_touched: 3
serves: [AC-1]
approval: workflow
---

# Различить маяк 17б и точку инспекции

## Why

Исправление по результатам [истории](../EP-0055-US-0019-rendezvous.md) и [тикета](../../EP-0055-US-0019-rendezvous/EP-0055-US-0019-TK-0002-execute/EP-0055-US-0019-TK-0002-execute.md). Ревью c6a4bf762 до проверки истории. В jobs.json у survey 5 км, а 10 км у маяка из shop.json и WreckScan. Статическая координата маяка находится дальше 600 с пути и не нуждается в поиске пересечения траекторий. Проверяем все три источника.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Engine/SimulationEngine.AuroraDelivery.cs` | Расширение при исполнении | Различить маяк 17б и точку инспекции |
| `tests/DeepSpaceSaga.Engine.Tests/Ep0055Us0019Tk0002Tests.cs` | Расширение при исполнении | Различить маяк 17б и точку инспекции |
| `src/DeepSpaceSaga.Motion/RendezvousPlan.cs` | Расширение при исполнении | Различить маяк 17б и точку инспекции |

## Implementation steps

1. Различить маяк 17б и точку инспекции.
2. Повторить набор истории после публикации, сверить с AC-1.

## Definition of Done

Сборка и форматирование без ошибок. Регрессия проверяется исходными именованными тестами EP-0055-US-0019-TK-0002-execute и полной выборкой истории. Осмотр в игре остаётся оператору.

## Исполнение

Маяк получает радиус сканера, контракты используют цель поручения. Для неподвижной координаты нет ограничения по горизонту поиска встречи.

Release DeepSpaceSaga.Engine.Tests, dotnet format whitespace --folder --include (изменённые C#), git diff --check — PASS. Тесты NOT RUN до общего прогона US-0019. Игра — оператор.

Регрессия в наборе истории на 16aba761017ae160785f8c1e5cbe4df60d24ab0f — PASS. См. [реестр](../../Tickets.md).
