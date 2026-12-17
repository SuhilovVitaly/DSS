---
epic: EP-0055-navigation-commands
story: EP-0055-US-0018-campaign
title: "Пройти обучение и торговый рейс после рефакторинга"
stage: implemented
dependencies: [EP-0055-US-0017-resume]
created: 2026-12-14T15:23:35Z
source_request: "Сделай эпик для добавления недостающих команд из твоего списка и рефакторинг старых навигационных команд. Они написаны давно и наверняка не идеально"
current_review: complete
revision: 5
ticket_plan: approved
ticket_plan_approval: workflow
ticket_plan_utc: 2026-12-17T08:47:24Z
approval: workflow
approval_basis: "Подготовка без индивидуального утверждения по поручению владельца"
updated: 2026-12-17T08:47:24Z
---

# Пройти обучение и торговый рейс после рефакторинга

## Входное техническое задание

Сквозная проверка прежних путей через обучение, журнал, стыковку, полёт с резервом и обязательные остановки.

[Эпик EP-0055 и исходные данные](../Documentation.md) · F9, F10, F12.

**Сохраняемое поведение.** Курс из журнала открывает тот же маршрут с одной точкой и остановкой. Сохранить явное подтверждение действий по прибытии и оба шага первой ручной стыковки.

**D-5.** Сопоставить один учебный рейс, два заказа на Пирс, маяк и отдельный рейс с резервом при ×1 и ×100.

## User story

Как игрок, я прохожу первое спасение Aurora привычным способом и могу пользоваться новыми командами после обучения. В торговом рейсе я могу временно отклониться от пути и вернуться к нему без повторной оплаты. Я могу заранее оценить расход до границы задания.

## Non-goals

Не менять экономику, задания, награды и правила встреч.

## Dependencies

- [US-0017](../EP-0055-US-0017-resume/EP-0055-US-0017-resume.md) — Продолжить начатый манёвр после загрузки.

## Acceptance criteria

- **AC-1.** На учебном шаттле со скоростью 1 км/с и запасом 125 кг пройти 864 км до первого входа в зону станции. Контрольные значения — 864 с движения, три игровых дня, 34,56 с на ×100 и остаток 38,6 кг. Первую стыковку игрок запрашивает вручную и подтверждает условия. Auto Dock открывается только после успешной стыковки.
- **AC-2.** После приёма двух заказов на Пирс 7 проложить курс из журнала, передать пассажира и груз отдельно и ровно по одному разу. При смене корабля пересчитать параметры манёвра по установленному двигателю. Вернуться к маяку 17б, выполнить явный скан и продолжить главу до поля обломков. Один пролёт не выдаёт награду.
- **AC-3.** В отдельном торговом рейсе отклониться от маршрута, вернуться на него, сохранить и загрузить игру, затем состыковаться. Сохраняются назначение, прогресс и единственный резерв без повторного списания топлива. Новым приказом нельзя обойти подтверждённый захват или обязательный диалог.
- **AC-4.** Сопоставить расчёт до зоны и фактический остаток. После ручного отклонения или отхода возобновить рейс без второго резерва. Вход в 5 км у Пирса и 10 км у маяка позволяет выполнить действие вручную. Пауза и сам маршрут не сдают груз и не сканируют.

## Completion evidence

Сохранить раздельные свидетельства для Aurora v2 и сценария с маршрутным резервом. В обоих сравнить остатки ресурсов и число сюжетных эффектов. Для проверки на разных ускорениях сравнивать одинаковое время движения.

Сопоставить один учебный рейс, два заказа на Пирс, маяк и отдельный рейс с резервом при ×1 и ×100. Зафиксировать также результат AC-4.

## Invariants

Перебалансировка экономики, изменение условий миссий и правил тактического боя исключены. Новые команды не отменяют обязательные диалоги и блокировки.

## Approved ticket map

Порядок сверху вниз. Каждый слой проверяет свою часть указанного критерия.

| ID | Результат | Слой | Прямые зависимости | Критерии |
|---|---|---|---|---|
| [TK-0001](EP-0055-US-0018-TK-0001-lesson/EP-0055-US-0018-TK-0001-lesson.md) | Зафиксировать учебный перелёт и первый ручной Dock | engine | [EP-0055/US-0017/TK-0003](../EP-0055-US-0017-resume/EP-0055-US-0017-TK-0003-restore-view/EP-0055-US-0017-TK-0003-restore-view.md) | AC-1, AC-4 |
| [TK-0002](EP-0055-US-0018-TK-0002-chapter/EP-0055-US-0018-TK-0002-chapter.md) | Проверить сквозной путь от Пирса 7 до поля обломков | engine | [EP-0055/US-0018/TK-0001](EP-0055-US-0018-TK-0001-lesson/EP-0055-US-0018-TK-0001-lesson.md) | AC-2, AC-4 |
| [TK-0003](EP-0055-US-0018-TK-0003-journal-course/EP-0055-US-0018-TK-0003-journal-course.md) | Проверить выбор курса из журнала Aurora | client | [EP-0055/US-0018/TK-0002](EP-0055-US-0018-TK-0002-chapter/EP-0055-US-0018-TK-0002-chapter.md) | AC-2, AC-4 |
| [TK-0004](EP-0055-US-0018-TK-0004-trade-trip/EP-0055-US-0018-TK-0004-trade-trip.md) | Исключить повторный резерв и обход обязательной остановки | engine | [EP-0055/US-0018/TK-0003](EP-0055-US-0018-TK-0003-journal-course/EP-0055-US-0018-TK-0003-journal-course.md) | AC-3, AC-4 |
| [TK-0005](EP-0055-US-0018-TK-0005-route-regressions/EP-0055-US-0018-TK-0005-route-regressions.md) | Перевести связанные сценарии текущей игры на маршрут вместо нового Approach | engine | EP-0055-US-0018-TK-0004-trade-trip | [AC-3] |
| [TK-0006](EP-0055-US-0018-TK-0006-cluster-terms/EP-0055-US-0018-TK-0006-cluster-terms.md) | Разделить отказ без топлива и успешные рейсы в тестовой геометрии | engine | EP-0055-US-0018-TK-0004-trade-trip | [AC-3] |
| [TK-0007](EP-0055-US-0018-TK-0007-point-and-tools/EP-0055-US-0018-TK-0007-point-and-tools.md) | Перевести рецепт прибытия и вспомогательные клиенты на актуальный приказ | engine | EP-0055-US-0018-TK-0004-trade-trip | [AC-1, AC-3] |
| [TK-0008](EP-0055-US-0018-TK-0008-balance-registry/EP-0055-US-0018-TK-0008-balance-registry.md) | Использовать один каталог для контрольного мира и стратегий | engine | EP-0055-US-0018-TK-0004-trade-trip | [AC-3] |

## Gaps and backlog

Сверить актуальное состояние главы Aurora v2 и отдельного рейса перед выполнением. Исключения собраны в разделе «Backlog и исключения» [эпика](../Documentation.md).

## Decisions and assumptions

D-1. Утверждение истории от 2026-12-14T15:59:49Z — «утверждаю». Относится к прежней редакции.

A-1. Для разбивки приняты общий контракт приказа из [US-0001/TK-0001](../EP-0055-US-0001-orders/EP-0055-US-0001-TK-0001-flight-dto/EP-0055-US-0001-TK-0001-flight-dto.md) и отдельные проверки каждого слоя. Все новые имена файлов и интерфейсов в тикетах являются проектными решениями.

## Review log

2026-12-14T15:59:49Z · Пользователь утвердил US-0018 сообщением «утверждаю». Реализация и приёмка остаются открытыми.

2026-12-14T16:05:06Z · Запрос пользователя на декомпозицию всех историй EP-0055 — «сделай».

2026-12-14T16:13:12Z · Карта из 4 тикетов принята автоматически по правилам epic-writer. Пользователь отдельно не утверждал техническое разбиение. Реализация и проверки предстоят.

2026-12-16T07:05:39Z · Пересмотр по [D-4 эпика](../Documentation.md#сокращение-команд). Предыдущее утверждение относится к исходной редакции.

2026-12-16T07:35:30Z · «Создай все без моего утверждения и дай мне результат как саммари сторис с пояснением того что в них». Поручение относится к подготовке полного плана. Индивидуального согласования содержания не было. Карта тикетов подготовлена по автоматическому процессу.

2026-12-17T08:47:24Z · D-5. «Давай переделаем эпик 55 по твоим рекомендациям. Обнови все сторисы и тикеты и проверь, что нужно изменить в эпике 56 с учетом новых команд.» Обновление по поручению, карта принята автоматически. Отдельного утверждения редакции и приёмки реализации нет.

## Проверка истории

bbc6e2494bbdec0ac80f1cf5d8834a141f28292e · Ревью от cdf12f911. Учебный путь даёт 864 с, три дня, 34,56 с при ×100 и остаток 38,6 кг. Первый Dock ручной. Реальные координаты пути, две передачи и отдельно инициированный скан проверены при ×1 и ×100. Вход в журнал теперь открывает один черновик. Смена корабля очищает состояние двигателя. Сравнение с отклонением подтверждает назначение, один резерв и расчёт. Бой в начале главы и средства при обмене подготовлены стендом. Коррекции TK-0005 и TK-0006 заменили запуск удалённого Approach в смежных сценариях и разделили случаи отказа и доступного рейса на двух конфигурациях. Доступность рейса на любой карте не гарантируется. Дополнительно 36/36 PASS, 0 ошибок и пропусков, включая наборы seed, D:/DeepSpaceSaga/artifacts/validation/ep-0055/20261217-impl-3a0fdc754/151d960640/DeepSpaceSaga.Engine.Tests0.trx. Фильтр FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0053Us0009Tk0001Tests.RouteAcceptance|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0053Us0020Tk0003Tests.ProofAcceptance|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.VoyageSaveLoadContinuityTests.V2ActiveVoyageHasExactlyOnceFuelSettlement|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.VoyageSaveLoadContinuityTests.Save_load_after_reservation_preserves_tank_and_escrow_conservation|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.VoyageSaveLoadContinuityTests.Arrival_after_load_settles_fuel_and_ledger_exactly_once|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.VoyageSaveLoadContinuityTests.Interrupted_voyage_after_load_refunds_unused_fuel_once|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0047Us0001Tk0002Tests.SoloCaptainFlies|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0047Us0004Tk0003Tests.CutsThrustAtDistance|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0047Us0005Tk0003Tests.RoundTripsShuttleJourney|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.DemoEp0043Us0005Tk0003Tests.ManualApproachDockAndRefuelUsesTheRecommendedStation|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0049Us0007Tk0001Tests.CampaignPath|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Demo.DemoEp0034Us0002Tk0002Tests.HappyPath_MatchesStory|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Demo.DemoEp0034Us0003Tk0002Tests.HappyPath_MatchesStory|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Demo.DemoEp0034Us0004Tk0002Tests.HappyPath_MatchesStory|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Demo.DemoEp0034Us0005Tk0001Tests.MixedVoyage_RoundTripsEveryBoundary|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Demo.DemoEp0034Us0006Tk0006Tests.PublishedDeadlines_AreFeasibleForRealFlights|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.OrbitalSynchronizationTests.CancelRepeatAndUnreachableTarget|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.RouteRiskIntegrationTests.Route_restriction_does_not_change_physical_acceleration_or_approach|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.VoyageLifecycleTests.Progress_stays_monotonic_after_course_change_and_flying_away|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.EconomyBalanceSeamTests.Repeated_target_is_idempotent_and_does_not_advance_motion|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.ResourceSurveyTests.Real_approach_and_active_scan_resume_together_without_changing_motion|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.ClusterVoyageIntegrationTests.OrbitVoyagePreservesApproachAndLedger|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.OrbitalSynchronizationTests.OrbitalApproachVisitIsFinite|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.GeneratedWorldPersistenceTests.ActiveApproachAndRealDockContinue|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0048Us0003Tk0004MeasureTests.VerifyMeasure|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.ClusterVoyageIntegrationTests.V2LocalAndInterclusterReturnUseCurrentGeometry|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.ClusterVoyageIntegrationTests.LocalTradeRoundTripThroughCommands|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.ClusterVoyageIntegrationTests.InterclusterReturnVoyageThroughCommands Проверки и пути TRX в [реестре](../Tickets.md). Виза оператора открыта.

## Проверка истории · b98ee68cc

b98ee68ccf9db9565d643039722948d5a446cf4b · Повторное ревью 532997b51..b98ee68cc. Точки Aurora v1 и стенды больше не запускают снятый Approach. Сохранён потолок скорости медленного шаттла. Performance собран без запуска игры. Engine 40/40 PASS, 0 ошибок и пропусков, D:/DeepSpaceSaga/artifacts/validation/ep-0055/20261217-impl-3a0fdc754/59a8c1afba/DeepSpaceSaga.Engine.Tests0.trx, FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0053Us0009Tk0001Tests.RouteAcceptance|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0053Us0020Tk0003Tests.ProofAcceptance|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.VoyageSaveLoadContinuityTests.V2ActiveVoyageHasExactlyOnceFuelSettlement|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.VoyageSaveLoadContinuityTests.Save_load_after_reservation_preserves_tank_and_escrow_conservation|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.VoyageSaveLoadContinuityTests.Arrival_after_load_settles_fuel_and_ledger_exactly_once|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.VoyageSaveLoadContinuityTests.Interrupted_voyage_after_load_refunds_unused_fuel_once|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0047Us0001Tk0002Tests.SoloCaptainFlies|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0047Us0004Tk0003Tests.CutsThrustAtDistance|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0047Us0005Tk0003Tests.RoundTripsShuttleJourney|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.DemoEp0043Us0005Tk0003Tests.ManualApproachDockAndRefuelUsesTheRecommendedStation|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0049Us0007Tk0001Tests.CampaignPath|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Demo.DemoEp0034Us0002Tk0002Tests.HappyPath_MatchesStory|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Demo.DemoEp0034Us0003Tk0002Tests.HappyPath_MatchesStory|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Demo.DemoEp0034Us0004Tk0002Tests.HappyPath_MatchesStory|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Demo.DemoEp0034Us0005Tk0001Tests.MixedVoyage_RoundTripsEveryBoundary|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Demo.DemoEp0034Us0006Tk0006Tests.PublishedDeadlines_AreFeasibleForRealFlights|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.OrbitalSynchronizationTests.CancelRepeatAndUnreachableTarget|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.RouteRiskIntegrationTests.Route_restriction_does_not_change_physical_acceleration_or_approach|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.VoyageLifecycleTests.Progress_stays_monotonic_after_course_change_and_flying_away|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.EconomyBalanceSeamTests.Repeated_target_is_idempotent_and_does_not_advance_motion|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.ResourceSurveyTests.Real_approach_and_active_scan_resume_together_without_changing_motion|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.ClusterVoyageIntegrationTests.OrbitVoyagePreservesApproachAndLedger|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.OrbitalSynchronizationTests.OrbitalApproachVisitIsFinite|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.GeneratedWorldPersistenceTests.ActiveApproachAndRealDockContinue|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0048Us0003Tk0004MeasureTests.VerifyMeasure|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.ClusterVoyageIntegrationTests.V2LocalAndInterclusterReturnUseCurrentGeometry|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.ClusterVoyageIntegrationTests.LocalTradeRoundTripThroughCommands|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.ClusterVoyageIntegrationTests.InterclusterReturnVoyageThroughCommands|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0051Us0005Tk0003Tests.FuelFoodAndArrival|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0051Us0005Tk0003Tests.SlowFlightUsesActualRouteDuration|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0051Us0005Tk0004Tests.AllSevenDurable|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0051Us0005Tk0004Tests.ResumeManualAcrossRollback. EconomyBalance 2/2 PASS, 0 ошибок и пропусков, D:/DeepSpaceSaga/artifacts/validation/ep-0055/20261217-impl-3a0fdc754/34dd0c78a4/DeepSpaceSaga.EconomyBalance.Tests0.trx, FullyQualifiedName=DeepSpaceSaga.EconomyBalance.Tests.BalanceRunTests.Strategy_evidence_uses_quote_receipt_route_and_matching_authoritative_ledger|FullyQualifiedName=DeepSpaceSaga.EconomyBalance.Tests.BalanceRunTests.Passive_and_strategy_branches_are_isolated_clones. Проверки и пути TRX в [реестре](../Tickets.md). Виза оператора открыта.
