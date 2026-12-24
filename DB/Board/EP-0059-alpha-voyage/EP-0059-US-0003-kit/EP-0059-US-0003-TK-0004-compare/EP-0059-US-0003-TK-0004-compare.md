---
epic: EP-0059-alpha-voyage
story: EP-0059-US-0003-kit
ticket: EP-0059-US-0003-TK-0004-compare
title: "Показать доплату и выбор полезного оснащения"
stage: implemented
approval_kind: workflow
layer: client
depends_on: ["EP-0059-US-0003-TK-0003-threshold"]
files_touched: 3
serves: ["AC-04"]
created: 2026-12-24T06:54:11Z
revision: 2
---

# Показать доплату и выбор полезного оснащения

[История](../EP-0059-US-0003-kit.md) · [Эпик](../../Documentation.md) · [Проверки](../../../AlphaChecks.md)

## Why

Я вижу разницу между ценой корпуса и реальной доплатой. Могу отложить сделку, вернуться к ней и понять, сколько ещё заработать. Отличаю оптику от прибора для поиска обломков.

**AC-04**. При отказе от приглашения расчёт по-прежнему доступен. Оптика не закрывает цель. До подтверждения видны доплата, снятый предмет, остаток и отдельное предупреждение о запасах.

## Decisions

D-01. «Ты работаешь сам». [Полный запрос](../../Documentation.md). Отдельного продуктового решения по этому тикету нет.

## Assumptions

A3. Сравнение стоимости показывает только корпус и сканер. Отдельно видны запас, фактическое наличие товара, место, цена выбранной операции и отсутствие гарантии обратной дороги.

Зависимости — [EP-0059-US-0003-TK-0003](../EP-0059-US-0003-TK-0003-threshold/EP-0059-US-0003-TK-0003-threshold.md).

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Client/UI/Screens/Station/AuroraShopScreen.cs` | Выбор действия и подтверждение сделки используют одну область. `src/DeepSpaceSaga.Client/UI/Screens/Station/AuroraShopScreen.cs:315` | Добавить сводку к списку и раскрыть последствия замены |
| `src/DeepSpaceSaga.Client/UI/Screens/Station/ChapterStoreView.cs` | Новый файл в рамках тикета | Подготовить отдельные строки цели и дополнительного оснащения |
| `tests/DeepSpaceSaga.Client.Tests/Alpha/Alpha5934.cs` | Новый файл проверок | Проверить AC-04 методами ниже |

## Public API after the change

No API change

## Implementation steps

1. Показать Goal, суммы и ограничение оценки. Для недоступного блока оставить прежние предложения. Не делать весь комплект условием частичной покупки.
2. Вывести wreck рядом с корпусом. Убрать из первичной продажи альфы trap, rig, kit и optical до подтверждения полезного эффекта. Не убирать доступ к снятию или возврату принадлежащего игроку оборудования. Сохранить доступ к дронам и найму в дополнительных товарах.
3. Не использовать визуальный индекс вместо OfferId. При изменении визита сбросить подтверждение. Проверить два языка, полную платформу и переустановку.

## Out of scope

Не вводить жёсткий замок «шесть заказов», обязательный бой или единый комплект с автоматической покупкой.

## Invariants

Показывать только подтверждённое состояние. Не блокировать рендер запросом мира. `DB/Documentation/01-Requirements/EngineRequirements.md:20`.

Ресурсы списывает Engine. Оплаченный договор и возвращение в порт учитываются раздельно. См. `src/DeepSpaceSaga.Engine/SimulationEngine.AuroraDelivery.cs:177`.

## Tests

Будущие проверки для AC-04. Проект `tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj`. Каждый метод ниже запускать отдельно. Наблюдаемый результат указан в Why.

- `DeepSpaceSaga.Client.Tests.Alpha5934.DeclineThenBuy`
- `DeepSpaceSaga.Client.Tests.Alpha5934.OpticsNotGoal`
- `DeepSpaceSaga.Client.Tests.Alpha5934.OwnedEquipmentRemains`
- `DeepSpaceSaga.Client.Tests.Alpha5934.StaleVisit`

Из корня DSS, после загрузки функции из [регламента проверки](../../../AlphaChecks.md). Функция задаёт абсолютный --results-directory и ограничивает дерево процесса 300000 мс.

```powershell
Invoke-DssAlphaChecks -Case 5934 -Project 'tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj' -Methods @('DeepSpaceSaga.Client.Tests.Alpha5934.DeclineThenBuy', 'DeepSpaceSaga.Client.Tests.Alpha5934.OpticsNotGoal', 'DeepSpaceSaga.Client.Tests.Alpha5934.OwnedEquipmentRemains', 'DeepSpaceSaga.Client.Tests.Alpha5934.StaleVisit') -Files @('src/DeepSpaceSaga.Client/UI/Screens/Station/AuroraShopScreen.cs', 'src/DeepSpaceSaga.Client/UI/Screens/Station/ChapterStoreView.cs', 'tests/DeepSpaceSaga.Client.Tests/Alpha/Alpha5934.cs')
```

## Definition of Done

- Результат AC-04 воспроизведён, включая отрицательный случай. Проверены все перечисленные методы, приложены команды и результаты сборки и форматирования.
- Изменены только указанные файлы. Отдельно перечислены существующие падения, новые блокируют приёмку. Изменение интерфейса соответствует разделу Public API.
- Нет скрытых предположений и незакрытых зависимостей. Отметки о нативной и продуктовой проверке допустимы только при прямом наблюдении.

## Self-containment check

Граница — client, файлов с проверками — 3. Исходные условия и ожидаемый результат заданы выше. На уровне истории проверить следующий сценарий. При 1 549 ₮ видно, что не хватает 1 ₮ до оборудования без заправки. При 1 550 ₮ доступен комплект, но запас на перелёт нужно оценить отдельно. После переустановки своего модуля второй оплаты нет.

## Исполнение

Каталог альфы оставляет доступ к своему оборудованию, исключает повторную покупку скрытых товаров, показывает доплату и состояние прибора. Перед отправкой повторно проверяется визит. Сборка Release и проверка формата изменённых файлов C# прошли. Журналы в каталоге 34 [реестра](../../Tickets.md). Тесты на этом этапе NOT RUN. Методы из Tests и регрессии запланированы после публикации всех тикетов US-0003.
