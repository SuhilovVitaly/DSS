---
epic: EP-0060-alpha-recovery
story: EP-0060-US-0002-disk
ticket: EP-0060-US-0002-TK-0002-storage
title: "Различить сохранение, повтор и потерю последних действий"
stage: implemented
approval_kind: workflow
layer: content-data
depends_on: ["EP-0060-US-0002-TK-0001-fault"]
files_touched: 3
serves: ["AC-02"]
created: 2026-12-24T06:54:11Z
revision: 2
---

# Различить сохранение, повтор и потерю последних действий

[История](../EP-0060-US-0002-disk.md) · [Эпик](../../Documentation.md) · [Проверки](../../../AlphaChecks.md)

## Why

Если игра не смогла записать новую личность, обмен или скан, я вижу, что именно ещё не сохранено. Могу повторить запись после освобождения места. При постоянном сбое могу выйти с ясным предупреждением о последней доступной записи.

**AC-02**. В двух локалях отказ, ожидание и подтверждение записи имеют разные формулировки. Предупреждение сообщает, что будет доступно после перезапуска.

## Decisions

D-01. «Ты работаешь сам». [Полный запрос](../../Documentation.md). Отдельного продуктового решения по этому тикету нет.

## Assumptions

A2. При неисправном диске запасной выход ведёт в главное меню без нового сохранения. Обычная команда, отказ по правилам и сбой записи различимы.

Зависимости — [EP-0060-US-0002-TK-0001](../EP-0060-US-0002-TK-0001-fault/EP-0060-US-0002-TK-0001-fault.md).

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Client/Scenarios/AuroraV2/Locale/Russian.json` | После завершения есть призыв изучить обломки. `src/DeepSpaceSaga.Client/Scenarios/AuroraV2/Locale/Russian.json:218` | Подготовить русские строки и короткие варианты |
| `src/DeepSpaceSaga.Client/Scenarios/AuroraV2/Locale/English.json` | Английская строка предлагает поиск деталей. `src/DeepSpaceSaga.Client/Scenarios/AuroraV2/Locale/English.json:218` | Сохранить те же условия и подстановки на английском |
| `tests/DeepSpaceSaga.Client.Tests/Alpha/Alpha6022.cs` | Новый файл проверок | Проверить AC-02 методами ниже |

## Public API after the change

Новые ключи Aurora.Alpha.storage.* в Locale/Russian.json и Locale/English.json. Набор суффиксов указан ниже. Схема файлов прежняя.

## Implementation steps

1. В локалях Aurora v2 добавить группу Aurora.Alpha.storage. Сохранить существующие ключи загрузки и типы подстановок.
2. Ключи pending, rejected, retry, leave, discard, cancel и durable. Не обещать конкретное время записи без доступных данных. Не выдавать ожидающий обмен за успешный.
3. Для пары словарей сравнить ключи и параметры. В каждом состоянии проверить разные значения, пропуск перевода должен падать в проверке.

## Out of scope

Не разрешать дальнейший полёт из неполностью сохранённой операции. Не показывать игроку стеки исключений и абсолютные пути.

## Invariants

Ключи и подстановки совпадают на двух языках. `DB/Documentation/01-Requirements/EngineRequirements.md:161`.

Сохраняется владелец aurora/2 и идентификатор запуска. Поражённый запуск не восстанавливается. См. `src/DeepSpaceSaga.Engine.LocalClient/SaveSlotRepository.cs:15`.

## Tests

Будущие проверки для AC-02. Проект `tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj`. Каждый метод ниже запускать отдельно. Наблюдаемый результат указан в Why.

- `DeepSpaceSaga.Client.Tests.Alpha6022.BothLanguagesMatch`
- `DeepSpaceSaga.Client.Tests.Alpha6022.MissingVariantIsDetected`

Из корня DSS, после загрузки функции из [регламента проверки](../../../AlphaChecks.md). Функция задаёт абсолютный --results-directory и ограничивает дерево процесса 300000 мс.

```powershell
Invoke-DssAlphaChecks -Case 6022 -Project 'tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj' -Methods @('DeepSpaceSaga.Client.Tests.Alpha6022.BothLanguagesMatch', 'DeepSpaceSaga.Client.Tests.Alpha6022.MissingVariantIsDetected') -Files @('src/DeepSpaceSaga.Client/Scenarios/AuroraV2/Locale/Russian.json', 'src/DeepSpaceSaga.Client/Scenarios/AuroraV2/Locale/English.json', 'tests/DeepSpaceSaga.Client.Tests/Alpha/Alpha6022.cs')
```

## Definition of Done

- Результат AC-02 воспроизведён, включая отрицательный случай. Проверены все перечисленные методы, приложены команды и результаты сборки и форматирования.
- Изменены только указанные файлы. Отдельно перечислены существующие падения, новые блокируют приёмку. Изменение интерфейса соответствует разделу Public API.
- Нет скрытых предположений и незакрытых зависимостей. Отметки о нативной и продуктовой проверке допустимы только при прямом наблюдении.

## Self-containment check

Граница — content-data, файлов с проверками — 3. Исходные условия и ожидаемый результат заданы выше. На уровне истории проверить следующий сценарий. Имитировать отказ записи при обмене и скане, затем восстановление диска и принудительный перезапуск в отдельном прогоне. Ни один чек не повторяется.

## Исполнение

Отдельные сообщения для формы, сделки и скана. Ошибка диска отделена от неизвестного ответа и отказа по правилам. Выход объясняет предел восстановления в RU и EN. Сборка Release и проверка формата изменённых файлов C# прошли. Журналы в каталоге 22 [реестра](../../Tickets.md). Тесты на этом этапе NOT RUN. Методы из Tests и регрессии запланированы после публикации всех тикетов US-0002.
