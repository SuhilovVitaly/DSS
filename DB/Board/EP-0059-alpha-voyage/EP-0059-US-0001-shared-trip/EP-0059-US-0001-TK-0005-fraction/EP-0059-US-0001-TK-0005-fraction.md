---
epic: EP-0059-alpha-voyage
story: EP-0059-US-0001-shared-trip
ticket: EP-0059-US-0001-TK-0005-fraction
title: "Согласовать оценку пути туда и обратно"
stage: implemented
approval_kind: workflow
layer: engine
depends_on: ["EP-0059-US-0001-TK-0004-total"]
files_touched: 4
serves: ["AC-02", "AC-03"]
---
# Согласовать оценку пути туда и обратно

[История](../EP-0059-US-0001-shared-trip.md) · [Эпик](../../Documentation.md)

## Why

При запасе 0,9 чел.-дня одиночная карточка груза округляет запас до половины дня и предупреждает о дефиците, который исчезает после принятия. В сводке не указан возврат. Сделать границу единой и обозначить оценку обоих плеч.

## Decisions

Исправление после ревью [предыдущей карточки](../EP-0059-US-0001-TK-0004-total/EP-0059-US-0001-TK-0004-total.md) в рамках AC-02 и AC-03. Проверки перевода из TK-0003 повторить и сверить обе формулировки.

## Assumptions

Сохраняем поведение прочих каналов.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Engine/SimulationEngine.AuroraOrders.cs` | Затронутый путь AC-02 | Согласовать оценку пути туда и обратно |
| `tests/DeepSpaceSaga.Engine.Tests/Alpha/Alpha5912.cs` | Затронутый путь AC-02 | Согласовать оценку пути туда и обратно |
| `src/DeepSpaceSaga.Client/Scenarios/AuroraV2/Locale/Russian.json` | Затронутый путь AC-02 | Согласовать оценку пути туда и обратно |
| `src/DeepSpaceSaga.Client/Scenarios/AuroraV2/Locale/English.json` | Затронутый путь AC-02 | Согласовать оценку пути туда и обратно |

## Public API after the change

Без изменения внешнего контракта.

## Implementation steps

Закрыть найденный путь, добавить регрессионную проверку. Повторить проверки истории и итоговый набор.

## Out of scope

Новые игровые правила.

## Invariants

Не изменять подтверждённое состояние и файлы при отказе.

## Tests

- `DeepSpaceSaga.Engine.Tests.Alpha5912.FractionalMeal`

## Definition of Done

Release, scoped format, diff, повторная проверка после публикации.

## Self-containment check

Исходная версия 214331a8f. См. описание воспроизведения выше.

## Исполнение

Дробный запас теперь сравнивается до округления в обеих оценках. Обе локали называют оценку рейса туда и обратно. Сборка Release и проверка формата изменённых файлов C# прошли. Журналы в каталоге 15 [реестра](../../Tickets.md). Тесты на этом этапе NOT RUN. Методы из Tests и регрессии запланированы после публикации всех тикетов US-0001.
