---
epic: EP-0059-alpha-voyage
story: EP-0059-US-0005-return-range
ticket: EP-0059-US-0005-TK-0005-compact
title: "Сохранить прогноз длинного маршрута при масштабе 150%"
stage: implemented
approval_kind: workflow
layer: client
depends_on: ["EP-0059-US-0005-TK-0004-warning"]
files_touched: 3
serves: ["AC-04"]
---
# Сохранить прогноз длинного маршрута при масштабе 150%

[История](../EP-0059-US-0005-return-range.md) · [Эпик](../../Documentation.md)

## Why

При 1280×720 и 150% редактор с пятью точками через маяк заканчивается на 366, прогноз начинается на 440 и обрезается после второй строки на 480. Ограничить страницу на небольшой высоте, сохранить доступ к каждой точке и всем значениям.

## Decisions

Исправление после ревью [предыдущей карточки](../EP-0059-US-0005-TK-0004-warning/EP-0059-US-0005-TK-0004-warning.md) в рамках AC-04.

## Assumptions

Сохраняем поведение прочих каналов.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.RouteEditor.cs` | Затронутый путь AC-04 | Сохранить прогноз длинного маршрута при масштабе 150% |
| `src/DeepSpaceSaga.Client/UI/Screens/Station/BeaconReserveView.cs` | Затронутый путь AC-04 | Сохранить прогноз длинного маршрута при масштабе 150% |
| `tests/DeepSpaceSaga.Client.Tests/Alpha/Alpha5954.cs` | Затронутый путь AC-04 | Сохранить прогноз длинного маршрута при масштабе 150% |

## Public API after the change

Без изменения внешнего контракта.

## Implementation steps

Закрыть найденный путь, добавить регрессионную проверку. Повторить проверки истории и итоговый набор.

## Out of scope

Новые игровые правила.

## Invariants

Не изменять подтверждённое состояние и файлы при отказе.

## Tests

- `DeepSpaceSaga.Client.Tests.Alpha5954.SmallViewport`

## Definition of Done

Release, scoped format, diff, повторная проверка после публикации.

## Self-containment check

Исходная версия 7dca5199f. См. описание воспроизведения выше.

## Исполнение

При малой высоте редактор показывает две точки на страницу и три строки расчёта. Сохраняется место для управления скоростью, прибытием и всех строк прогноза. Сборка Release и проверка формата изменённых файлов C# прошли. Журналы в каталоге 55 [реестра](../../Tickets.md). Тесты на этом этапе NOT RUN. Методы из Tests и регрессии запланированы после публикации всех тикетов US-0005.
