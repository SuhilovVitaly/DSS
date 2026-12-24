---
epic: EP-0058-alpha-first-run
story: EP-0058-US-0003-journal
ticket: EP-0058-US-0003-TK-0001-journal
title: "Сформулировать шаги рейса"
stage: implemented
approval_kind: workflow
layer: content-data
depends_on: ["EP-0058-US-0002-TK-0003-dock"]
files_touched: 3
serves: ["AC-01"]
created: 2026-12-24T06:54:11Z
revision: 3
---

# Сформулировать шаги рейса

[История](../EP-0058-US-0003-journal.md) · [Эпик](../../Documentation.md) · [Проверки](../../../AlphaChecks.md)

## Why

Я открываю журнал и вижу, куда лечу, что должен передать и что делать после передачи. Если в одной точке два заказа, могу закрыть каждый отдельно и увидеть, что осталось на борту.

**AC-01**. Есть краткие двуязычные варианты для выбора заказа, выхода со станции, подтверждения курса, передачи, возврата и пополнения.

## Decisions

D-01. «Ты работаешь сам». [Полный запрос](../../Documentation.md). Отдельного продуктового решения по этому тикету нет.

## Assumptions

A3. Одна строка ближайшего действия и отдельный доступ к остальным заказам. Явный выбор игрока приоритетнее подсказки.

Зависимости — [EP-0058-US-0002-TK-0003](../../EP-0058-US-0002-freeport/EP-0058-US-0002-TK-0003-dock/EP-0058-US-0002-TK-0003-dock.md).

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Client/Scenarios/AuroraV2/Locale/Russian.json` | После завершения есть призыв изучить обломки. `src/DeepSpaceSaga.Client/Scenarios/AuroraV2/Locale/Russian.json:218` | Подготовить русские строки и короткие варианты |
| `src/DeepSpaceSaga.Client/Scenarios/AuroraV2/Locale/English.json` | Английская строка предлагает поиск деталей. `src/DeepSpaceSaga.Client/Scenarios/AuroraV2/Locale/English.json:218` | Сохранить те же условия и подстановки на английском |
| `tests/DeepSpaceSaga.Client.Tests/Alpha/Alpha5831.cs` | Новый файл проверок | Проверить AC-01 методами ниже |

## Public API after the change

Новые ключи Aurora.Alpha.journal.* в Locale/Russian.json и Locale/English.json. Набор суффиксов указан ниже. Схема файлов прежняя.

## Implementation steps

1. В локалях Aurora v2 добавить группу Aurora.Alpha.journal. Сохранить существующие ключи загрузки и типы подстановок.
2. Ключи choose, undock, confirm, handoff, inspect, return, restock, unpaid, inTime. Для inTime дать краткую строку «Прибыли вовремя. Передайте до выхода из зоны» и равнозначный английский текст. Для передачи подставить {target} и {count}. Для возврата различить оплаченную доставку и возврат просроченного груза.
3. Для пары словарей сравнить ключи и параметры. В каждом состоянии проверить разные значения, пропуск перевода должен падать в проверке.

## Out of scope

Без автопринятия, автосдачи, новых горячих клавиш и без выдачи координат неоткрытых объектов.

## Invariants

Ключи и подстановки совпадают на двух языках. `DB/Documentation/01-Requirements/EngineRequirements.md:161`.

Ни подсказка, ни просмотр прогноза не подтверждают действие. Скан однократный, бой у базы добровольный. См. `DB/Documentation/01-Requirements/EngineRequirements.md:7`.

## Tests

Будущие проверки для AC-01. Проект `tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj`. Каждый метод ниже запускать отдельно. Наблюдаемый результат указан в Why.

- `DeepSpaceSaga.Client.Tests.Alpha5831.BothLanguagesMatch`
- `DeepSpaceSaga.Client.Tests.Alpha5831.MissingVariantIsDetected`

Из корня DSS, после загрузки функции из [регламента проверки](../../../AlphaChecks.md). Функция задаёт абсолютный --results-directory и ограничивает дерево процесса 300000 мс.

```powershell
Invoke-DssAlphaChecks -Case 5831 -Project 'tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj' -Methods @('DeepSpaceSaga.Client.Tests.Alpha5831.BothLanguagesMatch', 'DeepSpaceSaga.Client.Tests.Alpha5831.MissingVariantIsDetected') -Files @('src/DeepSpaceSaga.Client/Scenarios/AuroraV2/Locale/Russian.json', 'src/DeepSpaceSaga.Client/Scenarios/AuroraV2/Locale/English.json', 'tests/DeepSpaceSaga.Client.Tests/Alpha/Alpha5831.cs')
```

## Definition of Done

- Результат AC-01 воспроизведён, включая отрицательный случай. Проверены все перечисленные методы, приложены команды и результаты сборки и форматирования.
- Изменены только указанные файлы. Отдельно перечислены существующие падения, новые блокируют приёмку. Изменение интерфейса соответствует разделу Public API.
- Нет скрытых предположений и незакрытых зависимостей. Отметки о нативной и продуктовой проверке допустимы только при прямом наблюдении.

## Self-containment check

Граница — content-data, файлов с проверками — 3. Исходные условия и ожидаемый результат заданы выше. На уровне истории проверить следующий сценарий. Открыть Ctrl+J после загрузки с пассажиром и грузом, передать один заказ и найти второй. Затем показать отличие оплаченного заказа от завершённого рейса.

## Исполнение

Подготовлены 16 пар строк. Срок перевозки объяснён через удержание зоны. Оплата, зачёт рейса, расторжение и сброс курса имеют отдельные подписи. Сборка Release и scoped format пройдены. Журналы в каталоге 31 [реестра](../../Tickets.md). До публикации истории тесты NOT RUN. Запланированы методы Alpha5831 из раздела Tests и соседние сценарии.
