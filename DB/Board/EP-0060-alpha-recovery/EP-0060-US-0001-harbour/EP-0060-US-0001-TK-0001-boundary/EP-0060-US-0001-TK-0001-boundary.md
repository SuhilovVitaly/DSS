---
epic: EP-0060-alpha-recovery
story: EP-0060-US-0001-harbour
ticket: EP-0060-US-0001-TK-0001-boundary
title: "Выделить действие возврата к фрипорту"
stage: implemented
approval_kind: workflow
layer: contracts
depends_on: ["EP-0057-US-0002-TK-0002-owners", "EP-0058-US-0002-TK-0003-dock"]
files_touched: 2
serves: ["AC-01"]
created: 2026-12-24T06:54:11Z
revision: 2
---

# Выделить действие возврата к фрипорту

[История](../EP-0060-US-0001-harbour.md) · [Эпик](../../Documentation.md) · [Проверки](../../../AlphaChecks.md)

## Why

Если я остался без тяги или денег после прибытия, то могу добровольно вернуться к моменту после разговора с оперативником. До решения вижу, какой прогресс потеряю. Повтор не переносит покупки из будущего.

**AC-01**. Транспорт без поддержки не предлагает откат. Отличимы отсутствие точки, ошибка, занятость и доступность. Нет параметра произвольного пути.

## Decisions

D-01. «Ты работаешь сам». [Полный запрос](../../Documentation.md). Отдельного продуктового решения по этому тикету нет.

## Assumptions

A1. Предложение для закрытой альфы. Одна неизменяемая точка на запуск после первого разговора. Если откат отклонён владельцем, оставить ручной защищённый слот и заново пройти сценарии тупиков до выпуска.

Зависимости — [EP-0057-US-0002-TK-0002](../../../EP-0057-alpha-build/EP-0057-US-0002-surface/EP-0057-US-0002-TK-0002-owners/EP-0057-US-0002-TK-0002-owners.md), [EP-0058-US-0002-TK-0003](../../../EP-0058-alpha-first-run/EP-0058-US-0002-freeport/EP-0058-US-0002-TK-0003-dock/EP-0058-US-0002-TK-0003-dock.md).

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Contracts/IGameSessionConnection.cs` | Соединение имеет отдельный статус спасения. `src/DeepSpaceSaga.Contracts/IGameSessionConnection.cs:19` | Добавить независимую возможность без поломки прежних реализаций |
| `tests/DeepSpaceSaga.Contracts.Tests/Alpha/Alpha6011.cs` | Новый файл проверок | Проверить AC-01 методами ниже |

## Public API after the change

Проектируется IFreeportRecovery. Члены void EnableFreeportRecovery(), RescueCheckpointStatus FreeportStatus { get; } и ValueTask<IGameSessionConnection> OpenFreeportAsync(CancellationToken token = default). Включает только клиент альфы после создания соединения.

## Implementation steps

1. Добавить отдельный опциональный интерфейс. Не расширять значения RescueStatus. Открытие создаёт кандидата без изменения активного мира.
2. Проверить отсутствие интерфейса, отменённый токен и отображение статуса без синхронного чтения файлов.

## Out of scope

Не переигрывать поражение, не возвращать добычу поверх прежнего мира, не давать бесплатный буксир. Запрещено подменять обычное Continue.

## Invariants

Снимки неизменяемы. Не вводить зависимости от игровых проектов. `DB/Documentation/01-Requirements/EngineRequirements.md:20`.

Сохраняется владелец aurora/2 и идентификатор запуска. Поражённый запуск не восстанавливается. См. `src/DeepSpaceSaga.Engine.LocalClient/SaveSlotRepository.cs:15`.

## Tests

Будущие проверки для AC-01. Проект `tests/DeepSpaceSaga.Contracts.Tests/DeepSpaceSaga.Contracts.Tests.csproj`. Каждый метод ниже запускать отдельно. Наблюдаемый результат указан в Why.

- `DeepSpaceSaga.Contracts.Tests.Alpha6011.UnsupportedConnection`
- `DeepSpaceSaga.Contracts.Tests.Alpha6011.CancellationPreservesOwner`

Из корня DSS, после загрузки функции из [регламента проверки](../../../AlphaChecks.md). Функция задаёт абсолютный --results-directory и ограничивает дерево процесса 300000 мс.

```powershell
Invoke-DssAlphaChecks -Case 6011 -Project 'tests/DeepSpaceSaga.Contracts.Tests/DeepSpaceSaga.Contracts.Tests.csproj' -Methods @('DeepSpaceSaga.Contracts.Tests.Alpha6011.UnsupportedConnection', 'DeepSpaceSaga.Contracts.Tests.Alpha6011.CancellationPreservesOwner') -Files @('src/DeepSpaceSaga.Contracts/IGameSessionConnection.cs', 'tests/DeepSpaceSaga.Contracts.Tests/Alpha/Alpha6011.cs')
```

## Definition of Done

- Результат AC-01 воспроизведён, включая отрицательный случай. Проверены все перечисленные методы, приложены команды и результаты сборки и форматирования.
- Изменены только указанные файлы. Отдельно перечислены существующие падения, новые блокируют приёмку. Изменение интерфейса соответствует разделу Public API.
- Нет скрытых предположений и незакрытых зависимостей. Отметки о нативной и продуктовой проверке допустимы только при прямом наблюдении.

## Self-containment check

Граница — contracts, файлов с проверками — 2. Исходные условия и ожидаемый результат заданы выше. На уровне истории проверить следующий сценарий. Сохранить ручной слот после обмена, исчерпать топливо, отказаться от отката, затем подтвердить. Проверить исходный шаттл у станции, сохранность ручного слота и невозможность загрузить чужую точку.

## Исполнение

Опциональный IFreeportRecovery отделён от RescueStatus, открывает самостоятельного кандидата без пути. Добавлены проверки старого транспорта и отмены. Сборка Release и проверка формата изменённых файлов C# прошли. Журналы в каталоге 11 [реестра](../../Tickets.md). Тесты на этом этапе NOT RUN. Методы из Tests и регрессии запланированы после публикации всех тикетов US-0001.
