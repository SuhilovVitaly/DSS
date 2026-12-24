---
epic: EP-0059-alpha-voyage
story: EP-0059-US-0005-return-range
ticket: EP-0059-US-0005-TK-0002-estimate
title: "Вычислить потребность для двух плеч без списания"
stage: implemented
approval_kind: workflow
layer: engine
depends_on: ["EP-0059-US-0005-TK-0001-range"]
files_touched: 4
serves: ["AC-02"]
created: 2026-12-24T06:54:11Z
revision: 2
---

# Вычислить потребность для двух плеч без списания

[История](../EP-0059-US-0005-return-range.md) · [Эпик](../../Documentation.md) · [Проверки](../../../AlphaChecks.md)

## Why

Я вижу, хватит ли запаса до маяка и какова дополнительная потребность для обратного пути. Могу заправиться, выполнить ещё один заказ или принять риск. Если лечу дальше после финала, предупреждение остаётся понятным.

**AC-02**. При расстоянии 1 064 км, эффективности 20 км/кг и старте из центра порта оценки 53,2 и 106,4 кг. После разворота и Load результат относится к текущей позиции.

## Decisions

D-01. «Ты работаешь сам». [Полный запрос](../../Documentation.md). Отдельного продуктового решения по этому тикету нет.

## Assumptions

A5. Показать расчётный ориентир по прямой до центра и обратно к центру станции для сравнения. Обратный путь доброволен. Реальный расход при отклонениях может быть выше, разворот в зоне может сократить путь.

Зависимости — [EP-0059-US-0005-TK-0001](../EP-0059-US-0005-TK-0001-range/EP-0059-US-0005-TK-0001-range.md).

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Engine/SimulationEngine.AuroraShop.cs` | Для корпуса рассчитывают зачёт 70% и доплату. `src/DeepSpaceSaga.Engine/SimulationEngine.AuroraShop.cs:41` | Добавить к ProjectShop оценку пути |
| `src/DeepSpaceSaga.Engine/SimulationEngine.RescueShuttle.cs` | Дальность учитывает дробное использование топлива. `src/DeepSpaceSaga.Engine/SimulationEngine.RescueShuttle.cs:98` | Использовать КПД и дробный остаток текущего корабля |
| `src/DeepSpaceSaga.Engine/SimulationEngine.BeaconRange.cs` | Новый файл в рамках тикета | Сопоставить известные сигналы с текущим положением |
| `tests/DeepSpaceSaga.Engine.Tests/Alpha/Alpha5952.cs` | Новый файл проверок | Проверить AC-02 методами ниже |

## Public API after the change

Заполнять AuroraShop.BeaconRange из TK-0001 для известной цели, без записи в Save22.

## Implementation steps

1. Для живого лёгкого носителя с открытыми сигналами и без зарезервированного рейса получить положение на подтверждённом времени. Иначе вернуть null. Считать d1 от борта до маяка и d2 между маяком и станцией через DistanceKm.
2. При КПД k вернуть d1/k и (d1+d2)/k без раннего округления, отдельно фактический доступный остаток. При недоступных данных вернуть null. У сканировавшего борта явно сохранить смысл сравнения через центр, без требования повторного посещения. Исключить списание или резервирование.

## Out of scope

Не устанавливать обязательный минимум 110 кг. Не менять автопилот, траекторию, разрешение скана или критерий 5–8 договоров. Не вводить физику EP-0054.

## Invariants

Проверки принадлежат Engine. Повтор доставки команды не дублирует последствия. `DB/Documentation/01-Requirements/EngineRequirements.md:53`.

Ресурсы списывает Engine. Оплаченный договор и возвращение в порт учитываются раздельно. См. `src/DeepSpaceSaga.Engine/SimulationEngine.AuroraDelivery.cs:177`.

## Tests

Будущие проверки для AC-02. Проект `tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj`. Каждый метод ниже запускать отдельно. Наблюдаемый результат указан в Why.

- `DeepSpaceSaga.Engine.Tests.Alpha5952.TwoLegExample`
- `DeepSpaceSaga.Engine.Tests.Alpha5952.MovingStart`
- `DeepSpaceSaga.Engine.Tests.Alpha5952.UnknownAndReserved`
- `DeepSpaceSaga.Engine.Tests.Alpha5952.LoadKeepsEstimate`

Из корня DSS, после загрузки функции из [регламента проверки](../../../AlphaChecks.md). Функция задаёт абсолютный --results-directory и ограничивает дерево процесса 300000 мс.

```powershell
Invoke-DssAlphaChecks -Case 5952 -Project 'tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj' -Methods @('DeepSpaceSaga.Engine.Tests.Alpha5952.TwoLegExample', 'DeepSpaceSaga.Engine.Tests.Alpha5952.MovingStart', 'DeepSpaceSaga.Engine.Tests.Alpha5952.UnknownAndReserved', 'DeepSpaceSaga.Engine.Tests.Alpha5952.LoadKeepsEstimate') -Files @('src/DeepSpaceSaga.Engine/SimulationEngine.AuroraShop.cs', 'src/DeepSpaceSaga.Engine/SimulationEngine.RescueShuttle.cs', 'src/DeepSpaceSaga.Engine/SimulationEngine.BeaconRange.cs', 'tests/DeepSpaceSaga.Engine.Tests/Alpha/Alpha5952.cs')
```

## Definition of Done

- Результат AC-02 воспроизведён, включая отрицательный случай. Проверены все перечисленные методы, приложены команды и результаты сборки и форматирования.
- Изменены только указанные файлы. Отдельно перечислены существующие падения, новые блокируют приёмку. Изменение интерфейса соответствует разделу Public API.
- Нет скрытых предположений и незакрытых зависимостей. Отметки о нативной и продуктовой проверке допустимы только при прямом наблюдении.

## Self-containment check

Граница — engine, файлов с проверками — 4. Исходные условия и ожидаемый результат заданы выше. На уровне истории проверить следующий сценарий. На «Стриже» сравнить 56 и 110 кг в расчётном примере от центра станции. В отдельном прохождении после скана фактически вернуться и состыковаться, записать расход и манёвры.

## Исполнение

Для живого носителя используются текущая позиция и оба известных сигнала. Прогноз не резервирует топливо и отсутствует при действующей резервации. Сборка Release и проверка формата изменённых файлов C# прошли. Журналы в каталоге 52 [реестра](../../Tickets.md). Тесты на этом этапе NOT RUN. Методы из Tests и регрессии запланированы после публикации всех тикетов US-0005.
