---
epic: EP-0059-alpha-voyage
story: EP-0059-US-0005-return-range
ticket: EP-0059-US-0005-TK-0004-warning
title: "Показать дефицит до выхода из магазина и перед курсом"
stage: implemented
approval_kind: workflow
layer: client
depends_on: ["EP-0059-US-0005-TK-0003-reserve"]
files_touched: 4
serves: ["AC-04"]
created: 2026-12-24T06:54:11Z
revision: 2
---

# Показать дефицит до выхода из магазина и перед курсом

[История](../EP-0059-US-0005-return-range.md) · [Эпик](../../Documentation.md) · [Проверки](../../../AlphaChecks.md)

## Why

Я вижу, хватит ли запаса до маяка и какова дополнительная потребность для обратного пути. Могу заправиться, выполнить ещё один заказ или принять риск. Если лечу дальше после финала, предупреждение остаётся понятным.

**AC-04**. При 56 кг на контрольной геометрии выделена нехватка на полный путь, при 110 кг нет дефицита по прямой. Просмотр и предупреждение не подтверждают приказ и не запрещают скан.

## Decisions

D-01. «Ты работаешь сам». [Полный запрос](../../Documentation.md). Отдельного продуктового решения по этому тикету нет.

## Assumptions

A5. Показать расчётный ориентир по прямой до центра и обратно к центру станции для сравнения. Обратный путь доброволен. Реальный расход при отклонениях может быть выше, разворот в зоне может сократить путь.

Зависимости — [EP-0059-US-0005-TK-0003](../EP-0059-US-0005-TK-0003-reserve/EP-0059-US-0005-TK-0003-reserve.md).

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Client/UI/Screens/Station/AuroraShopScreen.cs` | Выбор действия и подтверждение сделки используют одну область. `src/DeepSpaceSaga.Client/UI/Screens/Station/AuroraShopScreen.cs:315` | Показать ориентир у пополнения и после установки |
| `src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.RouteEditor.cs` | В редакторе есть завершение по радиусу цели и отдельный старт. `src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.RouteEditor.cs:208` | Отделить ориентир от реального прогноза приказа |
| `src/DeepSpaceSaga.Client/UI/Screens/Station/BeaconReserveView.cs` | Новый файл в рамках тикета | Общий показ двух плеч и неизвестного состояния |
| `tests/DeepSpaceSaga.Client.Tests/Alpha/Alpha5954.cs` | Новый файл проверок | Проверить AC-04 методами ниже |

## Public API after the change

No API change

## Implementation steps

1. Вывести обе оценки из BeaconRange, остаток и дефицит. Сравнивать исходные величины до округления. При малом ненулевом дефиците не показывать ноль. При null обозначить неизвестность.
2. На карточке курса к маяку не складывать резерв повторно с прогнозом полёта. Выделить вариант без запаса на обратный путь, оставить текущие условия скана. Сверить реальное возвращение и повторную стыковку отдельным наблюдением, включая длинный разворот.

## Out of scope

Не устанавливать обязательный минимум 110 кг. Не менять автопилот, траекторию, разрешение скана или критерий 5–8 договоров. Не вводить физику EP-0054.

## Invariants

Показывать только подтверждённое состояние. Не блокировать рендер запросом мира. `DB/Documentation/01-Requirements/EngineRequirements.md:20`.

Ресурсы списывает Engine. Оплаченный договор и возвращение в порт учитываются раздельно. См. `src/DeepSpaceSaga.Engine/SimulationEngine.AuroraDelivery.cs:177`.

## Tests

Будущие проверки для AC-04. Проект `tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj`. Каждый метод ниже запускать отдельно. Наблюдаемый результат указан в Why.

- `DeepSpaceSaga.Client.Tests.Alpha5954.FiftySixVsOneTen`
- `DeepSpaceSaga.Client.Tests.Alpha5954.FractionalShortfall`
- `DeepSpaceSaga.Client.Tests.Alpha5954.UnknownIsNotSafe`
- `DeepSpaceSaga.Client.Tests.Alpha5954.NoForcedReturn`

Из корня DSS, после загрузки функции из [регламента проверки](../../../AlphaChecks.md). Функция задаёт абсолютный --results-directory и ограничивает дерево процесса 300000 мс.

```powershell
Invoke-DssAlphaChecks -Case 5954 -Project 'tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj' -Methods @('DeepSpaceSaga.Client.Tests.Alpha5954.FiftySixVsOneTen', 'DeepSpaceSaga.Client.Tests.Alpha5954.FractionalShortfall', 'DeepSpaceSaga.Client.Tests.Alpha5954.UnknownIsNotSafe', 'DeepSpaceSaga.Client.Tests.Alpha5954.NoForcedReturn') -Files @('src/DeepSpaceSaga.Client/UI/Screens/Station/AuroraShopScreen.cs', 'src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.RouteEditor.cs', 'src/DeepSpaceSaga.Client/UI/Screens/Station/BeaconReserveView.cs', 'tests/DeepSpaceSaga.Client.Tests/Alpha/Alpha5954.cs')
```

## Definition of Done

- Результат AC-04 воспроизведён, включая отрицательный случай. Проверены все перечисленные методы, приложены команды и результаты сборки и форматирования.
- Изменены только указанные файлы. Отдельно перечислены существующие падения, новые блокируют приёмку. Изменение интерфейса соответствует разделу Public API.
- Нет скрытых предположений и незакрытых зависимостей. Отметки о нативной и продуктовой проверке допустимы только при прямом наблюдении.

## Self-containment check

Граница — client, файлов с проверками — 4. Исходные условия и ожидаемый результат заданы выше. На уровне истории проверить следующий сценарий. На «Стриже» сравнить 56 и 110 кг в расчётном примере от центра станции. В отдельном прохождении после скана фактически вернуться и состыковаться, записать расход и манёвры.

## Исполнение

Ориентир выделен отдельно в журнале, магазине носителя и редакторе курса через маяк. Сравнение до округления, при дефиците меньше сотой выводится верхняя граница. Управление и доступность скана прежние. Сборка Release и проверка формата изменённых файлов C# прошли. Журналы в каталоге 54 [реестра](../../Tickets.md). Тесты на этом этапе NOT RUN. Методы из Tests и регрессии запланированы после публикации всех тикетов US-0005.
