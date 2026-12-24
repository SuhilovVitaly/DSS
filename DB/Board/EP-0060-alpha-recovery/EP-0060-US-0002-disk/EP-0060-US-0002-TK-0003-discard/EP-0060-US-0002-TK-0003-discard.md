---
epic: EP-0060-alpha-recovery
story: EP-0060-US-0002-disk
ticket: EP-0060-US-0002-TK-0003-discard
title: "Безопасно завершить сессию с несохранённой операцией"
stage: implemented
approval_kind: workflow
layer: local-client
depends_on: ["EP-0060-US-0002-TK-0002-storage"]
files_touched: 3
serves: ["AC-03"]
created: 2026-12-24T06:54:11Z
revision: 2
---

# Безопасно завершить сессию с несохранённой операцией

[История](../EP-0060-US-0002-disk.md) · [Эпик](../../Documentation.md) · [Проверки](../../../AlphaChecks.md)

## Why

Если игра не смогла записать новую личность, обмен или скан, я вижу, что именно ещё не сохранено. Могу повторить запись после освобождения места. При постоянном сбое могу выйти с ясным предупреждением о последней доступной записи.

**AC-03**. После подтверждённого выхода нет поздней перезаписи последнего валидного слота и зависших ожидающих операций. Повторное закрытие безопасно.

## Decisions

D-01. «Ты работаешь сам». [Полный запрос](../../Documentation.md). Отдельного продуктового решения по этому тикету нет.

## Assumptions

A2. При неисправном диске запасной выход ведёт в главное меню без нового сохранения. Обычная команда, отказ по правилам и сбой записи различимы.

Зависимости — [EP-0060-US-0002-TK-0002](../EP-0060-US-0002-TK-0002-storage/EP-0060-US-0002-TK-0002-storage.md).

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Engine.LocalClient/LocalGameSessionConnection.cs` | Другую команду во время записи отклоняют. `src/DeepSpaceSaga.Engine.LocalClient/LocalGameSessionConnection.cs:348` | Завершить ожидания публикации при окончательном закрытии |
| `src/DeepSpaceSaga.Engine.LocalClient/LocalGameSessionConnection.Abandon.cs` | Новый файл в рамках тикета | Обеспечить явное прекращение сессии без скрытой дозаписи |
| `tests/DeepSpaceSaga.Client.Tests/Alpha/Alpha6023.cs` | Новый файл проверок | Проверить AC-03 методами ниже |

## Public API after the change

Проектируется в LocalClient отдельный публичный интерфейс IFailedChapterExit с ValueTask AbandonFailedChapterAsync(CancellationToken token = default). Используется только владельцем локального соединения. Добавить bool HasFailedChapterWrite { get; } для проверки факта ошибки записи. Значение true только для удержанной операции с применённой квитанцией после IO-сбоя.

## Implementation steps

1. Только при установленном неуспехе обязательной записи сериализовать закрытие с checkpoint и save gate в существующем порядке. Не вмешиваться в успешный replace.
2. Завершить ожидания ошибкой отмены, отключить последующие записи этого владельца, дождаться завершения задач. Не удалять валидные файлы. Обычное закрытие не должно терять очередь сохранения.

## Out of scope

Не разрешать дальнейший полёт из неполностью сохранённой операции. Не показывать игроку стеки исключений и абсолютные пути.

## Invariants

Проверять кандидата до смены сессии. Исходное сохранение остаётся доступным при отказе. `DB/Documentation/01-Requirements/EngineRequirements.md:163`.

Сохраняется владелец aurora/2 и идентификатор запуска. Поражённый запуск не восстанавливается. См. `src/DeepSpaceSaga.Engine.LocalClient/SaveSlotRepository.cs:15`.

## Tests

Будущие проверки для AC-03. Проект `tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj`. Каждый метод ниже запускать отдельно. Наблюдаемый результат указан в Why.

- `DeepSpaceSaga.Client.Tests.Alpha6023.AbandonAfterFailure`
- `DeepSpaceSaga.Client.Tests.Alpha6023.DisposeTwice`
- `DeepSpaceSaga.Client.Tests.Alpha6023.SuccessfulWriteWins`

Из корня DSS, после загрузки функции из [регламента проверки](../../../AlphaChecks.md). Функция задаёт абсолютный --results-directory и ограничивает дерево процесса 300000 мс.

```powershell
Invoke-DssAlphaChecks -Case 6023 -Project 'tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj' -Methods @('DeepSpaceSaga.Client.Tests.Alpha6023.AbandonAfterFailure', 'DeepSpaceSaga.Client.Tests.Alpha6023.DisposeTwice', 'DeepSpaceSaga.Client.Tests.Alpha6023.SuccessfulWriteWins') -Files @('src/DeepSpaceSaga.Engine.LocalClient/LocalGameSessionConnection.cs', 'src/DeepSpaceSaga.Engine.LocalClient/LocalGameSessionConnection.Abandon.cs', 'tests/DeepSpaceSaga.Client.Tests/Alpha/Alpha6023.cs')
```

## Definition of Done

- Результат AC-03 воспроизведён, включая отрицательный случай. Проверены все перечисленные методы, приложены команды и результаты сборки и форматирования.
- Изменены только указанные файлы. Отдельно перечислены существующие падения, новые блокируют приёмку. Изменение интерфейса соответствует разделу Public API.
- Нет скрытых предположений и незакрытых зависимостей. Отметки о нативной и продуктовой проверке допустимы только при прямом наблюдении.

## Self-containment check

Граница — local-client, файлов с проверками — 3. Исходные условия и ожидаемый результат заданы выше. На уровне истории проверить следующий сценарий. Имитировать отказ записи при обмене и скане, затем восстановление диска и принудительный перезапуск в отдельном прогоне. Ни один чек не повторяется.

## Исполнение

IFailedChapterExit различает удержанную квитанцию после IO и обычный отказ. Под блокировками останавливается запись, затем освобождаются ожидания и соединение. Приоритет имеет завершившаяся запись. Проверяются параллельное закрытие и очередь. Сборка Release и проверка формата изменённых файлов C# прошли. Журналы в каталоге 23 [реестра](../../Tickets.md). Тесты на этом этапе NOT RUN. Методы из Tests и регрессии запланированы после публикации всех тикетов US-0002.
