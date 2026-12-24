---
epic: EP-0060-alpha-recovery
story: EP-0060-US-0003-continuity
ticket: EP-0060-US-0003-TK-0005-shuttle
title: "Сравнить запасы шаттла до первой стоянки"
stage: implemented
approval_kind: workflow
layer: client
depends_on: ["EP-0060-US-0003-TK-0001-boundaries"]
files_touched: 2
serves: ["AC-01"]
---
# Сравнить запасы шаттла до первой стоянки

[История](../EP-0060-US-0003-continuity.md) · [Эпик](../../Documentation.md)

## Why

До фрипорта отсутствует магазин. Проверки топлива через магазин пропускали раннюю границу. Сравнить собственный снимок шаттла и известные цели.

## Decisions

Исправление после ревью [предыдущей карточки](../EP-0060-US-0003-TK-0001-boundaries/EP-0060-US-0003-TK-0001-boundaries.md) в рамках AC-01.

## Assumptions

Сохраняем поведение прочих каналов.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `tests/DeepSpaceSaga.Client.Tests/Alpha/AlphaRestartPath.cs` | Затронутый путь AC-01 | Сравнить запасы шаттла до первой стоянки |
| `tests/DeepSpaceSaga.Client.Tests/Alpha/Alpha6031.cs` | Затронутый путь AC-01 | Сравнить запасы шаттла до первой стоянки |

## Public API after the change

Без изменения внешнего контракта.

## Implementation steps

Закрыть найденный путь, добавить регрессионную проверку. Повторить проверки истории и итоговый набор.

## Out of scope

Новые игровые правила.

## Invariants

Не изменять подтверждённое состояние и файлы при отказе.

## Tests

- `DeepSpaceSaga.Client.Tests.Alpha6031.OpeningAndPilot`

## Definition of Done

Release, scoped format, diff, повторная проверка после публикации.

## Self-containment check

Исходная версия c95ab9bee. См. описание воспроизведения выше.

## Исполнение

Матрица сравнивает RescueShuttle и Survey в обоих чтениях, включая топливо, аварийные пайки и радиус. Наличие шаттла до стыковки проверено явным условием. Сборка Release и проверка формата изменённых файлов C# прошли. Журналы в каталоге 35 [реестра](../../Tickets.md). Тесты на этом этапе NOT RUN. Методы из Tests и регрессии запланированы после публикации всех тикетов US-0003.
