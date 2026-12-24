---
epic: EP-0060-alpha-recovery
story: EP-0060-US-0001-harbour
ticket: EP-0060-US-0001-TK-0004-decision
title: "Спросить согласие на возврат и принять только проверенный мир"
stage: implemented
approval_kind: workflow
layer: client
depends_on: ["EP-0060-US-0001-TK-0003-return"]
files_touched: 5
serves: ["AC-04"]
created: 2026-12-24T06:54:11Z
revision: 2
---

# Спросить согласие на возврат и принять только проверенный мир

[История](../EP-0060-US-0001-harbour.md) · [Эпик](../../Documentation.md) · [Проверки](../../../AlphaChecks.md)

## Why

Если я остался без тяги или денег после прибытия, то могу добровольно вернуться к моменту после разговора с оперативником. До решения вижу, какой прогресс потеряю. Повтор не переносит покупки из будущего.

**AC-04**. Доступ есть только в альфе после беседы с валидной точкой. Escape оставляет мир. Подтверждение открывает станцию на паузе. В бою, терминальном и завершённом состоянии возврата нет.

## Decisions

D-01. «Ты работаешь сам». [Полный запрос](../../Documentation.md). Отдельного продуктового решения по этому тикету нет.

## Assumptions

A1. Предложение для закрытой альфы. Одна неизменяемая точка на запуск после первого разговора. Если откат отклонён владельцем, оставить ручной защищённый слот и заново пройти сценарии тупиков до выпуска.

Зависимости — [EP-0060-US-0001-TK-0003](../EP-0060-US-0001-TK-0003-return/EP-0060-US-0001-TK-0003-return.md).

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Client/UI/Screens/GameMenu/GameMenuScreen.cs` | Меню использует статус возврата к спасению. `src/DeepSpaceSaga.Client/UI/Screens/GameMenu/GameMenuScreen.cs:115` | Развести подтверждение и отмену |
| `src/DeepSpaceSaga.Client/UI/Screens/IScreen.cs` | События экрана описаны перечислением. `src/DeepSpaceSaga.Client/UI/Screens/IScreen.cs:41` | Добавить отдельное событие подтверждённого отката |
| `src/DeepSpaceSaga.Client/UI/SkiaWindow.cs` | Замена сеанса проходит через LoadSlotCoreAsync. `src/DeepSpaceSaga.Client/UI/SkiaWindow.cs:2585` | Включить возможность на входах альфы и безопасно заменить сессию |
| `src/DeepSpaceSaga.Client/UI/Screens/GameMenu/GameMenuLayout.cs` | У меню отдельные действия и геометрия кнопок. `src/DeepSpaceSaga.Client/UI/Screens/GameMenu/GameMenuLayout.cs:5` | Выделить действие без перекрытия других кнопок |
| `tests/DeepSpaceSaga.Client.Tests/Alpha/Alpha6014.cs` | Новый файл проверок | Проверить AC-04 методами ниже |

## Public API after the change

Проектируется ScreenEvent.ConfirmFreeportReturn для локального диспетчера. Публичные команды игры прежние.

## Implementation steps

1. Включить IFreeportRecovery для новых и загруженных сеансов альфы до первого управления. Открывать из меню карты. Условие Ready и нормальная глава без ожидания записи. При Failed дать объяснение и доступ к ручной загрузке. Включение разместить в SkiaWindow сразу после получения соединения, не менять интерфейс фабрики.
2. Перед запросом показать предупреждение, по умолчанию отмена. На согласии асинхронно проверить кандидата, ресурсы и первый кадр через путь замены. Если закрыто окно или владелец сменился, освободить кандидата.
3. После валидации и до передачи управления дождаться записи continuation нового сеанса. До публикации исключить смену владельца. При отказе вернуть прежнюю сессию, возобновить автосохранение и сообщить об ошибке. После успешной записи принять подготовленного кандидата. Проверить ручные файлы, повторный запуск и отключение вне альфы.

## Out of scope

Не переигрывать поражение, не возвращать добычу поверх прежнего мира, не давать бесплатный буксир. Запрещено подменять обычное Continue.

## Invariants

Показывать только подтверждённое состояние. Не блокировать рендер запросом мира. `DB/Documentation/01-Requirements/EngineRequirements.md:20`.

Сохраняется владелец aurora/2 и идентификатор запуска. Поражённый запуск не восстанавливается. См. `src/DeepSpaceSaga.Engine.LocalClient/SaveSlotRepository.cs:15`.

## Tests

Будущие проверки для AC-04. Проект `tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj`. Каждый метод ниже запускать отдельно. Наблюдаемый результат указан в Why.

- `DeepSpaceSaga.Client.Tests.Alpha6014.CancelKeepsProgress`
- `DeepSpaceSaga.Client.Tests.Alpha6014.RestartAtPort`
- `DeepSpaceSaga.Client.Tests.Alpha6014.BlockedForTerminal`
- `DeepSpaceSaga.Client.Tests.Alpha6014.BadCandidateKeepsWorld`

Из корня DSS, после загрузки функции из [регламента проверки](../../../AlphaChecks.md). Функция задаёт абсолютный --results-directory и ограничивает дерево процесса 300000 мс.

```powershell
Invoke-DssAlphaChecks -Case 6014 -Project 'tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj' -Methods @('DeepSpaceSaga.Client.Tests.Alpha6014.CancelKeepsProgress', 'DeepSpaceSaga.Client.Tests.Alpha6014.RestartAtPort', 'DeepSpaceSaga.Client.Tests.Alpha6014.BlockedForTerminal', 'DeepSpaceSaga.Client.Tests.Alpha6014.BadCandidateKeepsWorld') -Files @('src/DeepSpaceSaga.Client/UI/Screens/GameMenu/GameMenuScreen.cs', 'src/DeepSpaceSaga.Client/UI/Screens/IScreen.cs', 'src/DeepSpaceSaga.Client/UI/SkiaWindow.cs', 'src/DeepSpaceSaga.Client/UI/Screens/GameMenu/GameMenuLayout.cs', 'tests/DeepSpaceSaga.Client.Tests/Alpha/Alpha6014.cs')
```

## Definition of Done

- Результат AC-04 воспроизведён, включая отрицательный случай. Проверены все перечисленные методы, приложены команды и результаты сборки и форматирования.
- Изменены только указанные файлы. Отдельно перечислены существующие падения, новые блокируют приёмку. Изменение интерфейса соответствует разделу Public API.
- Нет скрытых предположений и незакрытых зависимостей. Отметки о нативной и продуктовой проверке допустимы только при прямом наблюдении.

## Self-containment check

Граница — client, файлов с проверками — 5. Исходные условия и ожидаемый результат заданы выше. На уровне истории проверить следующий сценарий. Сохранить ручной слот после обмена, исчерпать топливо, отказаться от отката, затем подтвердить. Проверить исходный шаттл у станции, сохранность ручного слота и невозможность загрузить чужую точку.

## Исполнение

Входы альфы включают IFreeportRecovery. Отдельное подтверждение исключает случайный повтор клика, Enter и Escape отменяют. Под замком перехода проверяются ресурсы, снимок и владелец перед записью. При закрытии окна отменяется запрос. Исправлена ссылка теста на CurrentSpeed. Сборка Release и проверка формата изменённых файлов C# прошли. Журналы в каталоге 14 [реестра](../../Tickets.md). Тесты на этом этапе NOT RUN. Методы из Tests и регрессии запланированы после публикации всех тикетов US-0001.
