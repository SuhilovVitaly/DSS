---
epic: EP-0059-alpha-voyage
story: EP-0059-US-0001-shared-trip
ticket: EP-0059-US-0001-TK-0002-combine
title: "Оценить один вылет и возврат с разгрузкой"
stage: implemented
approval_kind: workflow
layer: engine
depends_on: ["EP-0059-US-0001-TK-0001-quote"]
files_touched: 4
serves: ["AC-02"]
created: 2026-12-24T06:54:11Z
revision: 2
---

# Оценить один вылет и возврат с разгрузкой

[История](../EP-0059-US-0001-shared-trip.md) · [Эпик](../../Documentation.md) · [Проверки](../../../AlphaChecks.md)

## Why

Перед вылетом я вижу общую выплату за пассажира и груз к одному пирсу. Понимаю, какие запасы потребуются на возврат. Если целей несколько, игра честно ограничивает оценку.

**AC-02**. Для двух договоров по 300, долга 25 и пополнения 50 прогноз равен 525 ₮. При двух целях чисел нет. Просмотр не меняет кошелёк, время и RNG.

## Decisions

D-01. «Ты работаешь сам». [Полный запрос](../../Documentation.md). Отдельного продуктового решения по этому тикету нет.

## Assumptions

A1. Оценивать только активные перевозки из порта с единой целью. На обратном пути не учитывать доставленных пассажиров. Долг и стоимость пополнения показывать раздельно.

Зависимости — [EP-0059-US-0001-TK-0001](../EP-0059-US-0001-TK-0001-quote/EP-0059-US-0001-TK-0001-quote.md).

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Engine/SimulationEngine.AuroraOrders.cs` | Расчёт маршрута выполняется для отдельного предложения. `src/DeepSpaceSaga.Engine/SimulationEngine.AuroraOrders.cs:43` | Строить оценку при проекции договоров |
| `src/DeepSpaceSaga.Engine/SimulationEngine.PassengerCapacity.cs` | Питание главы учитывает уже использованную долю дня. `src/DeepSpaceSaga.Engine/SimulationEngine.PassengerCapacity.cs:82` | Использовать фактический остаток питания |
| `src/DeepSpaceSaga.Engine/SimulationEngine.ChapterTripEstimate.cs` | Новый файл в рамках тикета | Подсчитать путь, переменный состав и цену по каталогу |
| `tests/DeepSpaceSaga.Engine.Tests/Alpha/Alpha5912.cs` | Новый файл проверок | Проверить AC-02 методами ниже |

## Public API after the change

Заполнять TripEstimate из TK-0001 на каждом снимке. Никаких изменений команд и Save22.

## Implementation steps

1. На причале взять активные cargo и passenger. Нет договоров — null. Разные цели, активная разведка или база вместе с ними — mixed. Исключить оплаченные.
2. Для одной цели использовать расстояние d от станции в км, скорость v в км/с и КПД k в км/кг. Топливо 2d/k. На каждое плечо (d/v + 15) × 300
3. 86400 игровых суток. Умножить первое на людей на борту, второе на остающихся после высадки, сложить.
4. Округлить суммарные кг и человеко-дни вверх отдельно для цены из каталога. Из суммы выплат вычесть min(долг, сумма) и эту цену. Дефицит сравнивать до округления с дробным топливом и остатком еды. При обоих дефицитах сначала fuel. Повторить после загрузки.

## Out of scope

Не строить оптимальный маршрут. Без автосписаний, изменения дедлайнов и гарантии остатка при манёврах.

## Invariants

Проверки принадлежат Engine. Повтор доставки команды не дублирует последствия. `DB/Documentation/01-Requirements/EngineRequirements.md:53`.

Ресурсы списывает Engine. Оплаченный договор и возвращение в порт учитываются раздельно. См. `src/DeepSpaceSaga.Engine/SimulationEngine.AuroraDelivery.cs:177`.

## Tests

Будущие проверки для AC-02. Проект `tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj`. Каждый метод ниже запускать отдельно. Наблюдаемый результат указан в Why.

- `DeepSpaceSaga.Engine.Tests.Alpha5912.TwoOrdersOneRefill`
- `DeepSpaceSaga.Engine.Tests.Alpha5912.OnePassengerOut`
- `DeepSpaceSaga.Engine.Tests.Alpha5912.MixedOrEmpty`
- `DeepSpaceSaga.Engine.Tests.Alpha5912.DebtAndFraction`

Из корня DSS, после загрузки функции из [регламента проверки](../../../AlphaChecks.md). Функция задаёт абсолютный --results-directory и ограничивает дерево процесса 300000 мс.

```powershell
Invoke-DssAlphaChecks -Case 5912 -Project 'tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj' -Methods @('DeepSpaceSaga.Engine.Tests.Alpha5912.TwoOrdersOneRefill', 'DeepSpaceSaga.Engine.Tests.Alpha5912.OnePassengerOut', 'DeepSpaceSaga.Engine.Tests.Alpha5912.MixedOrEmpty', 'DeepSpaceSaga.Engine.Tests.Alpha5912.DebtAndFraction') -Files @('src/DeepSpaceSaga.Engine/SimulationEngine.AuroraOrders.cs', 'src/DeepSpaceSaga.Engine/SimulationEngine.PassengerCapacity.cs', 'src/DeepSpaceSaga.Engine/SimulationEngine.ChapterTripEstimate.cs', 'tests/DeepSpaceSaga.Engine.Tests/Alpha/Alpha5912.cs')
```

## Definition of Done

- Результат AC-02 воспроизведён, включая отрицательный случай. Проверены все перечисленные методы, приложены команды и результаты сборки и форматирования.
- Изменены только указанные файлы. Отдельно перечислены существующие падения, новые блокируют приёмку. Изменение интерфейса соответствует разделу Public API.
- Нет скрытых предположений и незакрытых зависимостей. Отметки о нативной и продуктовой проверке допустимы только при прямом наблюдении.

## Self-containment check

Граница — engine, файлов с проверками — 4. Исходные условия и ожидаемый результат заданы выше. На уровне истории проверить следующий сценарий. Сравнить два заказа по 300 ₮ к одному пирсу с одиночным и с двумя разными целями. Сумма общего пополнения за один маршрут учитывается один раз.

## Исполнение

Одна цена на весь путь. Оставшаяся еда учитывает неполный день, пассажир высаживается до обратного плеча. Новых полей Save22 нет. Сборка Release и проверка формата изменённых файлов C# прошли. Журналы в каталоге 12 [реестра](../../Tickets.md). Тесты на этом этапе NOT RUN. Методы из Tests и регрессии запланированы после публикации всех тикетов US-0001.
