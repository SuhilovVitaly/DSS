---
epic: EP-0059-alpha-voyage
story: EP-0059-US-0002-penalty
ticket: EP-0059-US-0002-TK-0001-penalty
title: "Передать разбивку штрафа отдельно от сохранённых обязательств"
stage: implemented
approval_kind: workflow
layer: contracts
depends_on: ["EP-0058-US-0003-TK-0003-course"]
files_touched: 4
serves: ["AC-01"]
created: 2026-12-24T06:54:11Z
revision: 2
---

# Передать разбивку штрафа отдельно от сохранённых обязательств

[История](../EP-0059-US-0002-penalty.md) · [Эпик](../../Documentation.md) · [Проверки](../../../AlphaChecks.md)

## Why

Перед расторжением я вижу списание, новый долг и необходимость вернуть груз или пассажира. Могу закрыть вопрос без штрафа. Если условия изменились, решение требуется заново.

**AC-01**. У активного договора различимы сумма немедленного списания, добавка к долгу и требование возврата. Отсутствие данных отличается от нулевой цены.

## Decisions

D-01. «Ты работаешь сам». [Полный запрос](../../Documentation.md). Отдельного продуктового решения по этому тикету нет.

## Assumptions

A2. Текст действия «Расторгнуть», действие выхода «Назад». Без подтверждения команда не создаётся.

Зависимости — [EP-0058-US-0003-TK-0003](../../../EP-0058-alpha-first-run/EP-0058-US-0003-journal/EP-0058-US-0003-TK-0003-course/EP-0058-US-0003-TK-0003-course.md).

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Contracts/StationJobsContracts.cs` | Снимок объединяет предложения, обязательства и время наблюдения. `src/DeepSpaceSaga.Contracts/StationJobsContracts.cs:114` | Добавить компактный список по ContractId |
| `src/DeepSpaceSaga.Contracts/AuroraOrders.cs` | RouteBudget описывает одну оценку. `src/DeepSpaceSaga.Contracts/AuroraOrders.cs:9` | Описать значения предварительного расчёта |
| `src/DeepSpaceSaga.Contracts/TransportFailureContracts.cs` | Команда отмены указывает договор и ожидаемую ревизию. `src/DeepSpaceSaga.Contracts/TransportFailureContracts.cs:61` | Добавить ожидаемую разбивку без изменения существующего конструктора |
| `tests/DeepSpaceSaga.Contracts.Tests/Alpha/Alpha5921.cs` | Новый файл проверок | Проверить AC-01 методами ниже |

## Public API after the change

Проектируются ChapterCancellation(string ContractId, long Debit, long AddedDebt, bool ReturnRequired) и StationJobsSnapshot.Cancellations типа ImmutableArray<ChapterCancellation> с пустым значением по умолчанию. У CancelTransportCommand новое необязательное init-свойство ExpectedCancellation типа ChapterCancellation?. null сохраняет прежний вызов и старый формат команды без поля.

## Implementation steps

1. Вынести оценку на уровень снимка доски, не менять JobObligation. Отсутствующий список читать как неизвестный.
2. Проверить два контракта, отсутствующий и нулевой штрафы, неизменность сериализации существующего обязательства.

## Out of scope

Не менять размер штрафа или переносить его в UI. Не пересчитывать штраф ранее закрытых договоров.

## Invariants

Снимки неизменяемы. Не вводить зависимости от игровых проектов. `DB/Documentation/01-Requirements/EngineRequirements.md:20`.

Ресурсы списывает Engine. Оплаченный договор и возвращение в порт учитываются раздельно. См. `src/DeepSpaceSaga.Engine/SimulationEngine.AuroraDelivery.cs:177`.

## Tests

Будущие проверки для AC-01. Проект `tests/DeepSpaceSaga.Contracts.Tests/DeepSpaceSaga.Contracts.Tests.csproj`. Каждый метод ниже запускать отдельно. Наблюдаемый результат указан в Why.

- `DeepSpaceSaga.Contracts.Tests.Alpha5921.MissingIsUnknown`
- `DeepSpaceSaga.Contracts.Tests.Alpha5921.ZeroIsValid`
- `DeepSpaceSaga.Contracts.Tests.Alpha5921.OldJobShape`

Из корня DSS, после загрузки функции из [регламента проверки](../../../AlphaChecks.md). Функция задаёт абсолютный --results-directory и ограничивает дерево процесса 300000 мс.

```powershell
Invoke-DssAlphaChecks -Case 5921 -Project 'tests/DeepSpaceSaga.Contracts.Tests/DeepSpaceSaga.Contracts.Tests.csproj' -Methods @('DeepSpaceSaga.Contracts.Tests.Alpha5921.MissingIsUnknown', 'DeepSpaceSaga.Contracts.Tests.Alpha5921.ZeroIsValid', 'DeepSpaceSaga.Contracts.Tests.Alpha5921.OldJobShape') -Files @('src/DeepSpaceSaga.Contracts/StationJobsContracts.cs', 'src/DeepSpaceSaga.Contracts/AuroraOrders.cs', 'src/DeepSpaceSaga.Contracts/TransportFailureContracts.cs', 'tests/DeepSpaceSaga.Contracts.Tests/Alpha/Alpha5921.cs')
```

## Definition of Done

- Результат AC-01 воспроизведён, включая отрицательный случай. Проверены все перечисленные методы, приложены команды и результаты сборки и форматирования.
- Изменены только указанные файлы. Отдельно перечислены существующие падения, новые блокируют приёмку. Изменение интерфейса соответствует разделу Public API.
- Нет скрытых предположений и незакрытых зависимостей. Отметки о нативной и продуктовой проверке допустимы только при прямом наблюдении.

## Self-containment check

Граница — contracts, файлов с проверками — 4. Исходные условия и ожидаемый результат заданы выше. На уровне истории проверить следующий сценарий. На 10 ₮ наличных и штрафе 25 ₮ показать списание 10 и прирост долга 15. Сравнить отказ на станции и в полёте, отменить подтверждение, затем повторить после Load.

## Исполнение

Пустой список означает отсутствие расчёта. Нулевой штраф представлен явной записью. Старый запрос сериализуется без нового поля для сохранения идентичности. Сборка Release и проверка формата изменённых файлов C# прошли. Журналы в каталоге 21 [реестра](../../Tickets.md). Тесты на этом этапе NOT RUN. Методы из Tests и регрессии запланированы после публикации всех тикетов US-0002.
