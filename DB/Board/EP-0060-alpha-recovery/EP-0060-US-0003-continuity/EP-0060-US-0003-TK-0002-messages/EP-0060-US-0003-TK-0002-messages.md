---
epic: EP-0060-alpha-recovery
story: EP-0060-US-0003-continuity
ticket: EP-0060-US-0003-TK-0002-messages
title: "Сообщить о резервной записи даже без загруженного сценария"
stage: implemented
approval_kind: workflow
layer: content-data
depends_on: ["EP-0060-US-0003-TK-0001-boundaries"]
files_touched: 3
serves: ["AC-02"]
created: 2026-12-24T06:54:11Z
revision: 2
---

# Сообщить о резервной записи даже без загруженного сценария

[История](../EP-0060-US-0003-continuity.md) · [Эпик](../../Documentation.md) · [Проверки](../../../AlphaChecks.md)

## Why

После выхода я продолжаю с последней пригодной записи. Предметы, долги и решения соответствуют сохранённому моменту. Финальный скан и поражение нельзя получить дважды.

**AC-02**. Сообщения доступны до выбора кампании на обоих языках. Пропуск последней записи не выглядит как обычная загрузка.

## Decisions

D-01. «Ты работаешь сам». [Полный запрос](../../Documentation.md). Отдельного продуктового решения по этому тикету нет.

## Assumptions

A3. Матрица проверяет реальное закрытие соединения и создание нового. Нативный перезапуск поставленного EXE остаётся отдельной проверкой.

Зависимости — [EP-0060-US-0003-TK-0001](../EP-0060-US-0003-TK-0001-boundaries/EP-0060-US-0003-TK-0001-boundaries.md).

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Client/Data/Locale/Russian.json` | Русский словарь общих экранов. `src/DeepSpaceSaga.Client/Data/Locale/Russian.json:1` | Добавить русские строки главного меню |
| `src/DeepSpaceSaga.Client/Data/Locale/English.json` | Английский словарь общих экранов. `src/DeepSpaceSaga.Client/Data/Locale/English.json:1` | Добавить английские эквиваленты |
| `tests/DeepSpaceSaga.Client.Tests/Alpha/Alpha6032.cs` | Новый файл проверок | Проверить AC-02 методами ниже |

## Public API after the change

No API change

## Implementation steps

1. Добавить Alpha.recovery.empty, invalid и previous с {date} и {slot} для previous. Дата местная с явным временем.
2. Указать, что исходные данные не удалены. Проверить равенство подстановок и отсутствие ключа вместо строки.

## Out of scope

Не смешивать слоты разных профилей для миграции. Не сериализовать активный ход боя. Не лечить дефект изменением эталона задним числом.

## Invariants

Ключи и подстановки совпадают на двух языках. `DB/Documentation/01-Requirements/EngineRequirements.md:161`.

Сохраняется владелец aurora/2 и идентификатор запуска. Поражённый запуск не восстанавливается. См. `src/DeepSpaceSaga.Engine.LocalClient/SaveSlotRepository.cs:15`.

## Tests

Будущие проверки для AC-02. Проект `tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj`. Каждый метод ниже запускать отдельно. Наблюдаемый результат указан в Why.

- `DeepSpaceSaga.Client.Tests.Alpha6032.BeforeScenarioBothLocales`
- `DeepSpaceSaga.Client.Tests.Alpha6032.PreviousSlotParameters`

Из корня DSS, после загрузки функции из [регламента проверки](../../../AlphaChecks.md). Функция задаёт абсолютный --results-directory и ограничивает дерево процесса 300000 мс.

```powershell
Invoke-DssAlphaChecks -Case 6032 -Project 'tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj' -Methods @('DeepSpaceSaga.Client.Tests.Alpha6032.BeforeScenarioBothLocales', 'DeepSpaceSaga.Client.Tests.Alpha6032.PreviousSlotParameters') -Files @('src/DeepSpaceSaga.Client/Data/Locale/Russian.json', 'src/DeepSpaceSaga.Client/Data/Locale/English.json', 'tests/DeepSpaceSaga.Client.Tests/Alpha/Alpha6032.cs')
```

## Definition of Done

- Результат AC-02 воспроизведён, включая отрицательный случай. Проверены все перечисленные методы, приложены команды и результаты сборки и форматирования.
- Изменены только указанные файлы. Отдельно перечислены существующие падения, новые блокируют приёмку. Изменение интерфейса соответствует разделу Public API.
- Нет скрытых предположений и незакрытых зависимостей. Отметки о нативной и продуктовой проверке допустимы только при прямом наблюдении.

## Self-containment check

Граница — content-data, файлов с проверками — 3. Исходные условия и ожидаемый результат заданы выше. На уровне истории проверить следующий сценарий. Для каждого контрольного перехода сопоставить исходную и повторно открытую сессии. Повредить только тестовую копию, подтвердить выбор более старого мира и владельца.

## Исполнение

Общие локали до загрузки сценария различают пустой профиль, непригодные файлы и восстановление предыдущей записи с её датой и именем. Сборка Release и проверка формата изменённых файлов C# прошли. Журналы в каталоге 32 [реестра](../../Tickets.md). Тесты на этом этапе NOT RUN. Методы из Tests и регрессии запланированы после публикации всех тикетов US-0003.
