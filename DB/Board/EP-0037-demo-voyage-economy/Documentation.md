---
epic: EP-0037-demo-voyage-economy
title: Экономика рейса и первое улучшение
stage: approved
created: 2026-11-16T19:49:59Z
source_request: "План одобряю. Оформи его в Board: создай необходимые эпики и пользовательские истории с приоритетами и зависимостями, учитывая уже сделанное в EP-0021 и EP-0029. Пока без тикетов и реализации."
current_review: complete
plan_status: approved
approval_scope: "Одобренный план; отдельное human approval детализации историй не заявляется"
epic_approval: "План одобряю. Оформи его в Board: создай необходимые эпики и пользовательские истории с приоритетами и зависимостями, учитывая уже сделанное в EP-0021 и EP-0029. Пока без тикетов и реализации."
epic_approval_utc: 2026-11-16T19:49:59Z
priority: P0
workstream: feature
dependencies: [EP-0034-demo-transport-contracts, EP-0032-demo-campaign-continuity, EP-0033-demo-company-services, EP-0036-demo-bounties-and-loot]
implementation_status: implemented
---

# EP-0037 — Экономика рейса и первое улучшение

Д7 одобренного плана. **Объём: 5 пользовательских историй, 14 тикетов.** Порядок определяется зависимостями конкретных историй, а не номером эпика.

## Исходный запрос и граница поручения

> План одобряю. Оформи его в Board: создай необходимые эпики и пользовательские истории с приоритетами и зависимостями, учитывая уже сделанное в EP-0021 и EP-0029. Пока без тикетов и реализации.

Запрос разрешает создание/уточнение Board. Ранее приложенный расширенный план — продуктовый материал, заменённый одобренной сокращённой версией; он не разрешает исполнение или публикацию. Исходное поручение ограничивало этап историями. Текущее поручение ниже разрешает тикеты и дополнительные истории; реализация и публикация не запрашивались.

## Grounding

`src/DeepSpaceSaga.Engine/SimulationEngine.TradeExecution.cs:56` — подготовка сделки и receipt, строка 105 — изменение PlayerCredits. `src/DeepSpaceSaga.Engine/SimulationEngine.VoyageLedger.cs` — учёт затрат/доходов; EP-0021 US-0007 содержит старую калибровку пустого старта, которую нельзя переносить без проверки.

## Переиспользование и граница нового объёма

Развитие EP-0001 и сокращённый баланс EP-0021 US-0007. Старые стартовые 56000 Tokens и пустая корзина сборки не являются параметрами демо.

[Матрица соответствия старым эпикам](../EP-0031-board-and-demo-scope/DemoPlan.md#переиспользование-ep-0021-и-ep-0029) определяет владельцев без дублирования. Старые тикеты не копируются и не становятся автоматически разрешением на реализацию демо.

[Проверка реализации и приёмка](FinalValidation.md) · [Реестр тикетов](Tickets.md) · [Независимое ревью](ReviewFindings.md).

## Целевой результат

- Понятные торговые возможности первого рейса
- Расходы и прибыль понятны игроку
- Первое желанное улучшение компании
- Компания восстанавливается после обычной неудачи

Результаты оцениваются в общем цикле рейса. [Полный сокращённый контракт](../EP-0031-board-and-demo-scope/DemoPlan.md) содержит лимиты, исключения и контрольные точки.

## Пользовательские истории и зависимости

| ID | Результат | Приоритет | Обязательные story dependencies |
|---|---|---|---|
| [EP-0037-US-0001-trade-opportunities](EP-0037-US-0001-trade-opportunities/EP-0037-US-0001-trade-opportunities.md) | Понятные торговые возможности первого рейса | P0 | EP-0034-US-0001-passenger-ready-start, EP-0032-US-0004-demo-campaign-start, EP-0034-US-0002-passenger-contract |
| [EP-0037-US-0002-voyage-profit](EP-0037-US-0002-voyage-profit/EP-0037-US-0002-voyage-profit.md) | Расходы и прибыль понятны игроку | P0 | EP-0033-US-0001-station-repairs, EP-0033-US-0002-ammunition-supply, EP-0033-US-0005-crew-upkeep, EP-0034-US-0005-transport-continuation, EP-0036-US-0004-reward-continuation |
| [EP-0037-US-0003-first-upgrade](EP-0037-US-0003-first-upgrade/EP-0037-US-0003-first-upgrade.md) | Первое желанное улучшение компании | P0 | EP-0033-US-0003-drone-replacement, EP-0037-US-0001-trade-opportunities |
| [EP-0037-US-0004-recovery-playtest](EP-0037-US-0004-recovery-playtest/EP-0037-US-0004-recovery-playtest.md) | Компания восстанавливается после обычной неудачи | P0 | EP-0037-US-0002-voyage-profit, EP-0037-US-0003-first-upgrade, EP-0033-US-0004-pilot-recruitment |
| [EP-0037-US-0005-documentation](EP-0037-US-0005-documentation/EP-0037-US-0005-documentation.md) | Документация проекта по итогам эпика | P0 | EP-0037-US-0001-trade-opportunities, EP-0037-US-0002-voyage-profit, EP-0037-US-0003-first-upgrade, EP-0037-US-0004-recovery-playtest |

Aggregate dependencies в frontmatter — перечень внешних источников результатов, не барьер «весь эпик завершён». Независимые истории могут разрабатываться после своих prerequisites. Наличие старого implemented статуса не закрывает сквозную приёмку.

## Ограничения, допущения и gaps

- **EP-0037-US-0001-trade-opportunities:** Не обещать прибыль при неизвестной будущей цене; карта кластера для первого плейтеста доступна до финального сюжета.
- **EP-0037-US-0002-voyage-profit:** Не превращать экран в новый источник экономических правил; решение принадлежит Engine.
- **EP-0037-US-0003-first-upgrade:** Без полной верфи; ассортимент и числа фиксируются в балансной таблице до реализации соответствующих тикетов.
- **EP-0037-US-0004-recovery-playtest:** Целевые цены и сроки восстановления — предмет измерения, не доказанный баланс; безопасная работа должна оставаться доступной.

Общий backlog: пленные, сопровождение, VIP-спавн, полная верфь, пустой старт, фракционная эскалация, бой с базой, большая прокачка, универсальный квестовый движок и тактическое отступление. Тикеты уточняют прежние gaps рабочими A-assumptions; баланс и приёмочные gates остаются открытыми до исполнения.

## Review log

2026-11-16T19:49:59Z — зафиксирован дословный запрос выше (время записи, не время отправки). Уже данное одобрение плана учтено; повторный approval того же объёма не запрашивался. Истории нарезаны как draft-detail под approved план; индивидуальные подтверждения не выдуманы.

- EP-0037-US-0001-trade-opportunities: авторская проверка ценности, границ, зависимостей и наблюдаемого evidence; отдельное human review — не проводилось.
- EP-0037-US-0002-voyage-profit: авторская проверка ценности, границ, зависимостей и наблюдаемого evidence; отдельное human review — не проводилось.
- EP-0037-US-0003-first-upgrade: авторская проверка ценности, границ, зависимостей и наблюдаемого evidence; отдельное human review — не проводилось.
- EP-0037-US-0004-recovery-playtest: авторская проверка ценности, границ, зависимостей и наблюдаемого evidence; отдельное human review — не проводилось.
- 2026-11-16T20:02:53Z — сверка с сокращённым планом по поручению «на основе этого пройди по созданными эпикам и сторисам … и реши каких сторисов или эпиков нам не хватает. там же добавь недостающие» (время записи): добавлены истории без владельца в плане и обязательная завершающая документационная история; отдельное human review — не проводилось.


## Epic review log

2026-11-16T19:49:59Z — состав сопоставлен с Д7, сокращённым объёмом и существующими EP-0021/0029. Тикеты не созданы. Проверка ID, локальных ссылок и ацикличности выполняется для всего набора; результаты фиксируются в [общем плане](../EP-0031-board-and-demo-scope/DemoPlan.md).

## Статусы поставки

Planning: подготовлено по одобренному плану. Implementation: NOT STARTED. Automated/runtime/native/product acceptance: NOT RUN / OPEN. Никаких новых свидетельств готовности игры этот документ не создаёт.


## Тикетная декомпозиция первого демо

2026-11-16T20:32:46.441Z — «пройди все эпики с 32 по 41 и наполни их сторисы тикетами. Если по мере прохождения эпика ты понимаешь что не хватает какой-то стори - ты можешь смело ее добавить уже вместе с тикетами. Реализация с 32 по 41 эпик должно привести нас к состоянию первого демо». Workflow approval, без приписывания human review деталей. Подготовлено 14 тикетов; implementation NOT STARTED.

| Story | Тикетов | Текущие prerequisites |
|---|---:|---|
| [EP-0037-US-0001-trade-opportunities](EP-0037-US-0001-trade-opportunities/EP-0037-US-0001-trade-opportunities.md) | 3 | EP-0034-US-0001-passenger-ready-start, EP-0032-US-0004-demo-campaign-start, EP-0034-US-0002-passenger-contract |
| [EP-0037-US-0002-voyage-profit](EP-0037-US-0002-voyage-profit/EP-0037-US-0002-voyage-profit.md) | 4 | EP-0033-US-0001-station-repairs, EP-0033-US-0002-ammunition-supply, EP-0033-US-0005-crew-upkeep, EP-0034-US-0005-transport-continuation, EP-0036-US-0004-reward-continuation |
| [EP-0037-US-0003-first-upgrade](EP-0037-US-0003-first-upgrade/EP-0037-US-0003-first-upgrade.md) | 3 | EP-0033-US-0003-drone-replacement, EP-0037-US-0001-trade-opportunities |
| [EP-0037-US-0004-recovery-playtest](EP-0037-US-0004-recovery-playtest/EP-0037-US-0004-recovery-playtest.md) | 2 | EP-0037-US-0002-voyage-profit, EP-0037-US-0003-first-upgrade, EP-0033-US-0004-pilot-recruitment |
| [EP-0037-US-0005-documentation](EP-0037-US-0005-documentation/EP-0037-US-0005-documentation.md) | 2 | EP-0037-US-0001-trade-opportunities, EP-0037-US-0002-voyage-profit, EP-0037-US-0003-first-upgrade, EP-0037-US-0004-recovery-playtest |

Порядок ниже — локальная проекция глобального dependency order (не числовая сортировка): EP-0037-US-0001-trade-opportunities → EP-0037-US-0002-voyage-profit → EP-0037-US-0003-first-upgrade → EP-0037-US-0004-recovery-playtest → EP-0037-US-0005-documentation. Документационная история исполняется после всех функциональных, включая добавленные с большим ID.

[Глобальная карта, полные пути, release gates и открытые допущения](../EP-0041-demo-validation-and-release/TicketPlan.md). Новые API/файлы в тикетах — проект, а не текущая реализация.
