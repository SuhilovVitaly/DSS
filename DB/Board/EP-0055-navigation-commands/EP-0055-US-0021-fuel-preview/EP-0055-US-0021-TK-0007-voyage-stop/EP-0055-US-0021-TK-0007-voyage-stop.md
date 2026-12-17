---
epic: EP-0055-navigation-commands
story: EP-0055-US-0021-fuel-preview
ticket: EP-0055-US-0021-TK-0007-voyage-stop
title: "Пройти зарезервированный рейс через штатный маршрут с остановкой"
stage: implemented
layer: engine
test_project: DeepSpaceSaga.Engine.Tests
depends_on: [EP-0055-US-0021-TK-0003-basis]
files_touched: 1
serves: [AC-2]
approval: workflow
---

# Пройти зарезервированный рейс через штатный маршрут с остановкой

## Why

Исправление по результатам [истории](../EP-0055-US-0021-fuel-preview.md) и [тикета](../../EP-0055-US-0021-fuel-preview/EP-0055-US-0021-TK-0003-basis/EP-0055-US-0021-TK-0003-basis.md). При дополнительной регрессии c7e898e0211caf0ce232d0a13ab189b4fb9e5a4d Real_arrival_consumes_full_reservation_once_and_post_settlement_save_is_exact ждал удалённый Approach. 3 PASS, 1 FAIL, пропусков нет, D:/DeepSpaceSaga/artifacts/validation/ep-0055/20261217-impl-3a0fdc754/54589c7c10/DeepSpaceSaga.Engine.Tests0.trx. Фильтр по точным методам Engine.Tests: Ep0053Us0009Tk0001Tests.RouteAcceptance, VoyageFuelLifecycleTests.Undock_reserves_selected_route_and_basis_once_without_motion_change, VoyageFuelLifecycleTests.Mid_voyage_load_preserves_reservation_and_command_receipt_without_second_debit, VoyageFuelLifecycleTests.Real_arrival_consumes_full_reservation_once_and_post_settlement_save_is_exact. По EP-0055 удерживать исходный предел на перелёте, перед ручной стыковкой требовать остановки и фактического прибытия.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `tests/DeepSpaceSaga.Engine.Tests/TradingVoyageFixture.cs` | Расширение при исполнении | Пройти зарезервированный рейс через штатный маршрут с остановкой |

## Implementation steps

1. Пройти зарезервированный рейс через штатный маршрут с остановкой.
2. Повторить набор истории после публикации, сверить с AC-2.

## Definition of Done

Сборка и форматирование без ошибок. Регрессия проверяется исходными именованными тестами EP-0055-US-0021-TK-0003-basis и полной выборкой истории. Осмотр в игре остаётся оператору.

## Исполнение

Торговая фикстура использует маршрут с лимитом и штатную ручную стыковку. Проверяются принятие, скорость, координаты и завершение.

Release DeepSpaceSaga.Engine.Tests, dotnet format whitespace --folder --include (изменённые C#), git diff --check — PASS. Тесты NOT RUN до общего прогона US-0021. Игра — оператор.

Регрессия в наборе истории на 1de14ad680e0233ff69946f405b16d62e495a7ed — PASS. См. [реестр](../../Tickets.md).
