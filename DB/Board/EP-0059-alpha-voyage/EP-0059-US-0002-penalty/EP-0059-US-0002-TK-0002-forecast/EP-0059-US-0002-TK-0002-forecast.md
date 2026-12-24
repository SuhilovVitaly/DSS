---
epic: EP-0059-alpha-voyage
story: EP-0059-US-0002-penalty
ticket: EP-0059-US-0002-TK-0002-forecast
title: "Использовать единый расчёт отказа и исполнения"
stage: implemented
approval_kind: workflow
layer: engine
depends_on: ["EP-0059-US-0002-TK-0001-penalty"]
files_touched: 4
serves: ["AC-02"]
created: 2026-12-24T06:54:11Z
revision: 2
---

# Использовать единый расчёт отказа и исполнения

[История](../EP-0059-US-0002-penalty.md) · [Эпик](../../Documentation.md) · [Проверки](../../../AlphaChecks.md)

## Why

Перед расторжением я вижу списание, новый долг и необходимость вернуть груз или пассажира. Могу закрыть вопрос без штрафа. Если условия изменились, решение требуется заново.

**AC-02**. При 10/25 оценка и факт дают 10 и 15. При 25/25 долг не растёт. Вне порта пассажир остаётся, в порту освобождается. Повтор команды не удваивает потери.

## Decisions

D-01. «Ты работаешь сам». [Полный запрос](../../Documentation.md). Отдельного продуктового решения по этому тикету нет.

## Assumptions

A2. Текст действия «Расторгнуть», действие выхода «Назад». Без подтверждения команда не создаётся.

Зависимости — [EP-0059-US-0002-TK-0001](../EP-0059-US-0002-TK-0001-penalty/EP-0059-US-0002-TK-0001-penalty.md).

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Engine/SimulationEngine.AuroraDelivery.cs` | Штраф сначала расходует деньги, остаток увеличивает долг. `src/DeepSpaceSaga.Engine/SimulationEngine.AuroraDelivery.cs:146` | Выделить чистый расчёт из FailOrder |
| `src/DeepSpaceSaga.Engine/SimulationEngine.AuroraOrders.cs` | Расчёт маршрута выполняется для отдельного предложения. `src/DeepSpaceSaga.Engine/SimulationEngine.AuroraOrders.cs:43` | Проецировать оценки по активным договорам |
| `src/DeepSpaceSaga.Engine/SimulationEngine.DemoCampaign.cs` | У отмены активного заказа главы отдельная ветвь. `src/DeepSpaceSaga.Engine/SimulationEngine.DemoCampaign.cs:191` | Проверить актуальность параметров при подтверждении |
| `tests/DeepSpaceSaga.Engine.Tests/Alpha/Alpha5922.cs` | Новый файл проверок | Проверить AC-02 методами ниже |

## Public API after the change

Заполнять Cancellations. Для команды сравнивать ожидаемую разбивку из TK-0001 с новой при наличии, код отказа quote_changed.

## Implementation steps

1. Для каждого активного заказа вычислить Debit=min(баланс, штраф), AddedDebt=штраф−Debit, ReturnRequired для груза и пассажира вне порта. Удержать прежний порядок обработки просрочки.
2. Вычислять заново в момент исполнения. Отклонить устаревший запрос при изменении условий до списания. Сверить доставку в срок, пропуск срока на 1 мс, повтор по ID и перезагрузку. При несовпадении ExpectedCancellation с авторитетным расчётом вернуть quote_changed. Для прежнего запроса без поля оставить прежние правила.

## Out of scope

Не менять размер штрафа или переносить его в UI. Не пересчитывать штраф ранее закрытых договоров.

## Invariants

Проверки принадлежат Engine. Повтор доставки команды не дублирует последствия. `DB/Documentation/01-Requirements/EngineRequirements.md:53`.

Ресурсы списывает Engine. Оплаченный договор и возвращение в порт учитываются раздельно. См. `src/DeepSpaceSaga.Engine/SimulationEngine.AuroraDelivery.cs:177`.

## Tests

Будущие проверки для AC-02. Проект `tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj`. Каждый метод ниже запускать отдельно. Наблюдаемый результат указан в Why.

- `DeepSpaceSaga.Engine.Tests.Alpha5922.ChargeAndDebt`
- `DeepSpaceSaga.Engine.Tests.Alpha5922.AtPortVsInSpace`
- `DeepSpaceSaga.Engine.Tests.Alpha5922.ExpiredAndReplay`

Из корня DSS, после загрузки функции из [регламента проверки](../../../AlphaChecks.md). Функция задаёт абсолютный --results-directory и ограничивает дерево процесса 300000 мс.

```powershell
Invoke-DssAlphaChecks -Case 5922 -Project 'tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj' -Methods @('DeepSpaceSaga.Engine.Tests.Alpha5922.ChargeAndDebt', 'DeepSpaceSaga.Engine.Tests.Alpha5922.AtPortVsInSpace', 'DeepSpaceSaga.Engine.Tests.Alpha5922.ExpiredAndReplay') -Files @('src/DeepSpaceSaga.Engine/SimulationEngine.AuroraDelivery.cs', 'src/DeepSpaceSaga.Engine/SimulationEngine.AuroraOrders.cs', 'src/DeepSpaceSaga.Engine/SimulationEngine.DemoCampaign.cs', 'tests/DeepSpaceSaga.Engine.Tests/Alpha/Alpha5922.cs')
```

## Definition of Done

- Результат AC-02 воспроизведён, включая отрицательный случай. Проверены все перечисленные методы, приложены команды и результаты сборки и форматирования.
- Изменены только указанные файлы. Отдельно перечислены существующие падения, новые блокируют приёмку. Изменение интерфейса соответствует разделу Public API.
- Нет скрытых предположений и незакрытых зависимостей. Отметки о нативной и продуктовой проверке допустимы только при прямом наблюдении.

## Self-containment check

Граница — engine, файлов с проверками — 4. Исходные условия и ожидаемый результат заданы выше. На уровне истории проверить следующий сценарий. На 10 ₮ наличных и штрафе 25 ₮ показать списание 10 и прирост долга 15. Сравнить отказ на станции и в полёте, отменить подтверждение, затем повторить после Load.

## Исполнение

Расчёт снимка и фактическое списание используют одну функцию. До изменения мира сравнивается подтверждённая разбивка. Прежняя команда без оценки по-прежнему допустима. Сборка Release и проверка формата изменённых файлов C# прошли. Журналы в каталоге 22 [реестра](../../Tickets.md). Тесты на этом этапе NOT RUN. Методы из Tests и регрессии запланированы после публикации всех тикетов US-0002.
