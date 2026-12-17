---
epic: EP-0055-navigation-commands
story: EP-0055-US-0018-campaign
ticket: EP-0055-US-0018-TK-0006-cluster-terms
title: "Разделить отказ без топлива и успешные рейсы в тестовой геометрии"
stage: implemented
layer: engine
test_project: DeepSpaceSaga.Engine.Tests
depends_on: [EP-0055-US-0018-TK-0004-trade-trip]
files_touched: 7
serves: [AC-3]
approval: workflow
---

# Разделить отказ без топлива и успешные рейсы в тестовой геометрии

## Why

Исправление по результатам [истории](../EP-0055-US-0018-campaign.md) и [тикета](../../EP-0055-US-0018-campaign/EP-0055-US-0018-TK-0004-trade-trip/EP-0055-US-0018-TK-0004-trade-trip.md). На ae61299826301f2913acb004e43943e15e035090 Engine 12 и Client 4 PASS (D:/DeepSpaceSaga/artifacts/validation/ep-0055/20261217-impl-3a0fdc754/bc58c7be4e/DeepSpaceSaga.Engine.Tests0.trx, D:/DeepSpaceSaga/artifacts/validation/ep-0055/20261217-impl-3a0fdc754/bc58c7be4e/DeepSpaceSaga.Client.Tests0.trx). Повтор с расширением 30 PASS, 6 FAIL без пропусков (D:/DeepSpaceSaga/artifacts/validation/ep-0055/20261217-impl-3a0fdc754/8e7288c17d/DeepSpaceSaga.Engine.Tests0.trx). Обе серии RoundTrip во всех трёх мирах не могут зарезервировать топливо уже в порту. Проверить отказ на исходной карте при нехватке и фактический рейс на стенде V2 для всех шести случаев. Объединить повторяющийся цикл полёта из тестов контрактов.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `tests/DeepSpaceSaga.Engine.Tests/ClusterVoyageIntegrationTests.cs` | Расширение при исполнении | Разделить отказ без топлива и успешные рейсы в тестовой геометрии |
| `tests/DeepSpaceSaga.Engine.Tests/TestFlightRoute.cs` | Расширение при исполнении | Разделить отказ без топлива и успешные рейсы в тестовой геометрии |
| `tests/DeepSpaceSaga.Engine.Tests/Demo/DemoEp0034Us0002Tk0002Tests.cs` | Расширение при исполнении | Разделить отказ без топлива и успешные рейсы в тестовой геометрии |
| `tests/DeepSpaceSaga.Engine.Tests/Demo/DemoEp0034Us0003Tk0002Tests.cs` | Расширение при исполнении | Разделить отказ без топлива и успешные рейсы в тестовой геометрии |
| `tests/DeepSpaceSaga.Engine.Tests/Demo/DemoEp0034Us0004Tk0002Tests.cs` | Расширение при исполнении | Разделить отказ без топлива и успешные рейсы в тестовой геометрии |
| `tests/DeepSpaceSaga.Engine.Tests/Demo/DemoEp0034Us0005Tk0001Tests.cs` | Расширение при исполнении | Разделить отказ без топлива и успешные рейсы в тестовой геометрии |
| `tests/DeepSpaceSaga.Engine.Tests/Demo/DemoEp0034Us0006Tk0006Tests.cs` | Расширение при исполнении | Разделить отказ без топлива и успешные рейсы в тестовой геометрии |

## Implementation steps

1. Разделить отказ без топлива и успешные рейсы в тестовой геометрии.
2. Повторить набор истории после публикации, сверить с AC-3.

## Definition of Done

Сборка и форматирование без ошибок. Регрессия проверяется исходными именованными тестами EP-0055-US-0018-TK-0004-trade-trip и полной выборкой истории. Осмотр в игре остаётся оператору.

## Исполнение

Сценарии рейса используют V2Config. На текущей карте проверено сохранение топлива при отказе резервирования. Общий проход контрактов использует ограничение скорости трёх разгонов.

Release DeepSpaceSaga.Engine.Tests, dotnet format whitespace --folder --include (изменённые C#), git diff --check — PASS. Тесты NOT RUN до общего прогона US-0018. Игра — оператор.

Регрессия в наборе истории на bbc6e2494bbdec0ac80f1cf5d8834a141f28292e — PASS. См. [реестр](../../Tickets.md).

Регрессия в наборе истории на b98ee68ccf9db9565d643039722948d5a446cf4b — PASS. См. [реестр](../../Tickets.md).
