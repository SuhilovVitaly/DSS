---
epic: EP-0059-alpha-voyage
story: EP-0059-US-0003-kit
ticket: EP-0059-US-0003-TK-0005-selection
title: "Подтвердить показанную платформу и цену"
stage: implemented
approval_kind: workflow
layer: client
depends_on: ["EP-0059-US-0003-TK-0004-compare"]
files_touched: 5
serves: ["AC-04"]
---
# Подтвердить показанную платформу и цену

[История](../EP-0059-US-0003-kit.md) · [Эпик](../../Documentation.md)

## Why

Если выбрать вторую платформу и нажать замену до перерисовки, обработчик первой платформы способен снять чужой модуль. Повторное нажатие могло отправить команду без показа расчёта. В карточке optical пояснение также скрывало предупреждение о запасах.

## Decisions

Исправление после ревью [предыдущей карточки](../EP-0059-US-0003-TK-0004-compare/EP-0059-US-0003-TK-0004-compare.md) в рамках AC-04.

## Assumptions

Сохраняем поведение прочих каналов.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Client/UI/Screens/Station/AuroraShopScreen.cs` | Затронутый путь AC-04 | Подтвердить показанную платформу и цену |
| `src/DeepSpaceSaga.Client/UI/Screens/Station/ChapterStoreView.cs` | Затронутый путь AC-04 | Подтвердить показанную платформу и цену |
| `tests/DeepSpaceSaga.Client.Tests/Alpha/Alpha5934.cs` | Затронутый путь AC-04 | Подтвердить показанную платформу и цену |
| `src/DeepSpaceSaga.Client/Scenarios/AuroraV2/Locale/Russian.json` | Затронутый путь AC-04 | Подтвердить показанную платформу и цену |
| `src/DeepSpaceSaga.Client/Scenarios/AuroraV2/Locale/English.json` | Затронутый путь AC-04 | Подтвердить показанную платформу и цену |

## Public API after the change

Без изменения внешнего контракта.

## Implementation steps

Закрыть найденный путь, добавить регрессионную проверку. Повторить проверки истории и итоговый набор.

## Out of scope

Новые игровые правила.

## Invariants

Не изменять подтверждённое состояние и файлы при отказе.

## Tests

- `DeepSpaceSaga.Client.Tests.Alpha5934.DifferentPlatformRequiresNewQuote`

## Definition of Done

Release, scoped format, diff, повторная проверка после публикации.

## Self-containment check

Исходная версия 92f44ad1f. См. описание воспроизведения выше.

## Исполнение

После клика обработчики обновятся с новым кадром. Подтверждение проверяет товар, действие, платформу и количество. Пояснение об оптике больше не перекрывает предупреждение о запасах. Сборка Release и проверка формата изменённых файлов C# прошли. Журналы в каталоге 35 [реестра](../../Tickets.md). Тесты на этом этапе NOT RUN. Методы из Tests и регрессии запланированы после публикации всех тикетов US-0003.
