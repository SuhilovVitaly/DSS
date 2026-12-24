---
epic: EP-0059-alpha-voyage
story: EP-0059-US-0003-kit
ticket: EP-0059-US-0003-TK-0003-threshold
title: "Посчитать недостающую сумму из текущих предложений"
stage: approved
approval_kind: workflow
layer: engine
depends_on: ["EP-0059-US-0003-TK-0002-basket"]
files_touched: 2
serves: ["AC-03"]
created: 2026-12-24T06:54:11Z
revision: 2
---

# Посчитать недостающую сумму из текущих предложений

[История](../EP-0059-US-0003-kit.md) · [Эпик](../../Documentation.md) · [Проверки](../../../AlphaChecks.md)

## Why

Я вижу разницу между ценой корпуса и реальной доплатой. Могу отложить сделку, вернуться к ней и понять, сколько ещё заработать. Отличаю оптику от прибора для поиска обломков.

**AC-03**. Нулевой баланс даёт нехватку 1 550 при штатных ценах. После обмена остаётся цена сканера. Свой сканер на хранении не требует денег.

## Decisions

D-01. «Ты работаешь сам». [Полный запрос](../../Documentation.md). Отдельного продуктового решения по этому тикету нет.

## Assumptions

A3. Сравнение стоимости показывает только корпус и сканер. Отдельно видны запас, фактическое наличие товара, место, цена выбранной операции и отсутствие гарантии обратной дороги.

Зависимости — [EP-0059-US-0003-TK-0002](../EP-0059-US-0003-TK-0002-basket/EP-0059-US-0003-TK-0002-basket.md).

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Engine/SimulationEngine.AuroraShop.cs` | Для корпуса рассчитывают зачёт 70% и доплату. `src/DeepSpaceSaga.Engine/SimulationEngine.AuroraShop.cs:41` | Сформировать цель магазина рядом с индивидуальными предложениями |
| `tests/DeepSpaceSaga.Engine.Tests/Alpha/Alpha5933.cs` | Новый файл проверок | Проверить AC-03 методами ниже |

## Public API after the change

Заполнять AuroraShop.Goal из TK-0002 только на станции. Приоритет препятствий flight → stockout → slot.

## Implementation steps

1. На причале взять Due корпуса для шаттла, иначе 0. Для исправного установленного или хранимого wreck принять денежную потребность 0. Для остальных взять Due сканера. Missing=max(0, сумма−баланс).
2. Проверять состояние отдельно. При занятой платформе предложить заменить или снять. Заблокированный или отсутствующий товар не объявлять доступным. После снятия, обмена, отказа и загрузки пересчитать без мутации ledger. При неисправном установленном приборе, если нельзя снять или заменить его штатно, не показывать успешное оснащение. Свидетельство установки — работающий модуль.

## Out of scope

Не вводить жёсткий замок «шесть заказов», обязательный бой или единый комплект с автоматической покупкой.

## Invariants

Проверки принадлежат Engine. Повтор доставки команды не дублирует последствия. `DB/Documentation/01-Requirements/EngineRequirements.md:53`.

Ресурсы списывает Engine. Оплаченный договор и возвращение в порт учитываются раздельно. См. `src/DeepSpaceSaga.Engine/SimulationEngine.AuroraDelivery.cs:177`.

## Tests

Будущие проверки для AC-03. Проект `tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj`. Каждый метод ниже запускать отдельно. Наблюдаемый результат указан в Why.

- `DeepSpaceSaga.Engine.Tests.Alpha5933.PriceBoundary`
- `DeepSpaceSaga.Engine.Tests.Alpha5933.StoredIsFree`
- `DeepSpaceSaga.Engine.Tests.Alpha5933.RecomputeOnVisit`

Из корня DSS, после загрузки функции из [регламента проверки](../../../AlphaChecks.md). Функция задаёт абсолютный --results-directory и ограничивает дерево процесса 300000 мс.

```powershell
Invoke-DssAlphaChecks -Case 5933 -Project 'tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj' -Methods @('DeepSpaceSaga.Engine.Tests.Alpha5933.PriceBoundary', 'DeepSpaceSaga.Engine.Tests.Alpha5933.StoredIsFree', 'DeepSpaceSaga.Engine.Tests.Alpha5933.RecomputeOnVisit') -Files @('src/DeepSpaceSaga.Engine/SimulationEngine.AuroraShop.cs', 'tests/DeepSpaceSaga.Engine.Tests/Alpha/Alpha5933.cs')
```

## Definition of Done

- Результат AC-03 воспроизведён, включая отрицательный случай. Проверены все перечисленные методы, приложены команды и результаты сборки и форматирования.
- Изменены только указанные файлы. Отдельно перечислены существующие падения, новые блокируют приёмку. Изменение интерфейса соответствует разделу Public API.
- Нет скрытых предположений и незакрытых зависимостей. Отметки о нативной и продуктовой проверке допустимы только при прямом наблюдении.

## Self-containment check

Граница — engine, файлов с проверками — 2. Исходные условия и ожидаемый результат заданы выше. На уровне истории проверить следующий сценарий. При 1 549 ₮ видно, что не хватает 1 ₮ до оборудования без заправки. При 1 550 ₮ доступен комплект, но запас на перелёт нужно оценить отдельно. После переустановки своего модуля второй оплаты нет.
