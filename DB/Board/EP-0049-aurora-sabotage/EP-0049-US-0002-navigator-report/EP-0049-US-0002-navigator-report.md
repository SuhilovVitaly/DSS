---
epic: EP-0049-aurora-sabotage
story: EP-0049-US-0002-navigator-report
title: "Штурман направляет капитана к «Авроре Х»"
stage: implemented
approval_kind: delegated-planning
dependencies: [EP-0049-US-0001-android-captive]
created: 2026-12-12T08:10:55Z
source_request: "Заменить в Aurora рекомендацию о покупке топлива обязательным докладом штурмана и единственной активной целью."
current_review: complete
revision: 2
---

# Штурман направляет капитана к «Авроре Х»

## Входное техническое задание

Заменить в Aurora рекомендацию о покупке топлива обязательным докладом штурмана и единственной активной целью. [Решения и основания](../Documentation.md).

## User story

Астрид Линд выступает как штурман и сообщает о повреждении топливной системы. Капитан видит цель добраться до «Авроры Х» и может задать любой курс. Координаты аванпоста доступны в отложенной записи журнала.

## Acceptance criteria

- **AC-01** При нулевой цене или отсутствии товара, нулевых деньгах и недоступной платной заправке допрос всё равно заканчивается докладом Астрид. Нет новой утечки, расхода или отказа модуля.
- **AC-02** Закрытие доклада ставит карту на паузу с нулевым счётчиком. Единственная первоочередная цель и указатель ведут к станции SPC-0002. Координаты не создают нового объекта, рейса или призыва заправиться.
- **AC-03** Загрузка в докладе восстанавливает реплику, после закрытия сохраняет курс и цель без нового доклада. Старое Demo сохраняет собственную проверку доступности заправки.

## Completion evidence

Сопоставить один и тот же слот до и после подтверждения реплики при двух локалях. Повторить при недоступности заправки в Demo и Aurora.

- `Ep0049Us0002Tk0001Tests.OpeningRoundtrip` · AC-02, AC-03 · Прочитать старый JSON без Aurora и сериализовать report и course. Проверить null для скрытых полей и сохранность прежних числовых кодов.
- `Ep0049Us0002Tk0002Tests.ReportWithoutRefuel` · AC-01, AC-02, AC-03 · С пустым запасом станции завершить допрос, повторить последнюю команду, закрыть реплику и загрузить оба состояния. Проекция course одна, бак неизменен, время остановлено. У Demo сохраняется прежняя ошибка.
- `Ep0049Us0002Tk0003Tests.ReportLocale` · AC-01, AC-02 · В обоих каталогах открыть узел через reveal-outpost, проверить имя и должность, одну кнопку и переход к course. Неверный stationId отвергается до публикации.
- `Ep0049Us0002Tk0004Tests.PausedMap` · AC-01, AC-02, AC-03 · Сверить экран доклада и карту вне/внутри границ видимости станции, журнал после загрузки, переключение на Demo. В обеих локалях нет прежней заправки в Aurora.

## Non-goals

Новые аварийные индикаторы, повреждение двигателя и продолжение поисков.

## Invariants

Имя станции берётся из локализованного профиля EP-0048, должность Астрид меняется только в реплике. Информация о сроке диверсии скрыта до сцены. Прежние сессии Demo и публичная сборка сохраняют свои правила. Повторная доставка команды или загрузка не дублирует последствий.

## Dependencies

- EP-0049-US-0001-android-captive — Пленный андроид выдаёт координаты аванпоста.

## Approved ticket map

| ID | Title | Layer | Dependencies | Served criteria |
|---|---|---|---|---|
| [EP-0049-US-0002-TK-0001-opening-view](EP-0049-US-0002-TK-0001-opening-view/EP-0049-US-0002-TK-0001-opening-view.md) | Отдельная проекция состояния вступления | contracts | EP-0049-US-0001-TK-0003-captive-view | AC-02, AC-03 |
| [EP-0049-US-0002-TK-0002-report-state](EP-0049-US-0002-TK-0002-report-state/EP-0049-US-0002-TK-0002-report-state.md) | Доклад без проверки доступности заправки | engine | EP-0049-US-0002-TK-0001-opening-view | AC-01, AC-02, AC-03 |
| [EP-0049-US-0002-TK-0003-report-text](EP-0049-US-0002-TK-0003-report-text/EP-0049-US-0002-TK-0003-report-text.md) | Два языка доклада и однозначная цель | content-data | EP-0049-US-0002-TK-0002-report-state | AC-01, AC-02 |
| [EP-0049-US-0002-TK-0004-map-goal](EP-0049-US-0002-TK-0004-map-goal/EP-0049-US-0002-TK-0004-map-goal.md) | Карта и журнал согласованы со штурманом | client | EP-0049-US-0002-TK-0003-report-text | AC-01, AC-02, AC-03 |

## Gaps and backlog

A-2 · Имя станции берётся из локализованного профиля EP-0048, должность Астрид меняется только в реплике. Информация о сроке диверсии скрыта до сцены.

G-2 · Проверки из Completion evidence ожидают реализации. За границами истории остаются следующие темы. Новые аварийные индикаторы, повреждение двигателя и продолжение поисков.

## Review log

Поручение от владельца, время записи UTC 2026-12-12T08:43:25Z — «сделай все что считаешь правильным по результатам своего анализа - я хочу чтобы эпики были готовы к работе». Готовность плана определена по делегированному поручению. Отдельного согласования карточек, реализации и приёмки не было.

- D-7 · «Сохранить допрос и координаты. Штурман сменит инженера в следующей реплике, а поиски продолжатся позже.»
- D-11 · «Достаточно реплики штурмана и новой цели в журнале.»

## Проверка истории

AC-01…03. Владелец проверяет станцию и назначение штурмана. Доклад и курс переживают загрузку, при пустом рынке и балансе бак не изменён. Подтверждены подписи RU/EN и совместимость Demo.

Проверено на `41976aad0539d592f9399614ca2bab48823628c7` в Debug. Игра NOT RUN, оператор. Команды и TRX сохранены в каталогах прогонов.

- us2-Engine — 42/42, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0049/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Engine.Tests/debug/DeepSpaceSaga.Engine.Tests.dll --filter FullyQualifiedName~Ep0049|FullyQualifiedName~Ep0048|FullyQualifiedName~DemoEp0043|FullyQualifiedName~Ep0047|FullyQualifiedName~Ep0050Us0006 --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0049\20261212-01a2697f\us2-Engine --logger trx;LogFileName=us2-Engine.trx`.
- us2-Client — 39/39, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0049/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Client.Tests/debug/DeepSpaceSaga.Client.Tests.dll --filter FullyQualifiedName~Ep0049|FullyQualifiedName~Ep0048|FullyQualifiedName~DemoEp0043 --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0049\20261212-01a2697f\us2-Client --logger trx;LogFileName=us2-Client.trx`.
- us2-Contracts — 3/3, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0049/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Contracts.Tests/debug/DeepSpaceSaga.Contracts.Tests.dll --filter FullyQualifiedName~Ep0049|FullyQualifiedName~Ep0050|FullyQualifiedName~Ep0047 --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0049\20261212-01a2697f\us2-Contracts --logger trx;LogFileName=us2-Contracts.trx`.
