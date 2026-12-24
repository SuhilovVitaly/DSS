---
epic: EP-0059-alpha-voyage
story: EP-0059-US-0005-return-range
ticket: EP-0059-US-0005-TK-0003-reserve
title: "Объяснить разницу между сканом и обратным рейсом"
stage: implemented
approval_kind: workflow
layer: content-data
depends_on: ["EP-0059-US-0005-TK-0002-estimate"]
files_touched: 3
serves: ["AC-03"]
created: 2026-12-24T06:54:11Z
revision: 2
---

# Объяснить разницу между сканом и обратным рейсом

[История](../EP-0059-US-0005-return-range.md) · [Эпик](../../Documentation.md) · [Проверки](../../../AlphaChecks.md)

## Why

Я вижу, хватит ли запаса до маяка и какова дополнительная потребность для обратного пути. Могу заправиться, выполнить ещё один заказ или принять риск. Если лечу дальше после финала, предупреждение остаётся понятным.

**AC-03**. В RU и EN различимы путь до центра, весь путь через центр в порт, текущий запас и отсутствие оценки.

## Decisions

D-01. «Ты работаешь сам». [Полный запрос](../../Documentation.md). Отдельного продуктового решения по этому тикету нет.

## Assumptions

A5. Показать расчётный ориентир по прямой до центра и обратно к центру станции для сравнения. Обратный путь доброволен. Реальный расход при отклонениях может быть выше, разворот в зоне может сократить путь.

Зависимости — [EP-0059-US-0005-TK-0002](../EP-0059-US-0005-TK-0002-estimate/EP-0059-US-0005-TK-0002-estimate.md).

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Client/Scenarios/AuroraV2/Locale/Russian.json` | После завершения есть призыв изучить обломки. `src/DeepSpaceSaga.Client/Scenarios/AuroraV2/Locale/Russian.json:218` | Подготовить русские строки и короткие варианты |
| `src/DeepSpaceSaga.Client/Scenarios/AuroraV2/Locale/English.json` | Английская строка предлагает поиск деталей. `src/DeepSpaceSaga.Client/Scenarios/AuroraV2/Locale/English.json:218` | Сохранить те же условия и подстановки на английском |
| `tests/DeepSpaceSaga.Client.Tests/Alpha/Alpha5953.cs` | Новый файл проверок | Проверить AC-03 методами ниже |

## Public API after the change

Новые ключи Aurora.Alpha.reserve.* в Locale/Russian.json и Locale/English.json. Набор суффиксов указан ниже. Схема файлов прежняя.

## Implementation steps

1. В локалях Aurora v2 добавить группу Aurora.Alpha.reserve. Сохранить существующие ключи загрузки и типы подстановок.
2. Ключи outbound, round, available, short, estimate и unknown. Указать «по прямой через центр, манёвры изменят расход». Не обещать автоматического возвращения и не утверждать, что в радиусе нельзя сканировать.
3. Для пары словарей сравнить ключи и параметры. В каждом состоянии проверить разные значения, пропуск перевода должен падать в проверке.

## Out of scope

Не устанавливать обязательный минимум 110 кг. Не менять автопилот, траекторию, разрешение скана или критерий 5–8 договоров. Не вводить физику EP-0054.

## Invariants

Ключи и подстановки совпадают на двух языках. `DB/Documentation/01-Requirements/EngineRequirements.md:161`.

Ресурсы списывает Engine. Оплаченный договор и возвращение в порт учитываются раздельно. См. `src/DeepSpaceSaga.Engine/SimulationEngine.AuroraDelivery.cs:177`.

## Tests

Будущие проверки для AC-03. Проект `tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj`. Каждый метод ниже запускать отдельно. Наблюдаемый результат указан в Why.

- `DeepSpaceSaga.Client.Tests.Alpha5953.BothLanguagesMatch`
- `DeepSpaceSaga.Client.Tests.Alpha5953.MissingVariantIsDetected`

Из корня DSS, после загрузки функции из [регламента проверки](../../../AlphaChecks.md). Функция задаёт абсолютный --results-directory и ограничивает дерево процесса 300000 мс.

```powershell
Invoke-DssAlphaChecks -Case 5953 -Project 'tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj' -Methods @('DeepSpaceSaga.Client.Tests.Alpha5953.BothLanguagesMatch', 'DeepSpaceSaga.Client.Tests.Alpha5953.MissingVariantIsDetected') -Files @('src/DeepSpaceSaga.Client/Scenarios/AuroraV2/Locale/Russian.json', 'src/DeepSpaceSaga.Client/Scenarios/AuroraV2/Locale/English.json', 'tests/DeepSpaceSaga.Client.Tests/Alpha/Alpha5953.cs')
```

## Definition of Done

- Результат AC-03 воспроизведён, включая отрицательный случай. Проверены все перечисленные методы, приложены команды и результаты сборки и форматирования.
- Изменены только указанные файлы. Отдельно перечислены существующие падения, новые блокируют приёмку. Изменение интерфейса соответствует разделу Public API.
- Нет скрытых предположений и незакрытых зависимостей. Отметки о нативной и продуктовой проверке допустимы только при прямом наблюдении.

## Self-containment check

Граница — content-data, файлов с проверками — 3. Исходные условия и ожидаемый результат заданы выше. На уровне истории проверить следующий сценарий. На «Стриже» сравнить 56 и 110 кг в расчётном примере от центра станции. В отдельном прохождении после скана фактически вернуться и состыковаться, записать расход и манёвры.

## Исполнение

Ключи reserve проверяются в обеих локалях, включая подстановки и удалённый вариант. Сборка Release и проверка формата изменённых файлов C# прошли. Журналы в каталоге 53 [реестра](../../Tickets.md). Тесты на этом этапе NOT RUN. Методы из Tests и регрессии запланированы после публикации всех тикетов US-0005.
