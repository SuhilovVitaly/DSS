---
epic: EP-0059-alpha-voyage
story: EP-0059-US-0002-penalty
ticket: EP-0059-US-0002-TK-0004-confirm
title: "Подтвердить расторжение для конкретного договора"
stage: implemented
approval_kind: workflow
layer: client
depends_on: ["EP-0059-US-0002-TK-0003-cancel"]
files_touched: 3
serves: ["AC-04"]
created: 2026-12-24T06:54:11Z
revision: 2
---

# Подтвердить расторжение для конкретного договора

[История](../EP-0059-US-0002-penalty.md) · [Эпик](../../Documentation.md) · [Проверки](../../../AlphaChecks.md)

## Why

Перед расторжением я вижу списание, новый долг и необходимость вернуть груз или пассажира. Могу закрыть вопрос без штрафа. Если условия изменились, решение требуется заново.

**AC-04**. Назад и Escape дают ноль отправок. Двойной клик даёт одну. Смена ревизии, цены, статуса или договора закрывает устаревшее подтверждение.

## Decisions

D-01. «Ты работаешь сам». [Полный запрос](../../Documentation.md). Отдельного продуктового решения по этому тикету нет.

## Assumptions

A2. Текст действия «Расторгнуть», действие выхода «Назад». Без подтверждения команда не создаётся.

Зависимости — [EP-0059-US-0002-TK-0003](../EP-0059-US-0002-TK-0003-cancel/EP-0059-US-0002-TK-0003-cancel.md).

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Client/UI/Screens/Station/AuroraShopScreen.cs` | Кнопка сразу отправляет CancelTransportCommand. `src/DeepSpaceSaga.Client/UI/Screens/Station/AuroraShopScreen.cs:180` | Заменить немедленную отправку локальным подтверждением |
| `src/DeepSpaceSaga.Client/UI/Screens/Station/CancelOrderPrompt.cs` | Новый файл в рамках тикета | Зафиксировать предмет, ожидаемую цену и условия возврата |
| `tests/DeepSpaceSaga.Client.Tests/Alpha/Alpha5924.cs` | Новый файл проверок | Проверить AC-04 методами ниже |

## Public API after the change

No API change

## Implementation steps

1. Показать вид заказа, цель, обе суммы и судьбу груза или человека. Без расчёта не подтверждать. Разнести размещение кнопки вызова и опасной кнопки.
2. При подтверждении сверить активный ID, снимок цены и ревизию. Отправить одну команду с исходной оценкой. До квитанции заблокировать повтор. При quote_changed запросить новое решение по свежему снимку.

## Out of scope

Не менять размер штрафа или переносить его в UI. Не пересчитывать штраф ранее закрытых договоров.

## Invariants

Показывать только подтверждённое состояние. Не блокировать рендер запросом мира. `DB/Documentation/01-Requirements/EngineRequirements.md:20`.

Ресурсы списывает Engine. Оплаченный договор и возвращение в порт учитываются раздельно. См. `src/DeepSpaceSaga.Engine/SimulationEngine.AuroraDelivery.cs:177`.

## Tests

Будущие проверки для AC-04. Проект `tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj`. Каждый метод ниже запускать отдельно. Наблюдаемый результат указан в Why.

- `DeepSpaceSaga.Client.Tests.Alpha5924.BackNeverSends`
- `DeepSpaceSaga.Client.Tests.Alpha5924.DoubleClickSendsOnce`
- `DeepSpaceSaga.Client.Tests.Alpha5924.StalePromptCloses`

Из корня DSS, после загрузки функции из [регламента проверки](../../../AlphaChecks.md). Функция задаёт абсолютный --results-directory и ограничивает дерево процесса 300000 мс.

```powershell
Invoke-DssAlphaChecks -Case 5924 -Project 'tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj' -Methods @('DeepSpaceSaga.Client.Tests.Alpha5924.BackNeverSends', 'DeepSpaceSaga.Client.Tests.Alpha5924.DoubleClickSendsOnce', 'DeepSpaceSaga.Client.Tests.Alpha5924.StalePromptCloses') -Files @('src/DeepSpaceSaga.Client/UI/Screens/Station/AuroraShopScreen.cs', 'src/DeepSpaceSaga.Client/UI/Screens/Station/CancelOrderPrompt.cs', 'tests/DeepSpaceSaga.Client.Tests/Alpha/Alpha5924.cs')
```

## Definition of Done

- Результат AC-04 воспроизведён, включая отрицательный случай. Проверены все перечисленные методы, приложены команды и результаты сборки и форматирования.
- Изменены только указанные файлы. Отдельно перечислены существующие падения, новые блокируют приёмку. Изменение интерфейса соответствует разделу Public API.
- Нет скрытых предположений и незакрытых зависимостей. Отметки о нативной и продуктовой проверке допустимы только при прямом наблюдении.

## Self-containment check

Граница — client, файлов с проверками — 3. Исходные условия и ожидаемый результат заданы выше. На уровне истории проверить следующий сценарий. На 10 ₮ наличных и штрафе 25 ₮ показать списание 10 и прирост долга 15. Сравнить отказ на станции и в полёте, отменить подтверждение, затем повторить после Load.

## Исполнение

Расторжение открывает отдельное подтверждение. Escape и Назад очищают выбор, повторный щелчок не создаёт новую команду. Сравнение проводится и при рисовании, и при нажатии. Сборка Release и проверка формата изменённых файлов C# прошли. Журналы в каталоге 24 [реестра](../../Tickets.md). Тесты на этом этапе NOT RUN. Методы из Tests и регрессии запланированы после публикации всех тикетов US-0002.
