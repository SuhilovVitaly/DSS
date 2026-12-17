---
epic: EP-0055-navigation-commands
story: EP-0055-US-0018-campaign
ticket: EP-0055-US-0018-TK-0005-route-regressions
title: "Перевести связанные сценарии текущей игры на маршрут вместо нового Approach"
stage: implemented
layer: engine
test_project: DeepSpaceSaga.Engine.Tests
depends_on: [EP-0055-US-0018-TK-0004-trade-trip]
files_touched: 19
serves: [AC-3]
approval: workflow
---

# Перевести связанные сценарии текущей игры на маршрут вместо нового Approach

## Why

Исправление по результатам [истории](../EP-0055-US-0018-campaign.md) и [тикета](../../EP-0055-US-0018-campaign/EP-0055-US-0018-TK-0004-trade-trip/EP-0055-US-0018-TK-0004-trade-trip.md). На 4c7e82f8f181b89ecc697d9a7bb313f99fb191fa основная выборка истории 12 Engine и 4 Client PASS (D:/DeepSpaceSaga/artifacts/validation/ep-0055/20261217-impl-3a0fdc754/409c6165f2/DeepSpaceSaga.Engine.Tests0.trx, D:/DeepSpaceSaga/artifacts/validation/ep-0055/20261217-impl-3a0fdc754/409c6165f2/DeepSpaceSaga.Client.Tests0.trx). В дополнительной проверке 8 PASS, 19 FAIL без пропусков (D:/DeepSpaceSaga/artifacts/validation/ep-0055/20261217-impl-3a0fdc754/3f319c658f/DeepSpaceSaga.Engine.Tests0.trx). Сценарии старого запуска Approach и ожидания ApproachRoute больше не соответствуют актуальному каталогу. В OrbitVoyagePreservesApproachAndLedger также отказ до взлёта из-за запаса в старой исходной конфигурации. Проверять действующий маршрут, ограничение скорости, дополнительное наведение на сместившуюся станцию и проводки. Сохранить отдельные тесты чтения старых циклов.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `tests/DeepSpaceSaga.Engine.Tests/OrbitalSynchronizationTests.cs` | Расширение при исполнении | Перевести связанные сценарии текущей игры на маршрут вместо нового Approach |
| `tests/DeepSpaceSaga.Engine.Tests/GeneratedWorldPersistenceTests.cs` | Расширение при исполнении | Перевести связанные сценарии текущей игры на маршрут вместо нового Approach |
| `tests/DeepSpaceSaga.Engine.Tests/RouteRiskIntegrationTests.cs` | Расширение при исполнении | Перевести связанные сценарии текущей игры на маршрут вместо нового Approach |
| `tests/DeepSpaceSaga.Engine.Tests/VoyageLifecycleTests.cs` | Расширение при исполнении | Перевести связанные сценарии текущей игры на маршрут вместо нового Approach |
| `tests/DeepSpaceSaga.Engine.Tests/ResourceSurveyTests.cs` | Расширение при исполнении | Перевести связанные сценарии текущей игры на маршрут вместо нового Approach |
| `tests/DeepSpaceSaga.Engine.Tests/EconomyBalanceSeamTests.cs` | Расширение при исполнении | Перевести связанные сценарии текущей игры на маршрут вместо нового Approach |
| `tests/DeepSpaceSaga.Engine.Tests/ClusterVoyageIntegrationTests.cs` | Расширение при исполнении | Перевести связанные сценарии текущей игры на маршрут вместо нового Approach |
| `tests/DeepSpaceSaga.Engine.Tests/DemoEp0043Us0005Tk0003Tests.cs` | Расширение при исполнении | Перевести связанные сценарии текущей игры на маршрут вместо нового Approach |
| `tests/DeepSpaceSaga.Engine.Tests/Aurora/AuroraCampaignPath.cs` | Расширение при исполнении | Перевести связанные сценарии текущей игры на маршрут вместо нового Approach |
| `tests/DeepSpaceSaga.Engine.Tests/Ep0048Us0003Tk0004MeasureTests.cs` | Расширение при исполнении | Перевести связанные сценарии текущей игры на маршрут вместо нового Approach |
| `tests/DeepSpaceSaga.Engine.Tests/Ep0047Us0001Tk0002Tests.cs` | Расширение при исполнении | Перевести связанные сценарии текущей игры на маршрут вместо нового Approach |
| `tests/DeepSpaceSaga.Engine.Tests/Ep0047Us0004Tk0003Tests.cs` | Расширение при исполнении | Перевести связанные сценарии текущей игры на маршрут вместо нового Approach |
| `tests/DeepSpaceSaga.Engine.Tests/Ep0047Us0005Tk0003Tests.cs` | Расширение при исполнении | Перевести связанные сценарии текущей игры на маршрут вместо нового Approach |
| `tests/DeepSpaceSaga.Engine.Tests/Demo/DemoEp0034Us0002Tk0002Tests.cs` | Расширение при исполнении | Перевести связанные сценарии текущей игры на маршрут вместо нового Approach |
| `tests/DeepSpaceSaga.Engine.Tests/Demo/DemoEp0034Us0003Tk0002Tests.cs` | Расширение при исполнении | Перевести связанные сценарии текущей игры на маршрут вместо нового Approach |
| `tests/DeepSpaceSaga.Engine.Tests/Demo/DemoEp0034Us0004Tk0002Tests.cs` | Расширение при исполнении | Перевести связанные сценарии текущей игры на маршрут вместо нового Approach |
| `tests/DeepSpaceSaga.Engine.Tests/Demo/DemoEp0034Us0005Tk0001Tests.cs` | Расширение при исполнении | Перевести связанные сценарии текущей игры на маршрут вместо нового Approach |
| `tests/DeepSpaceSaga.Engine.Tests/Demo/DemoEp0034Us0006Tk0006Tests.cs` | Расширение при исполнении | Перевести связанные сценарии текущей игры на маршрут вместо нового Approach |
| `tests/DeepSpaceSaga.Engine.Tests/TestFlightRoute.cs` | Расширение при исполнении | Перевести связанные сценарии текущей игры на маршрут вместо нового Approach |

## Implementation steps

1. Перевести связанные сценарии текущей игры на маршрут вместо нового Approach.
2. Повторить набор истории после публикации, сверить с AC-3.

## Definition of Done

Сборка и форматирование без ошибок. Регрессия проверяется исходными именованными тестами EP-0055-US-0018-TK-0004-trade-trip и полной выборкой истории. Осмотр в игре остаётся оператору.

## Исполнение

Переведены сценарии станций, рейсов, шаттла и сканирования на подтверждённый Route. Для сравнения проводок межкластерного рейса использован обеспеченный стенд V2 из теста расчёта резерва. Правила экономики игры сохранены.

Release DeepSpaceSaga.Engine.Tests, dotnet format whitespace --folder --include (изменённые C#), git diff --check — PASS. Тесты NOT RUN до общего прогона US-0018. Игра — оператор.

Регрессия в наборе истории на bbc6e2494bbdec0ac80f1cf5d8834a141f28292e — PASS. См. [реестр](../../Tickets.md).

Регрессия в наборе истории на b98ee68ccf9db9565d643039722948d5a446cf4b — PASS. См. [реестр](../../Tickets.md).
