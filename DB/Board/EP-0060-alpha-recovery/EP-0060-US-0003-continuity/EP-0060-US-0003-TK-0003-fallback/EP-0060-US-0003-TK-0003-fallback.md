---
epic: EP-0060-alpha-recovery
story: EP-0060-US-0003-continuity
ticket: EP-0060-US-0003-TK-0003-fallback
title: "Продолжить с предыдущего мира и объяснить выбор"
stage: implemented
approval_kind: workflow
layer: client
depends_on: ["EP-0060-US-0003-TK-0002-messages"]
files_touched: 6
serves: ["AC-03"]
created: 2026-12-24T06:54:11Z
revision: 2
---

# Продолжить с предыдущего мира и объяснить выбор

[История](../EP-0060-US-0003-continuity.md) · [Эпик](../../Documentation.md) · [Проверки](../../../AlphaChecks.md)

## Why

После выхода я продолжаю с последней пригодной записи. Предметы, долги и решения соответствуют сохранённому моменту. Финальный скан и поражение нельзя получить дважды.

**AC-03**. Битая последняя запись даёт предыдущий живой мир и видимое предупреждение с его датой. Когда кандидатов нет, игра остаётся в меню и не создаёт новый мир.

## Decisions

D-01. «Ты работаешь сам». [Полный запрос](../../Documentation.md). Отдельного продуктового решения по этому тикету нет.

## Assumptions

A3. Матрица проверяет реальное закрытие соединения и создание нового. Нативный перезапуск поставленного EXE остаётся отдельной проверкой.

Зависимости — [EP-0060-US-0003-TK-0002](../EP-0060-US-0003-TK-0002-messages/EP-0060-US-0003-TK-0002-messages.md).

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Client/Program.cs` | Фабрика проверяет путь до разрешения владельца сценария. `src/DeepSpaceSaga.Client/Program.cs:84` | Сохранить отметку о пропуске новой записи при Continue |
| `src/DeepSpaceSaga.Client/UI/SkiaWindow.cs` | Обработчик новой игры выбирает прямой запуск или каталог. `src/DeepSpaceSaga.Client/UI/SkiaWindow.cs:1381` | Сообщить о восстановленной дате после успешного принятия |
| `src/DeepSpaceSaga.Client/UI/Screens/MainMenu/MainMenuScreen.cs` | Профиль и право выбора сценария различены. `src/DeepSpaceSaga.Client/UI/Screens/MainMenu/MainMenuScreen.cs:47` | Объяснить отсутствие подходящего продолжения |
| `src/DeepSpaceSaga.Client/AlphaContinueNotice.cs` | Новый файл в рамках тикета | Отделить дату и причину пропуска от технического лога |
| `tests/DeepSpaceSaga.Client.Tests/Alpha/Alpha6033.cs` | Новый файл проверок | Проверить AC-03 методами ниже |
| `src/DeepSpaceSaga.Engine.LocalClient/SaveSlotRepository.cs` | Граница интеграции | Результат пропуска должен относиться к тому же упорядоченному перечислению и проверке, которые выбирают мир |

## Public API after the change

Сохранён исходный GetLatestOwnedSlot. Перегрузка с out bool skipped различает отсутствие файлов и отказ от непригодного кандидата. Игровые команды прежние.

## Implementation steps

1. При Continue отличать пустой список, несовместимый, повреждённый или терминальный верхний слот от обычного старта. Сохранить порядок по дате и ID. Не показывать абсолютные пути.
2. До публикации проверить ресурсы и экран. Использовать локализованные сообщения recovery, после отказа сохранить прежний сеанс. Проверить два испорченных слота, одинаковые даты, F9, debug и поражение.

## Out of scope

Не смешивать слоты разных профилей для миграции. Не сериализовать активный ход боя. Не лечить дефект изменением эталона задним числом.

## Invariants

Показывать только подтверждённое состояние. Не блокировать рендер запросом мира. `DB/Documentation/01-Requirements/EngineRequirements.md:20`.

Сохраняется владелец aurora/2 и идентификатор запуска. Поражённый запуск не восстанавливается. См. `src/DeepSpaceSaga.Engine.LocalClient/SaveSlotRepository.cs:15`.

## Tests

Будущие проверки для AC-03. Проект `tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj`. Каждый метод ниже запускать отдельно. Наблюдаемый результат указан в Why.

- `DeepSpaceSaga.Client.Tests.Alpha6033.OlderSlotNotice`
- `DeepSpaceSaga.Client.Tests.Alpha6033.EmptyStaysInMenu`
- `DeepSpaceSaga.Client.Tests.Alpha6033.RejectedCandidateNotAdopted`

Из корня DSS, после загрузки функции из [регламента проверки](../../../AlphaChecks.md). Функция задаёт абсолютный --results-directory и ограничивает дерево процесса 300000 мс.

```powershell
Invoke-DssAlphaChecks -Case 6033 -Project 'tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj' -Methods @('DeepSpaceSaga.Client.Tests.Alpha6033.OlderSlotNotice', 'DeepSpaceSaga.Client.Tests.Alpha6033.EmptyStaysInMenu', 'DeepSpaceSaga.Client.Tests.Alpha6033.RejectedCandidateNotAdopted') -Files @('src/DeepSpaceSaga.Client/Program.cs', 'src/DeepSpaceSaga.Client/UI/SkiaWindow.cs', 'src/DeepSpaceSaga.Client/UI/Screens/MainMenu/MainMenuScreen.cs', 'src/DeepSpaceSaga.Client/AlphaContinueNotice.cs', 'tests/DeepSpaceSaga.Client.Tests/Alpha/Alpha6033.cs')
```

## Definition of Done

- Результат AC-03 воспроизведён, включая отрицательный случай. Проверены все перечисленные методы, приложены команды и результаты сборки и форматирования.
- Изменены только указанные файлы. Отдельно перечислены существующие падения, новые блокируют приёмку. Изменение интерфейса соответствует разделу Public API.
- Нет скрытых предположений и незакрытых зависимостей. Отметки о нативной и продуктовой проверке допустимы только при прямом наблюдении.

## Self-containment check

Граница — client, файлов с проверками — 5. Исходные условия и ожидаемый результат заданы выше. На уровне истории проверить следующий сценарий. Для каждого контрольного перехода сопоставить исходную и повторно открытую сессии. Повредить только тестовую копию, подтвердить выбор более старого мира и владельца.

## Уточнение границ

Результат пропуска должен относиться к тому же упорядоченному перечислению и проверке, которые выбирают мир.

## Исполнение

Выбор и отметка пропущенных записей выполняются за один обход, при равной дате действует порядок ID. До замены проверяются владелец, ресурсы и первый снимок. Только в альфе после Continue предупреждение с местным временем и именем видно 15 секунд. F9 не выбирает резервную запись. Сборка Release и проверка формата изменённых файлов C# прошли. Журналы в каталоге 33 [реестра](../../Tickets.md). Тесты на этом этапе NOT RUN. Методы из Tests и регрессии запланированы после публикации всех тикетов US-0003.
